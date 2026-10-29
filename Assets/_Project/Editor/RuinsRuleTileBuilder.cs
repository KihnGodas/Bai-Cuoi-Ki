using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Builds Rule Tiles, plain Tiles, the Tile Palette and environment prefabs from the
/// sliced Ruins tileset (run "1. Slice Ruins Tileset" first). Safe to re-run: assets are
/// overwritten in place, so references from scenes stay valid.
///
/// Lookup table — sprite ruins_rRR_cCC (row, col) → role:
///   Floor   r4c8 fill | r0c18 r0c19 r1c18 r1c19 chamfer TL/TR/BL/BR (next to empty)
///           r2c15 r2c16 r3c15 r3c16 rounded TL/TR/BL/BR (wrapped by path)
///   Path    r4c7 fill | r2c13 r2c14 r3c13 r3c14 rounded TL/TR/BL/BR (next to floor)
///   Wall    r2c0 / r2c1 / r2c2 left/mid/right, r3c0..c2 bottom row, r0c0..c2 mid variants
///   WallDk  r2c3 / r2c4,c5 / r2c6, r3c3..c6 bottom row, r0c3..c4 mid variants
///   Leaves  r4c18..20 top, r5c18..20 mid, r6c18 / r6c20 bottom corners
///   Flowers r4c14..16 top, r5c14..16 bottom
///   Other   r4c9 dark floor, r5c9 cracked floor, r6c21 spikes up, r6c22 spikes down,
///           r6c23 water, r4c17 floor switch, r6c14..17 ivy, r4..6 c24..31 floor decals
/// </summary>
public static class RuinsRuleTileBuilder
{
    private const string Root = "Assets/_Project/Art/Tilesets/Ruins";
    private const string RuleTileDir = Root + "/RuleTiles";
    private const string TileDir = Root + "/Tiles";
    private const string PaletteDir = Root + "/Palettes";
    private const string PaletteName = "Ruins";
    private const string CollisionSpritePath = TileDir + "/collision.png";
    private const string PrefabDir = "Assets/_Project/Prefabs/Environment";
    public const string RoomGridPrefabPath = PrefabDir + "/RoomGrid.prefab";

    private static readonly Vector3Int N = Vector3Int.up;
    private static readonly Vector3Int S = Vector3Int.down;
    private static readonly Vector3Int W = Vector3Int.left;
    private static readonly Vector3Int E = Vector3Int.right;

    private const int This = RuleTile.TilingRuleOutput.Neighbor.This;
    private const int NotThis = RuleTile.TilingRuleOutput.Neighbor.NotThis;
    private const int Empty = RuinsRuleTile.Neighbor.Empty;
    private const int Floor = RuinsRuleTile.Neighbor.Floor;
    private const int Path = RuinsRuleTile.Neighbor.Path;

    private static Dictionary<string, Sprite> sprites;

    [MenuItem("Tools/Final Gem/2. Build Ruins Rule Tiles + Palette", false, 2)]
    public static void BuildAll()
    {
        if (!LoadSprites()) return;

        EnsureFolder(RuleTileDir);
        EnsureFolder(TileDir);
        EnsureFolder(PaletteDir);

        var ruleTiles = BuildRuleTiles();
        var collision = BuildCollisionTile();
        var plainTiles = BuildPlainTiles();
        BuildPalette(ruleTiles, collision, plainTiles);

        AssetDatabase.SaveAssets();
        Debug.Log($"[RuinsRuleTileBuilder] Đã tạo {ruleTiles.Count} Rule Tile, {plainTiles.Count} Tile và palette '{PaletteName}'.");
    }

    [MenuItem("Tools/Final Gem/3. Build Ruins Prefabs", false, 3)]
    public static void BuildPrefabs()
    {
        if (!LoadSprites()) return;
        EnsureFolder(PrefabDir);

        BuildRoomGridPrefab();

        // prefab name, sprite, has collider
        var props = new (string name, string sprite, bool solid)[]
        {
            ("Door", "obj_door", true),
            ("Pillar", "obj_pillar", true),
            ("PillarIvy", "obj_pillar_ivy", true),
            ("PillarBroken", "obj_pillar_broken", true),
            ("Sign", "obj_sign", true),
            ("Rock", "obj_rock", true),
            ("CandyBowl", "obj_candy_bowl", true),
            ("Table", "obj_table", true),
            ("FloorButton", "obj_button_up", false),
            ("Web", "obj_web", false),
            ("WebSmall", "obj_web_small", false),
        };
        foreach (var p in props) BuildPropPrefab(p.name, sprites[p.sprite], p.solid);

        AssetDatabase.SaveAssets();
        Debug.Log($"[RuinsRuleTileBuilder] Đã tạo RoomGrid + {props.Length} prefab vật thể trong {PrefabDir}.");
    }

