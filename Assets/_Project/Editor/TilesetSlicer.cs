using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

/// <summary>
/// Slices Art/Tilesets/Ruins/ruins_tileset.png (background already keyed to transparent).
///
/// Sheet layout (image coordinates, origin top-left):
/// - Tile area: rows 0..6, cols 0..31. Cell (r, c) starts at x = 1 + 21c, y = 1 + 21r, size 20x20
///   (1 px offset + 1 px padding). Sprites are named ruins_r{RR}_c{CC}. Empty cells are skipped.
/// - Object area (y >= 148): free-form props listed in <see cref="Objects"/>, pivot bottom-center.
///
/// Re-running keeps existing sprite IDs (matched by name), so tiles/prefabs stay linked.
/// </summary>
public static class TilesetSlicer
{
    public const string TilesetPath = "Assets/_Project/Art/Tilesets/Ruins/ruins_tileset.png";
    public const int PixelsPerUnit = 20;

    private const int TileSize = 20;
    private const int Stride = 21;
    private const int TileRows = 7;
    private const int TileCols = 32;

    // name, x, y (top-left, image coordinates), w, h
    private static readonly (string name, int x, int y, int w, int h)[] Objects =
    {
        ("obj_button_up",      1, 148, 20, 20),
        ("obj_button_down",   22, 148, 20, 20),
        ("obj_wall_switch_a", 43, 148, 20, 20),
        ("obj_wall_switch_b", 64, 148, 20, 20),
        ("obj_spikes_up",     85, 148, 20, 20),
        ("obj_spikes_down",  106, 148, 20, 20),
        ("obj_knob_red",       1, 169, 20, 20),
        ("obj_knob_blue",     22, 169, 20, 20),
        ("obj_knob_green",    43, 169, 20, 20),
        ("obj_sign",          64, 169, 20, 20),
        ("obj_rock",          85, 169, 20, 20),
        ("obj_hole",         106, 169, 20, 20),
        ("obj_door",           1, 190, 40, 60),
        ("obj_pillar",        44, 190, 36, 60),
        ("obj_pillar_ivy",    85, 190, 36, 60),
        ("obj_pillar_broken",126, 213, 36, 37),
        ("obj_web",           45, 254, 34, 32),
        ("obj_web_small",     83, 271, 20, 19),
        ("obj_candy_bowl",     1, 292, 20, 27),
        ("obj_table",          2, 325, 28, 15),
    };

    public static string TileSpriteName(int row, int col) => $"ruins_r{row:00}_c{col:00}";

    [MenuItem("Tools/Final Gem/1. Slice Ruins Tileset", false, 1)]
    public static void Slice()
    {
        var importer = AssetImporter.GetAtPath(TilesetPath) as TextureImporter;
        if (importer == null)
        {
            Debug.LogError($"[TilesetSlicer] Không tìm thấy {TilesetPath}");
            return;
        }

        ApplyPixelArtSettings(importer, SpriteImportMode.Multiple);
        importer.SaveAndReimport();

        // Read raw pixels from disk so the texture does not need Read/Write enabled.
        var tex = new Texture2D(2, 2);
        tex.LoadImage(File.ReadAllBytes(TilesetPath));
        int width = tex.width;
        int height = tex.height;
        var pixels = tex.GetPixels32();

        var factory = new SpriteDataProviderFactories();
        factory.Init();
        var dataProvider = factory.GetSpriteEditorDataProviderFromObject(importer);
        dataProvider.InitSpriteEditorDataProvider();

        var existingIds = new Dictionary<string, GUID>();
        foreach (var r in dataProvider.GetSpriteRects())
        {
            existingIds[r.name] = r.spriteID;
        }

        var rects = new List<SpriteRect>();

        for (int row = 0; row < TileRows; row++)
        {
            for (int col = 0; col < TileCols; col++)
            {
                int x = 1 + Stride * col;
                int yTop = 1 + Stride * row;
                int y = height - yTop - TileSize;
                if (IsEmpty(pixels, width, x, y, TileSize, TileSize)) continue;

                rects.Add(MakeRect(TileSpriteName(row, col), new Rect(x, y, TileSize, TileSize),
                    SpriteAlignment.Center, existingIds));
            }
        }

        foreach (var o in Objects)
        {
            var rect = new Rect(o.x, height - o.y - o.h, o.w, o.h);
            rects.Add(MakeRect(o.name, rect, SpriteAlignment.BottomCenter, existingIds));
        }

        Object.DestroyImmediate(tex);

        dataProvider.SetSpriteRects(rects.ToArray());

        var nameProvider = dataProvider.GetDataProvider<ISpriteNameFileIdDataProvider>();
        if (nameProvider != null)
        {
            var pairs = new List<SpriteNameFileIdPair>();
            foreach (var r in rects) pairs.Add(new SpriteNameFileIdPair(r.name, r.spriteID));
            nameProvider.SetNameFileIdPairs(pairs);
        }

        dataProvider.Apply();
        importer.SaveAndReimport();

        Debug.Log($"[TilesetSlicer] Đã cắt {rects.Count} sprite từ {TilesetPath}");
    }

    public static void ApplyPixelArtSettings(TextureImporter importer, SpriteImportMode mode)
    {
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = mode;
        importer.spritePixelsPerUnit = PixelsPerUnit;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.alphaIsTransparency = true;

        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        settings.spriteExtrude = 0;
        settings.spriteGenerateFallbackPhysicsShape = false;
        importer.SetTextureSettings(settings);
    }

    private static SpriteRect MakeRect(string name, Rect rect, SpriteAlignment alignment,
        Dictionary<string, GUID> existingIds)
    {
        return new SpriteRect
        {
            name = name,
            rect = rect,
            alignment = alignment,
            pivot = alignment == SpriteAlignment.BottomCenter ? new Vector2(0.5f, 0f) : new Vector2(0.5f, 0.5f),
            spriteID = existingIds.TryGetValue(name, out var id) ? id : GUID.Generate(),
        };
    }

    private static bool IsEmpty(Color32[] pixels, int width, int x, int y, int w, int h)
    {
        for (int py = y; py < y + h; py++)
        {
            for (int px = x; px < x + w; px++)
            {
                if (pixels[py * width + px].a != 0) return false;
            }
        }
        return true;
    }
}
