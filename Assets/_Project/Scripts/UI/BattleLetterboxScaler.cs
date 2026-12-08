using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

/// <summary>
/// Battle-only: integer-scale the UI so SDF text stays crisp, and center the 320x240 layout over the
/// exact area the Pixel Perfect Camera renders the battle into.
/// The black bars only fill the space OUTSIDE the game area. They must never be one full-screen
/// overlay: an overlay canvas draws on top of every camera, so that would hide the camera-rendered
/// board, enemies, soul, bullets and fight minigame (only the overlay text/buttons would remain).
/// </summary>
public static class BattleLetterboxScaler
{
    public const int RefWidth = 320;
    public const int RefHeight = 240;

    /// <summary>
    /// Apply to the Battle canvas root (ScreenSpaceOverlay). Returns the RectTransform to parent Battle UI
    /// in the 320x240 centered area (BattleUI uses center-based anchoredPosition, same as old WorldSpace).
    /// </summary>
    public static RectTransform Setup(RectTransform canvasRt)
    {
        // Older builds used a single full-screen backdrop, which hid the whole camera-rendered battle.
        var oldBackdrop = canvasRt.Find("LetterboxBackdrop");
        if (oldBackdrop != null) Object.Destroy(oldBackdrop.gameObject);

        var scaler = canvasRt.GetComponent<CanvasScaler>();
        if (scaler == null) scaler = canvasRt.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;

        var gameArea = canvasRt.Find("GameArea") as RectTransform;
        if (gameArea == null)
        {
            var gameAreaGo = new GameObject("GameArea", typeof(RectTransform));
            gameArea = (RectTransform)gameAreaGo.transform;
            gameArea.SetParent(canvasRt, false);
        }
        gameArea.anchorMin = gameArea.anchorMax = gameArea.pivot = new Vector2(0.5f, 0.5f);
        gameArea.sizeDelta = new Vector2(RefWidth, RefHeight);
        gameArea.anchoredPosition = Vector2.zero;

        var tracker = canvasRt.GetComponent<BattleLetterboxTracker>();
        if (tracker == null) tracker = canvasRt.gameObject.AddComponent<BattleLetterboxTracker>();
        tracker.Bind(canvasRt, gameArea, scaler);

        // Move any existing Battle UI children into GameArea (keep the letterbox bars outside).
        for (int i = canvasRt.childCount - 1; i >= 0; i--)
        {
            var child = canvasRt.GetChild(i) as RectTransform;
            if (child == null) continue;
            if (child == gameArea) continue;
            if (child.name == BattleLetterboxTracker.BarsName) continue;
            child.SetParent(gameArea, true);
        }

        tracker.Apply();
        gameArea.SetAsLastSibling();
        return gameArea;
    }
}

/// <summary>
/// Keeps the 320x240 game area and the surrounding black bars in sync with the screen size. The bars
/// sit outside the game area only, so the camera-rendered battle stays visible through the hole.
/// </summary>
public sealed class BattleLetterboxTracker : MonoBehaviour
{
    public const string BarsName = "LetterboxBars";

    private RectTransform canvasRt;
    private RectTransform gameArea;
    private CanvasScaler scaler;
    private RectTransform bars;
    private RectTransform top, bottom, left, right;
    private int lastWidth, lastHeight;

    public void Bind(RectTransform canvas, RectTransform area, CanvasScaler canvasScaler)
    {
        canvasRt = canvas;
        gameArea = area;
        scaler = canvasScaler;
        lastWidth = 0;
        lastHeight = 0;
    }

    private void LateUpdate()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight) Apply();
    }

    public void Apply()
    {
        if (canvasRt == null || gameArea == null || scaler == null) return;

        int n = ComputeScale();
        scaler.scaleFactor = n;

        gameArea.anchorMin = gameArea.anchorMax = gameArea.pivot = new Vector2(0.5f, 0.5f);
        gameArea.sizeDelta = new Vector2(BattleLetterboxScaler.RefWidth, BattleLetterboxScaler.RefHeight);
        gameArea.anchoredPosition = Vector2.zero;

        EnsureBars();

        // ConstantPixelSize: 1 canvas unit = n screen pixels, so the canvas covers screen / n units.
        Vector2 canvasSize = new Vector2(Screen.width, Screen.height) / n;
        float leftW = Mathf.Max(0f, (canvasSize.x - BattleLetterboxScaler.RefWidth) * 0.5f);
        float rightW = Mathf.Max(0f, (canvasSize.x - BattleLetterboxScaler.RefWidth) * 0.5f);
        float topH = Mathf.Max(0f, (canvasSize.y - BattleLetterboxScaler.RefHeight) * 0.5f);
        float bottomH = Mathf.Max(0f, (canvasSize.y - BattleLetterboxScaler.RefHeight) * 0.5f);

        PlaceBar(left, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(leftW, 0f));
        PlaceBar(right, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(1f, 0.5f), new Vector2(rightW, 0f));
        PlaceBar(top, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, topH));
        PlaceBar(bottom, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, bottomH));

        bars.SetAsFirstSibling();
        gameArea.SetAsLastSibling();

        lastWidth = Screen.width;
        lastHeight = Screen.height;
    }

    private static void PlaceBar(RectTransform bar, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 sizeDelta)
    {
        bar.anchorMin = anchorMin;
        bar.anchorMax = anchorMax;
        bar.pivot = pivot;
        bar.sizeDelta = sizeDelta;
        bar.anchoredPosition = Vector2.zero;
    }

    private void EnsureBars()
    {
        if (bars == null)
        {
            bars = canvasRt.Find(BarsName) as RectTransform;
            if (bars == null)
            {
                var go = new GameObject(BarsName, typeof(RectTransform));
                bars = (RectTransform)go.transform;
                bars.SetParent(canvasRt, false);
                bars.anchorMin = Vector2.zero;
                bars.anchorMax = Vector2.one;
                bars.offsetMin = bars.offsetMax = Vector2.zero;
            }
        }

        top = GetOrCreateBar("Top");
        bottom = GetOrCreateBar("Bottom");
        left = GetOrCreateBar("Left");
        right = GetOrCreateBar("Right");
    }

    private RectTransform GetOrCreateBar(string barName)
    {
        var t = bars.Find(barName) as RectTransform;
        if (t != null) return t;

        var go = new GameObject(barName, typeof(RectTransform), typeof(Image));
        t = (RectTransform)go.transform;
        t.SetParent(bars, false);
        var img = go.GetComponent<Image>();
        img.color = Color.black;
        img.raycastTarget = false;
        return t;
    }

    private static int ComputeScale()
    {
        // Match the camera's own integer zoom so the UI lines up with the rendered battle exactly.
        var ppc = FindFirstObjectByType<PixelPerfectCamera>();
        if (ppc != null && ppc.refResolutionX == BattleLetterboxScaler.RefWidth && ppc.refResolutionY == BattleLetterboxScaler.RefHeight)
            return Mathf.Max(1, ppc.pixelRatio);

        int n = Mathf.Min(Screen.width / BattleLetterboxScaler.RefWidth, Screen.height / BattleLetterboxScaler.RefHeight);
        return Mathf.Max(1, n);
    }
}