    // ---------------------------------------------------------------- Rule Tiles

    private static List<TileBase> BuildRuleTiles()
    {
        var floor = CreateRuleTile("RT_Ruins_Floor", RuinsRuleTile.Group.Floor, T(4, 8));
        floor.m_TilingRules = new List<RuleTile.TilingRule>
        {
            Rule(T(0, 18), (N, Empty), (W, Empty)),
            Rule(T(0, 19), (N, Empty), (E, Empty)),
            Rule(T(1, 18), (S, Empty), (W, Empty)),
            Rule(T(1, 19), (S, Empty), (E, Empty)),
            Rule(T(2, 15), (N, Path), (W, Path)),
            Rule(T(2, 16), (N, Path), (E, Path)),
            Rule(T(3, 15), (S, Path), (W, Path)),
            Rule(T(3, 16), (S, Path), (E, Path)),
        };

        var path = CreateRuleTile("RT_Ruins_Path", RuinsRuleTile.Group.Path, T(4, 7));
        path.m_TilingRules = new List<RuleTile.TilingRule>
        {
            Rule(T(2, 13), (N, Floor), (W, Floor)),
            Rule(T(2, 14), (N, Floor), (E, Floor)),
            Rule(T(3, 13), (S, Floor), (W, Floor)),
            Rule(T(3, 14), (S, Floor), (E, Floor)),
        };

        var wall = BuildWall("RT_Ruins_Wall",
            left: T(2, 0), right: T(2, 2), mid: new[] { T(2, 1), T(0, 0), T(0, 1), T(0, 2) },
            bottomLeft: T(3, 0), bottomRight: T(3, 2), bottomMid: new[] { T(3, 1) });

        var wallDark = BuildWall("RT_Ruins_WallDark",
            left: T(2, 3), right: T(2, 6), mid: new[] { T(2, 4), T(2, 5), T(0, 3), T(0, 4) },
            bottomLeft: T(3, 3), bottomRight: T(3, 6), bottomMid: new[] { T(3, 4), T(3, 5) });

        var leaves = CreateRuleTile("RT_Ruins_Leaves", RuinsRuleTile.Group.Decor, T(5, 19));
        leaves.m_TilingRules = new List<RuleTile.TilingRule>
        {
            Rule(T(4, 18), (N, NotThis), (W, NotThis)),
            Rule(T(4, 20), (N, NotThis), (E, NotThis)),
            Rule(T(4, 19), (N, NotThis)),
            Rule(T(6, 18), (S, NotThis), (W, NotThis)),
            Rule(T(6, 20), (S, NotThis), (E, NotThis)),
            Rule(T(5, 18), (W, NotThis)),
            Rule(T(5, 20), (E, NotThis)),
        };

        var flowers = CreateRuleTile("RT_Ruins_Flowers", RuinsRuleTile.Group.Decor, T(5, 15));
        flowers.m_TilingRules = new List<RuleTile.TilingRule>
        {
            Rule(T(4, 14), (N, NotThis), (W, NotThis)),
            Rule(T(4, 16), (N, NotThis), (E, NotThis)),
            Rule(T(4, 15), (N, NotThis)),
            Rule(T(5, 14), (W, NotThis)),
            Rule(T(5, 16), (E, NotThis)),
        };

        var all = new List<TileBase> { floor, path, wall, wallDark, leaves, flowers };
        foreach (var t in all) EditorUtility.SetDirty(t);
        return all;
    }

    private static RuinsRuleTile BuildWall(string name, Sprite left, Sprite right, Sprite[] mid,
        Sprite bottomLeft, Sprite bottomRight, Sprite[] bottomMid)
    {
        var wall = CreateRuleTile(name, RuinsRuleTile.Group.Wall, mid[0]);
        wall.m_TilingRules = new List<RuleTile.TilingRule>
        {
            Rule(bottomLeft, (S, NotThis), (W, NotThis)),
            Rule(bottomRight, (S, NotThis), (E, NotThis)),
            RandomRule(bottomMid, (S, NotThis)),
            Rule(left, (W, NotThis)),
            Rule(right, (E, NotThis)),
            RandomRule(mid),
        };
        return wall;
    }

