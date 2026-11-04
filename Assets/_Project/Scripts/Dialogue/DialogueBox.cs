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
    private TextMeshProUGUI speakerLabel;
    private TextMeshProUGUI body;
    private Coroutine typing;

    public bool IsTyping => typing != null;

    private void Awake()
    {
        BuildUI();
        Hide();
    }

    public void Show(string speaker, string text)
    {
        panel.SetActive(true);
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
        panel.SetActive(false);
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
        var canvasGo = new GameObject("DialogueCanvas", typeof(Canvas), typeof(CanvasScaler));
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(320, 240);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        // White border = outer panel, black fill = inner panel inset by 3 px.
        panel = CreateImage("Border", canvasGo.transform, Color.white);
        var prt = (RectTransform)panel.transform;
        prt.anchorMin = new Vector2(0f, 0f);
        prt.anchorMax = new Vector2(1f, 0f);
        prt.pivot = new Vector2(0.5f, 0f);
        prt.offsetMin = new Vector2(10f, 8f);
        prt.offsetMax = new Vector2(-10f, 8f + 72f);

        var fill = CreateImage("Fill", panel.transform, Color.black);
        Stretch((RectTransform)fill.transform, 3f);

        var font = Resources.Load<TMP_FontAsset>(FontResourcePath);
        if (font == null && Resources.Load<TMP_Settings>("TMP Settings") == null)
        {
            Debug.LogError("[DialogueBox] Chưa có font: chạy Window ▸ TextMeshPro ▸ Import TMP Essential Resources, " +
                           $"hoặc đặt TMP Font Asset tại Resources/{FontResourcePath}.");
        }
        speakerLabel = CreateText("Speaker", fill.transform, font, new Color(1f, 0.9f, 0.3f));
        var srt = (RectTransform)speakerLabel.transform;
        srt.anchorMin = new Vector2(0f, 1f);
        srt.anchorMax = new Vector2(1f, 1f);
        srt.pivot = new Vector2(0.5f, 1f);
        srt.offsetMin = new Vector2(8f, -16f);
        srt.offsetMax = new Vector2(-8f, -4f);

        body = CreateText("Body", fill.transform, font, Color.white);
        var brt = (RectTransform)body.transform;
        Stretch(brt, 0f);
        brt.offsetMin = new Vector2(8f, 6f);
        brt.offsetMax = new Vector2(-8f, -16f);
    }

    private static GameObject CreateImage(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = color;
        return go;
    }

    private static TextMeshProUGUI CreateText(string name, Transform parent, TMP_FontAsset font, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var t = go.GetComponent<TextMeshProUGUI>();
        if (font != null) t.font = font;
        t.fontSize = 12;
        t.color = color;
        t.alignment = TextAlignmentOptions.TopLeft;
        t.textWrappingMode = TextWrappingModes.Normal;
        t.overflowMode = TextOverflowModes.Truncate;
        t.raycastTarget = false;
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
