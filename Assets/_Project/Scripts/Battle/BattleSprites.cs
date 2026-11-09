using UnityEngine;

/// <summary>
/// Placeholder battle sprites generated in code (README: placeholders until Phase 6).
/// All are white so they can be tinted; filter mode Point for crisp pixels.
/// </summary>
public static class BattleSprites
{
    /// <summary>Screen pixels per world unit (matches the Pixel Perfect Camera, PPU 20).</summary>
    public const float PPU = 20f;

    private static Sprite square, heart, brokenHeart, circle, arrowDown;

    /// <summary>1×1 world unit square, pivot center. Scale it to the wanted size.</summary>
    public static Sprite Square => square != null ? square : square = Make(new[] { "#" }, 1f);

    /// <summary>Soul heart, 9×8 px, pivot center.</summary>
    public static Sprite Heart => heart != null ? heart : heart = Make(new[]
    {
        ".##...##.",
        "####.####",
        "#########",
        "#########",
        ".#######.",
        "..#####..",
        "...###...",
        "....#....",
    }, PPU);

    /// <summary>Soul heart with a crack down the middle (Game Over), 9×8 px, pivot center.</summary>
    public static Sprite BrokenHeart => brokenHeart != null ? brokenHeart : brokenHeart = Make(new[]
    {
        ".##...##.",
        "####.####",
        "###.#####",
        "####.####",
        ".##.####.",
        "..##.##..",
        "...#.#...",
        "....#....",
    }, PPU);

    /// <summary>"Press Z" arrow under a finished text page, 7×4 px.</summary>
    public static Sprite ArrowDown => arrowDown != null ? arrowDown : arrowDown = Make(new[]
    {
        "#######",
        ".#####.",
        "..###..",
        "...#...",
    }, PPU);

    /// <summary>8×8 px disc, pivot center (scale = diameter_px / 8).</summary>
    public static Sprite Circle => circle != null ? circle : circle = Make(new[]
    {
        "..####..",
        ".######.",
        "########",
        "########",
        "########",
        "########",
        ".######.",
        "..####..",
    }, PPU);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => square = heart = brokenHeart = circle = arrowDown = null;

    private static Sprite Make(string[] rows, float ppu)
    {
        int h = rows.Length, w = rows[0].Length;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp,
        };
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                // rows[0] is the top row; texture y = 0 is the bottom.
                tex.SetPixel(x, h - 1 - y, rows[y][x] == '#' ? Color.white : Color.clear);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), ppu);
    }

    /// <summary>Creates a child SpriteRenderer.</summary>
    public static SpriteRenderer CreateRenderer(string name, Transform parent, Sprite sprite, Color color, int order)
    {
        var go = new GameObject(name, typeof(SpriteRenderer));
        go.transform.SetParent(parent, false);
        var sr = go.GetComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingLayerName = "UI";
        sr.sortingOrder = order;
        return sr;
    }

    /// <summary>Screen pixels → world units.</summary>
    public static Vector3 Px(float x, float y) => new Vector3(x / PPU, y / PPU, 0f);
}