    private static RuinsRuleTile CreateRuleTile(string name, RuinsRuleTile.Group group, Sprite defaultSprite)
    {
        string assetPath = $"{RuleTileDir}/{name}.asset";
        var tile = AssetDatabase.LoadAssetAtPath<RuinsRuleTile>(assetPath);
        if (tile == null)
        {
            tile = ScriptableObject.CreateInstance<RuinsRuleTile>();
            AssetDatabase.CreateAsset(tile, assetPath);
        }
        tile.group = group;
        tile.m_DefaultSprite = defaultSprite;
        tile.m_DefaultColliderType = Tile.ColliderType.None;
        return tile;
    }

    private static RuleTile.TilingRule Rule(Sprite sprite, params (Vector3Int pos, int neighbor)[] neighbors)
    {
        return RandomRule(new[] { sprite }, neighbors);
    }

    private static RuleTile.TilingRule RandomRule(Sprite[] options, params (Vector3Int pos, int neighbor)[] neighbors)
    {
        return new RuleTile.TilingRule
        {
            m_Sprites = options,
            m_Output = options.Length > 1
                ? RuleTile.TilingRuleOutput.OutputSprite.Random
                : RuleTile.TilingRuleOutput.OutputSprite.Single,
            m_ColliderType = Tile.ColliderType.None,
            m_NeighborPositions = neighbors.Select(n => n.pos).ToList(),
            m_Neighbors = neighbors.Select(n => n.neighbor).ToList(),
        };
    }

    // ---------------------------------------------------------------- Plain tiles

