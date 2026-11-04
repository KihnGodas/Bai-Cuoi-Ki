using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Helpers to build the Undertale-style screen-space UI in code (white-bordered black boxes,
/// pixel text, heart cursor) at a 320×240 reference resolution. Positions are in reference
/// pixels from the parent's top-left corner, y going down.
/// </summary>
public static class UIFactory
{
    // ---------------------------------------------------------------- Theme

    public static readonly Color Yellow = new Color(1f, 1f, 0.25f);
    public static readonly Color Orange = new Color(1f, 0.5f, 0.15f);
    public static readonly Color Gray = new Color(0.5f, 0.5f, 0.5f);
    public const float BorderWidth = 3f;

    // Text sizes. KVN-97 is drawn on a 9 px em; the canvas scale is 3 / 4.5 / 6 at 720p / 1080p / 1440p,
    // so multiples of 6 keep every font pixel the same width on all three. Use only these sizes.
    /// <summary>Dense menus / status lines (≈ 8 px per letter). One font pixel per reference pixel.</summary>
    public const float SmallText = 9f;
    /// <summary>Dialogue and battle board text.</summary>
    public const float BodyText = 12f;
    /// <summary>Damage numbers, screen headings.</summary>
    public const float TitleText = 18f;
    /// <summary>GAME OVER, game title.</summary>
    public const float HugeText = 36f;

    /// <summary>Heart cursor offset from the top-left of the label it points at.</summary>
    public static readonly Vector2 CursorOffset = new Vector2(-13f, 3f);

    private static TMP_FontAsset font;
    private static bool fontLoaded;

    public static TMP_FontAsset Font
    {
        get
        {
            if (!fontLoaded)
            {
                font = Resources.Load<TMP_FontAsset>(DialogueBox.FontResourcePath);
                fontLoaded = true;
            }
            return font;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        font = null;
        fontLoaded = false;
    }

    /// <summary>Overlay canvas scaled from 320×240. Returns its RectTransform.</summary>
    public static RectTransform CreateCanvas(string name, Transform parent, int sortingOrder)
    {
        var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler));
        go.transform.SetParent(parent, false);
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sortingOrder;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(320f, 240f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        return (RectTransform)go.transform;
    }

    /// <summary>Empty container of the given size, centered in its parent.</summary>
    public static RectTransform CreateCentered(string name, RectTransform parent, Vector2 size)
    {
        var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;
        rt.anchoredPosition = Vector2.zero;
        return rt;
    }

    /// <summary>White border + black fill. Returns the fill (put the content in it); its parent is the whole box.</summary>
    public static RectTransform CreateBox(string name, RectTransform parent, Vector2 topLeft, Vector2 size)
    {
        var border = CreateImage(name, parent, topLeft, size, Color.white);
        var fill = CreateImage("Fill", border, new Vector2(BorderWidth, BorderWidth),
            size - Vector2.one * (BorderWidth * 2f), Color.black);
        return fill;
    }

    public static RectTransform CreateImage(string name, RectTransform parent, Vector2 topLeft, Vector2 size, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        var rt = Place(go, parent, topLeft, size);
        var img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return rt;
    }

    public static TextMeshProUGUI CreateText(string name, RectTransform parent, Vector2 topLeft, Vector2 size,
        float fontSize, Color color, TextAlignmentOptions align = TextAlignmentOptions.TopLeft)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        Place(go, parent, topLeft, size);
        return Style(go.GetComponent<TextMeshProUGUI>(), fontSize, color, align);
    }

    /// <summary>Project font + common settings, for texts built outside this factory (battle, dialogue).</summary>
    public static TextMeshProUGUI Style(TextMeshProUGUI t, float fontSize, Color color, TextAlignmentOptions align = TextAlignmentOptions.TopLeft)
    {
        if (Font != null) t.font = Font;
        t.fontSize = fontSize;
        t.color = color;
        t.alignment = align;
        t.textWrappingMode = TextWrappingModes.Normal;
        t.overflowMode = TextOverflowModes.Overflow;
        t.raycastTarget = false;
        return t;
    }

    /// <summary>Full-screen black panel that hides whatever is behind a menu.</summary>
    public static RectTransform CreateBackdrop(RectTransform parent, float alpha = 1f)
    {
        var rt = CreateImage("Backdrop", parent, Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, alpha));
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return rt;
    }

    /// <summary>Horizontal bar (gray back, colored fill). Set the fill with <see cref="SetBar"/>.</summary>
    public static RectTransform CreateBar(string name, RectTransform parent, Vector2 topLeft, Vector2 size, Color fill)
    {
        var back = CreateImage(name, parent, topLeft, size, Gray);
        CreateImage("Fill", back, Vector2.zero, size, fill);
        return back;
    }

    public static void SetBar(RectTransform bar, float value)
    {
        var fill = (RectTransform)bar.GetChild(0);
        fill.sizeDelta = new Vector2(Mathf.Round(bar.sizeDelta.x * Mathf.Clamp01(value)), bar.sizeDelta.y);
    }

    /// <summary>
    /// Single-line label that never wraps: a text too long for its box (long item / place names in
    /// the wide monospace KVN-97 font) shrinks down to <paramref name="minSize"/> instead.
    /// </summary>
    public static TextMeshProUGUI FitOneLine(TextMeshProUGUI t, float minSize = 6f)
    {
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.fontSizeMax = t.fontSize;
        t.fontSizeMin = minSize;
        t.enableAutoSizing = true;
        return t;
    }

    /// <summary>Red heart cursor (9×8 px). Move it with <see cref="MoveTo"/>.</summary>
    public static RectTransform CreateHeart(RectTransform parent)
    {
        var rt = CreateImage("Heart", parent, Vector2.zero, new Vector2(9f, 8f), Color.red);
        rt.GetComponent<Image>().sprite = BattleSprites.Heart;
        return rt;
    }

    public static void MoveTo(RectTransform rt, Vector2 topLeft) => rt.anchoredPosition = new Vector2(topLeft.x, -topLeft.y);

    private static RectTransform Place(GameObject go, RectTransform parent, Vector2 topLeft, Vector2 size)
    {
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
        rt.sizeDelta = size;
        MoveTo(rt, topLeft);
        return rt;
    }
}
