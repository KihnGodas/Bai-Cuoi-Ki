using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Battle HUD built in code on a ScreenSpaceOverlay canvas, in a 320x240 integer-scaled area placed
/// over the pixel-perfect battle render (see <see cref="BattleLetterboxScaler"/>). All positions are
/// local px with origin = area center, so they line up with the sprite-based board / soul / bullets.
/// Holds: the board text (typewriter), option lists, the player status line, the FIGHT / ACT / ITEM /
/// MERCY buttons, damage numbers and the enemy speech bubble.
/// </summary>
public class BattleUI : MonoBehaviour
{
    public static readonly string[] ButtonLabels = { "FIGHT", "ACT", "ITEM", "MERCY" };

    private const int MaxOptions = 8;
    private const float ButtonY = -102f;
    private const float StatusY = -80f;
    private const float OptionWidth = 130f; // columns are 140 px apart
    private const float HpTextWidth = 70f;

    [SerializeField] private float charactersPerSecond = 30f;

    private RectTransform canvasRect;
    private RectTransform gameArea;
    private RectTransform hud;
    private Rect textArea;

    private TextMeshProUGUI mainText;
    private readonly List<TextMeshProUGUI> options = new List<TextMeshProUGUI>();
    private TextMeshProUGUI statusName, statusHp;
    private Image hpBack, hpFill;
    private readonly List<(Image border, TextMeshProUGUI label)> buttons = new List<(Image, TextMeshProUGUI)>();
    private GameObject bubble;
    private UIPanelAnim bubbleAnim;
    private TextMeshProUGUI bubbleText;
    private TextMeshProUGUI bigText;
    private Coroutine typing;

    public bool IsTyping => typing != null;

    /// <param name="boardTextArea">Inner rect of the board in text mode (local px).</param>
    public void Build(Rect boardTextArea)
    {
        textArea = boardTextArea;

        canvasRect = UIFactory.CreateCanvas("BattleCanvas", transform, 20);
        gameArea = BattleLetterboxScaler.Setup(canvasRect);
        var canvas = canvasRect.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var pad = new Vector2(10f, 6f);
        mainText = CreateText("MainText", textArea.center, textArea.size - pad * 2f, UIFactory.BodyText, Color.white, TextAlignmentOptions.TopLeft, gameArea);

        for (int i = 0; i < MaxOptions; i++)
        {
            var opt = CreateText($"Option{i}", Vector2.zero, new Vector2(OptionWidth, 14f),
                UIFactory.SmallText, Color.white, TextAlignmentOptions.Left, gameArea);
            opt.textWrappingMode = TextWrappingModes.NoWrap;
            opt.overflowMode = TextOverflowModes.Ellipsis;
            opt.enableAutoSizing = false;
            options.Add(opt);
        }
        HideOptions();

        hud = new GameObject("Hud", typeof(RectTransform)).GetComponent<RectTransform>();
        hud.SetParent(gameArea, false);
        hud.sizeDelta = gameArea.sizeDelta;
        hud.anchoredPosition = Vector2.zero;

        // Status line: NAME  LV n   HP [bar] hp / max
        statusName = CreateText("StatusName", new Vector2(-95f, StatusY), new Vector2(120f, 12f), UIFactory.SmallText, Color.white, TextAlignmentOptions.Left, hud);
        statusName.textWrappingMode = TextWrappingModes.NoWrap;
        statusName.overflowMode = TextOverflowModes.Ellipsis;
        statusName.enableAutoSizing = false;
        CreateText("HpLabel", new Vector2(-12f, StatusY), new Vector2(20f, 12f), UIFactory.SmallText, Color.white, TextAlignmentOptions.Left, hud).text = "HP";
        hpBack = CreateImage("HpBack", new Vector2(0f, StatusY), new Vector2(24f, 10f), new Color(0.8f, 0f, 0f), hud);
        hpFill = CreateImage("HpFill", new Vector2(0f, StatusY), new Vector2(24f, 10f), UIFactory.Yellow, hud);
        statusHp = CreateText("StatusHp", new Vector2(60f, StatusY), new Vector2(HpTextWidth, 12f), UIFactory.SmallText, Color.white, TextAlignmentOptions.Left, hud);
        statusHp.textWrappingMode = TextWrappingModes.NoWrap;
        statusHp.overflowMode = TextOverflowModes.Ellipsis;
        statusHp.enableAutoSizing = false;

        for (int i = 0; i < ButtonLabels.Length; i++)
        {
            var center = new Vector2(ButtonX(i), ButtonY);
            var border = CreateImage($"Button{i}", center, new Vector2(66f, 20f), UIFactory.Orange, hud);
            CreateImage($"Button{i}Fill", center, new Vector2(62f, 16f), Color.black, hud);
            // Label right of the heart cursor (ButtonCursorPx), so the heart never covers it.
            var label = CreateText($"Button{i}Label", center + new Vector2(6f, 0f), new Vector2(46f, 16f), UIFactory.SmallText, UIFactory.Orange, TextAlignmentOptions.Center, hud);
            label.text = ButtonLabels[i];
            buttons.Add((border, label));
        }

        bubble = CreateImage("Bubble", Vector2.zero, new Vector2(110f, 40f), Color.white).gameObject;
        bubbleText = CreateText("BubbleText", Vector2.zero, new Vector2(102f, 34f), UIFactory.SmallText, Color.black, TextAlignmentOptions.TopLeft);
        bubbleText.transform.SetParent(bubble.transform, false);
        ((RectTransform)bubbleText.transform).anchoredPosition = Vector2.zero;
        bubbleAnim = UIPanelAnim.Add((RectTransform)bubble.transform, UIPanelAnim.Style.Pop, 0.12f);
        bubbleAnim.HideInstant();

        bigText = CreateText("BigText", new Vector2(0f, 40f), new Vector2(300f, 60f), UIFactory.HugeText, Color.white, TextAlignmentOptions.Center);
        bigText.gameObject.SetActive(false);

        SelectButton(-1);

        // Status line + buttons rise into place as the battle opens.
        UIPanelAnim.Add(hud, UIPanelAnim.Style.FromBelow, 0.3f, 36f).Show(0.15f);
    }