    private static Tile BuildCollisionTile()
    {
        if (!File.Exists(CollisionSpritePath))
        {
            var tex = new Texture2D(20, 20, TextureFormat.RGBA32, false);
            var px = Enumerable.Repeat(new Color32(255, 0, 0, 90), 400).ToArray();
            for (int i = 0; i < 20; i++)
            {
                // 1 px outline so neighbouring cells stay readable in the Scene view
                px[i] = px[i * 20] = px[i * 20 + 19] = px[380 + i] = new Color32(255, 0, 0, 200);
            }
            tex.SetPixels32(px);
            File.WriteAllBytes(CollisionSpritePath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(CollisionSpritePath);
        }

        var importer = (TextureImporter)AssetImporter.GetAtPath(CollisionSpritePath);
        TilesetSlicer.ApplyPixelArtSettings(importer, SpriteImportMode.Single);
        importer.SaveAndReimport();

        var tile = LoadOrCreate<Tile>($"{TileDir}/T_Collision.asset");
        tile.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(CollisionSpritePath);
        tile.colliderType = Tile.ColliderType.Grid;
        EditorUtility.SetDirty(tile);
        return tile;
    }

    private static List<(int row, int col, Tile tile)> BuildPlainTiles()
    {
        var result = new List<(int, int, Tile)>();
        foreach (var kv in sprites)
        {
            if (!TryParseCell(kv.Key, out int row, out int col)) continue;

            var tile = LoadOrCreate<Tile>($"{TileDir}/T_r{row:00}_c{col:00}.asset");
            tile.sprite = kv.Value;
            tile.colliderType = Tile.ColliderType.None;
            EditorUtility.SetDirty(tile);
            result.Add((row, col, tile));
        }
        return result;
    }

    // ---------------------------------------------------------------- Palette

    private static void BuildPalette(List<TileBase> ruleTiles, Tile collision,
        List<(int row, int col, Tile tile)> plainTiles)
    {
        string prefabPath = $"{PaletteDir}/{PaletteName}.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) == null)
        {
            GridPaletteUtility.CreateNewPalette(PaletteDir, PaletteName, GridLayout.CellLayout.Rectangle,
                GridPalette.CellSizing.Automatic, Vector3.one, GridLayout.CellSwizzle.XYZ);
        }

        var root = PrefabUtility.LoadPrefabContents(prefabPath);
        try
        {
            var tilemap = root.GetComponentInChildren<Tilemap>();
            tilemap.ClearAllTiles();

            // Top row: Rule Tiles + collision. Below: the sheet, laid out like the source image.
            for (int i = 0; i < ruleTiles.Count; i++) tilemap.SetTile(new Vector3Int(i, 0, 0), ruleTiles[i]);
            tilemap.SetTile(new Vector3Int(ruleTiles.Count + 1, 0, 0), collision);
            foreach (var (row, col, tile) in plainTiles) tilemap.SetTile(new Vector3Int(col, -2 - row, 0), tile);

            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    // ---------------------------------------------------------------- Prefabs

    private static void BuildRoomGridPrefab()
    {
        var grid = new GameObject("RoomGrid", typeof(Grid));
        try
        {
            AddTilemap(grid, "TM_Floor", "Ground", 0);
            AddTilemap(grid, "TM_FloorDetail", "Ground", 1);
            // Chunk mode sorts the whole tilemap as one item: keep walls behind the Y-sorted player / props.
            AddTilemap(grid, "TM_Walls", "Objects", -10);
            AddTilemap(grid, "TM_Above", "Above", 0);

            var collision = AddTilemap(grid, "TM_Collision", "Above", 100);
            var tmCollider = collision.AddComponent<TilemapCollider2D>();
            tmCollider.compositeOperation = Collider2D.CompositeOperation.Merge;
            collision.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
            collision.GetComponent<CompositeCollider2D>().geometryType = CompositeCollider2D.GeometryType.Polygons;
            collision.AddComponent<HideRendererOnPlay>();

            PrefabUtility.SaveAsPrefabAsset(grid, RoomGridPrefabPath);
        }
        finally
        {
            Object.DestroyImmediate(grid);
        }
    }

    private static GameObject AddTilemap(GameObject grid, string name, string sortingLayer, int order)
    {
        var go = new GameObject(name, typeof(Tilemap), typeof(TilemapRenderer));
        go.transform.SetParent(grid.transform, false);
        var renderer = go.GetComponent<TilemapRenderer>();
        renderer.sortingLayerName = sortingLayer;
        renderer.sortingOrder = order;
        if (name == "TM_Collision") go.AddComponent<CompositeCollider2D>(); // also adds Rigidbody2D
        return go;
    }

    private static readonly HashSet<string> FloorProps = new HashSet<string> { "FloorButton" };

    private static void BuildPropPrefab(string name, Sprite sprite, bool solid)
    {
        var go = new GameObject(name);
        try
        {
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            // Sort by the base (pivot), not the middle of a tall sprite. Flat floor props sit under the player.
            sr.spriteSortPoint = SpriteSortPoint.Pivot;
            if (FloorProps.Contains(name))
            {
                sr.sortingLayerName = "Ground";
                sr.sortingOrder = 5;
            }
            else sr.sortingLayerName = "Objects";

            if (solid)
            {
                // Pivot is bottom-center: block only the base so the player can walk "behind" tall props.
                var size = sprite.bounds.size;
                var box = go.AddComponent<BoxCollider2D>();
                box.size = new Vector2(size.x * 0.8f, Mathf.Min(size.y, 0.6f));
                box.offset = new Vector2(0f, box.size.y / 2f);
            }

            PrefabUtility.SaveAsPrefabAsset(go, $"{PrefabDir}/{name}.prefab");
        }
        finally
        {
            Object.DestroyImmediate(go);
        }
    }

    // ---------------------------------------------------------------- Helpers

    private static bool LoadSprites()
    {
        sprites = AssetDatabase.LoadAllAssetsAtPath(TilesetSlicer.TilesetPath)
            .OfType<Sprite>()
            .ToDictionary(s => s.name);

        if (sprites.Count == 0)
        {
            Debug.LogError("[RuinsRuleTileBuilder] Chưa có sprite nào. Chạy 'Tools/Final Gem/1. Slice Ruins Tileset' trước.");
            return false;
        }
        return true;
    }

    private static Sprite T(int row, int col)
    {
        string name = TilesetSlicer.TileSpriteName(row, col);
        if (!sprites.TryGetValue(name, out var sprite))
        {
            throw new KeyNotFoundException($"[RuinsRuleTileBuilder] Thiếu sprite {name} — kiểm tra lại bước Slice.");
        }
        return sprite;
    }

    private static bool TryParseCell(string spriteName, out int row, out int col)
    {
        row = col = -1;
        // ruins_rRR_cCC
        return spriteName.Length == 13 && spriteName.StartsWith("ruins_r")
            && int.TryParse(spriteName.Substring(7, 2), out row)
            && int.TryParse(spriteName.Substring(11, 2), out col);
    }

    private static TAsset LoadOrCreate<TAsset>(string path) where TAsset : ScriptableObject
    {
        var asset = AssetDatabase.LoadAssetAtPath<TAsset>(path);
        if (asset != null) return asset;
        asset = ScriptableObject.CreateInstance<TAsset>();
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
    }
}
