using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Battle-only: set the Battle canvas to integer scale so SDF text stays crisp (no forced fullscreen).
/// Layout stays in 320x240 reference coords inside a top-left GameArea; a black backdrop fills the screen.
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
        int sw = Screen.width;
        int sh = Screen.height;
        int n = Mathf.Max(1, Mathf.FloorToInt(Mathf.Min(sw / (float)RefWidth, sh / (float)RefHeight)));

        var scaler = canvasRt.GetComponent<CanvasScaler>();
        if (scaler == null) scaler = canvasRt.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
        scaler.scaleFactor = n;

        // Black backdrop fills the entire screen (behind).
        var backdropRt = canvasRt.Find("LetterboxBackdrop") as RectTransform;
        if (backdropRt == null)
        {
            var backdropGo = new GameObject("LetterboxBackdrop", typeof(RectTransform), typeof(Image));
            backdropRt = (RectTransform)backdropGo.transform;
            backdropRt.SetParent(canvasRt, false);
            var img = backdropGo.GetComponent<Image>();
            img.color = Color.black;
            img.raycastTarget = false;
        }
        backdropRt.SetAsFirstSibling();
        backdropRt.anchorMin = Vector2.zero;
        backdropRt.anchorMax = Vector2.one;
        backdropRt.offsetMin = Vector2.zero;
        backdropRt.offsetMax = Vector2.zero;

        // Centered game area 320x240 in reference pixels; BattleUI positions use center coords.
        var gameArea = canvasRt.Find("GameArea") as RectTransform;
        if (gameArea == null)
        {
            var gameAreaGo = new GameObject("GameArea", typeof(RectTransform));
            gameArea = (RectTransform)gameAreaGo.transform;
            gameArea.SetParent(canvasRt, false);
        }
        gameArea.anchorMin = new Vector2(0.5f, 0.5f);
        gameArea.anchorMax = new Vector2(0.5f, 0.5f);
        gameArea.pivot = new Vector2(0.5f, 0.5f);
        gameArea.sizeDelta = new Vector2(RefWidth, RefHeight);
        gameArea.anchoredPosition = Vector2.zero;
        gameArea.SetAsLastSibling();

        // Move existing Battle UI children into GameArea (keep backdrop outside).
        for (int i = canvasRt.childCount - 1; i >= 0; i--)
        {
            var child = canvasRt.GetChild(i) as RectTransform;
            if (child == null) continue;
            if (child == backdropRt || child == gameArea) continue;
            child.SetParent(gameArea, true);
        }

        return gameArea;
    }
}