    // ------------------------------------------------------------------ Board text

    public void StartTyping(string text)
    {
        StopTyping();
        mainText.gameObject.SetActive(true);
        mainText.text = text;
        mainText.maxVisibleCharacters = 0;
        mainText.ForceMeshUpdate();
        typing = StartCoroutine(TypeRoutine());
    }

    public void RevealAll()
    {
        StopTyping();
        mainText.maxVisibleCharacters = int.MaxValue;
    }

    public void ClearText()
    {
        StopTyping();
        mainText.text = string.Empty;
    }

    /// <summary>Types each page; X reveals the page, Z goes on.</summary>
    public IEnumerator ShowPages(IEnumerable<string> pages)
    {
        foreach (var page in pages)
        {
            if (string.IsNullOrEmpty(page)) continue;
            StartTyping(page);
            yield return null;
            while (true)
            {
                if (IsTyping && BattleInput.CancelPressed) RevealAll();
                else if (!IsTyping && BattleInput.ConfirmPressed) break;
                yield return null;
            }
            yield return null; // consume the Z press
        }
        ClearText();
    }

    public IEnumerator ShowPages(params string[] pages) => ShowPages((IEnumerable<string>)pages);

    private void StopTyping()
    {
        if (typing != null)
        {
            StopCoroutine(typing);
            typing = null;
        }
    }

    private IEnumerator TypeRoutine()
    {
        int total = mainText.textInfo.characterCount;
        float shown = 0f;
        while (mainText.maxVisibleCharacters < total)
        {
            shown += charactersPerSecond * Time.deltaTime;
            int next = Mathf.Min(total, Mathf.FloorToInt(shown));
            if (next > mainText.maxVisibleCharacters && !char.IsWhiteSpace(mainText.textInfo.characterInfo[next - 1].character))
            {
                AudioManager.Play(Sfx.Blip);
            }
            mainText.maxVisibleCharacters = next;
            yield return null;
        }
        typing = null;
    }

    // ------------------------------------------------------------------ Options (2 columns × 4 rows)

    public void ShowOptions(IList<string> labels, IList<Color> colors = null)
    {
        ClearText();
        for (int i = 0; i < options.Count; i++)
        {
            bool used = i < labels.Count;
            options[i].gameObject.SetActive(used);
            if (!used) continue;
            options[i].text = "* " + labels[i];
            options[i].color = colors != null && i < colors.Count ? colors[i] : Color.white;
            var rt = (RectTransform)options[i].transform;
            rt.anchoredPosition = OptionLabelPx(i) + new Vector2(OptionWidth * 0.5f, 0f); // left-aligned label rect
        }
    }

