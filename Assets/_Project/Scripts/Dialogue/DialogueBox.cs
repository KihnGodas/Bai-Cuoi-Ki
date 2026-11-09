using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Undertale-style dialogue box (black panel, white border) with a typewriter effect.
/// Builds its own UI at a 320×240 reference resolution so it needs no prefab.
/// The font comes from Resources/Fonts/DialogueFont (TMP Font Asset) if present,
/// otherwise from the TMP default font.
/// </summary>
public class DialogueBox : MonoBehaviour
{
    public const string FontResourcePath = "Fonts/DialogueFont";

    [SerializeField] private float charactersPerSecond = 30f;

    /// <summary>Raised when a visible (non-space) character is revealed: the text "blip".</summary>
    public event Action CharacterRevealed;

    private GameObject panel;
    private UIPanelAnim panelAnim;
    private RectTransform nextArrow;
    private TextMeshProUGUI speakerLabel;
    private TextMeshProUGUI body;
    private Coroutine typing;

    public bool IsTyping => typing != null;

    private void Awake()
    {
        BuildUI();
        RevealAll();
        panelAnim.HideInstant();
    }

    private void Update()
    {
        // Page fully shown: a small arrow hops in the corner (Z = next).
        bool waiting = panel.activeSelf && typing == null;
        if (nextArrow.gameObject.activeSelf != waiting) nextArrow.gameObject.SetActive(waiting);
        if (waiting) nextArrow.anchoredPosition = new Vector2(-6f, 3f + Mathf.FloorToInt(Time.unscaledTime * 3f) % 2);
    }

    public void Show(string speaker, string text)
    {
        panelAnim.Show(); // opens the box if it was closed; no change between pages
        speakerLabel.gameObject.SetActive(!string.IsNullOrEmpty(speaker));
        speakerLabel.text = speaker;

        body.text = text;
        body.maxVisibleCharacters = 0;
        body.ForceMeshUpdate();

        if (typing != null) StopCoroutine(typing);
        typing = StartCoroutine(TypeRoutine());
    }

    public void RevealAll()
    {
        if (typing != null)
        {
            StopCoroutine(typing);
            typing = null;
        }
        body.maxVisibleCharacters = int.MaxValue;
    }

    public void Hide()
    {
        RevealAll();
        panelAnim.Hide();
    }

    private IEnumerator TypeRoutine()
    {
        // Count characters after rich-text tags are stripped, so tags are never shown half-typed.
        int total = body.textInfo.characterCount;
        float shown = 0f;
        while (body.maxVisibleCharacters < total)
        {
            shown += charactersPerSecond * Time.unscaledDeltaTime;
            int next = Mathf.Min(total, Mathf.FloorToInt(shown));
            if (next > body.maxVisibleCharacters)
            {
                body.maxVisibleCharacters = next;
                if (!char.IsWhiteSpace(body.textInfo.characterInfo[next - 1].character)) CharacterRevealed?.Invoke();
            }
            yield return null;
        }
        typing = null;
    }

    private void BuildUI()
    {
        var canvas = UIFactory.CreateCanvas("DialogueCanvas", transform, 100);

        // White border = outer panel, black fill = inner panel inset by the border width.
        panel = CreateImage("Border", canvas, Color.white);
        var prt = (RectTransform)panel.transform;
        prt.anchorMin = new Vector2(0f, 0f);
        prt.anchorMax = new Vector2(1f, 0f);
        prt.pivot = new Vector2(0.5f, 0f);
        prt.offsetMin = new Vector2(10f, 8f);
        prt.offsetMax = new Vector2(-10f, 8f + 72f);

        var fill = CreateImage("Fill", panel.transform, Color.black);
        Stretch((RectTransform)fill.transform, UIFactory.BorderWidth);

        if (UIFactory.Font == null && Resources.Load<TMP_Settings>("TMP Settings") == null)
        {
            Debug.LogError("[DialogueBox] Chưa có font: chạy Window ▸ TextMeshPro ▸ Import TMP Essential Resources, " +
                           $"hoặc đặt TMP Font Asset tại Resources/{FontResourcePath}.");
        }
        speakerLabel = CreateText("Speaker", fill.transform, new Color(1f, 0.9f, 0.3f));
        var srt = (RectTransform)speakerLabel.transform;
        srt.anchorMin = new Vector2(0f, 1f);
        srt.anchorMax = new Vector2(1f, 1f);
        srt.pivot = new Vector2(0.5f, 1f);
        srt.offsetMin = new Vector2(8f, -16f);
        srt.offsetMax = new Vector2(-8f, -4f);

        body = CreateText("Body", fill.transform, Color.white);
        var brt = (RectTransform)body.transform;
        Stretch(brt, 0f);
        brt.offsetMin = new Vector2(8f, 6f);
        brt.offsetMax = new Vector2(-8f, -16f);

        var arrow = CreateImage("NextArrow", fill.transform, Color.white);
        arrow.GetComponent<Image>().sprite = BattleSprites.ArrowDown;
        nextArrow = (RectTransform)arrow.transform;
        nextArrow.anchorMin = nextArrow.anchorMax = nextArrow.pivot = new Vector2(1f, 0f);
        nextArrow.sizeDelta = new Vector2(7f, 4f);
        nextArrow.gameObject.SetActive(false);

        // Opens upward from the bottom edge (the panel's pivot).
        panelAnim = UIPanelAnim.Add(prt, UIPanelAnim.Style.GrowY, 0.12f);
    }

    private static GameObject CreateImage(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return go;
    }

    private static TextMeshProUGUI CreateText(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var t = UIFactory.Style(go.GetComponent<TextMeshProUGUI>(), UIFactory.BodyText, color);
        t.overflowMode = TextOverflowModes.Truncate;
        return t;
    }

    private static void Stretch(RectTransform rt, float inset)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(inset, inset);
        rt.offsetMax = new Vector2(-inset, -inset);
    }
}