    public void HideOptions()
    {
        foreach (var o in options) o.gameObject.SetActive(false);
    }

    /// <summary>Where the heart cursor goes for option <paramref name="i"/>.</summary>
    public Vector2 OptionCursorPx(int i) => OptionLabelPx(i) + new Vector2(-8f, 0f);

    private Vector2 OptionLabelPx(int i)
    {
        int col = i % 2, row = i / 2;
        return new Vector2(textArea.xMin + 26f + col * 140f, textArea.yMax - 12f - row * 16f);
    }

    // ------------------------------------------------------------------ Status + buttons

    public void UpdateStatus(PlayerStats stats)
    {
        statusName.text = $"{stats.name.ToUpperInvariant()}   LV {stats.level}";
        float maxW = stats.MaxHP * 1.2f;
        float w = stats.hp * 1.2f;
        var back = (RectTransform)hpBack.transform;
        back.sizeDelta = new Vector2(maxW, 10f);
        back.anchoredPosition = new Vector2(2f + maxW * 0.5f, StatusY);
        var fill = (RectTransform)hpFill.transform;
        fill.sizeDelta = new Vector2(w, 10f);
        fill.anchoredPosition = new Vector2(2f + w * 0.5f, StatusY);
        var hpText = (RectTransform)statusHp.transform;
        hpText.anchoredPosition = new Vector2(2f + maxW + 8f + HpTextWidth * 0.5f, StatusY);
        statusHp.text = $"{stats.hp} / {stats.MaxHP}";
    }

    /// <summary>Highlights button <paramref name="index"/> (-1 = none).</summary>
    public void SelectButton(int index)
    {
        for (int i = 0; i < buttons.Count; i++)
        {
            var c = i == index ? UIFactory.Yellow : UIFactory.Orange;
            buttons[i].border.color = c;
            buttons[i].label.color = c;
        }
    }

    public Vector2 ButtonCursorPx(int i) => new Vector2(ButtonX(i) - 24f, ButtonY);

    private static float ButtonX(int i) => -114f + i * 76f;

    public void SetHudVisible(bool visible)
    {
        hud.gameObject.SetActive(visible);
    }

    // ------------------------------------------------------------------ Effects

    public IEnumerator DamagePopup(Vector2 px, string text, Color color)
    {
        var t = CreateText("Damage", px, new Vector2(80f, 20f), UIFactory.TitleText, color, TextAlignmentOptions.Center);
        t.text = text;
        var rt = (RectTransform)t.transform;
        for (float time = 0f; time < 0.9f; time += Time.deltaTime)
        {
            float hop = time < 0.3f ? Mathf.Sin(time / 0.3f * Mathf.PI) * 8f : 0f;
            rt.anchoredPosition = px + new Vector2(0f, hop);
            yield return null;
        }
        Destroy(t.gameObject);
    }

    public void ShowBubble(Vector2 enemyTopPx, string text)
    {
        bubbleAnim.Show();
        ((RectTransform)bubble.transform).anchoredPosition = enemyTopPx + new Vector2(80f, -20f);
        bubbleText.text = text;
    }

    public void HideBubble() => bubbleAnim.Hide();

    public void ShowBigText(string text, Color color)
    {
        bigText.gameObject.SetActive(true);
        bigText.text = text;
        bigText.color = color;
    }

    public IEnumerator FadeInBigText(string text, Color color, float duration)
    {
        ShowBigText(text, new Color(color.r, color.g, color.b, 0f));
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            bigText.color = new Color(color.r, color.g, color.b, color.a * t / duration);
            yield return null;
        }
        bigText.color = color;
    }

    // ------------------------------------------------------------------ Builders

    private TextMeshProUGUI CreateText(string name, Vector2 centerPx, Vector2 sizePx, float size, Color color, TextAlignmentOptions align, RectTransform parent = null)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent != null ? parent : gameArea, false);
        var rt = (RectTransform)go.transform;
        rt.sizeDelta = sizePx;
        rt.anchoredPosition = centerPx;
        return UIFactory.Style(go.GetComponent<TextMeshProUGUI>(), size, color, align);
    }

    private Image CreateImage(string name, Vector2 centerPx, Vector2 sizePx, Color color, RectTransform parent = null)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent != null ? parent : gameArea, false);
        var rt = (RectTransform)go.transform;
        rt.sizeDelta = sizePx;
        rt.anchoredPosition = centerPx;
        var img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return img;
    }
}
