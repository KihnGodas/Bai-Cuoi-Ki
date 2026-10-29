using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

/// <summary>
/// Shared toolkit for building the Ruins levels from code (Phase 5), the same way
/// <see cref="Phase4Setup"/> builds Puzzle_Test:
///   <see cref="Begin"/> opens the level scene (copying <see cref="TemplateScenePath"/> the first
///   time, to inherit its Pixel Perfect camera, Global Light 2D and player), deletes the old
///   "RoomGrid_*" / "Gameplay" objects and adds a fresh RoomGrid; the level code then paints
///   floor / walls and places objects; <see cref="Finish"/> surrounds every floor cell with
///   collision, builds the collider geometry, adds the scene to Build Settings and saves it.
/// All coordinates are tile cells (1 unit); object pivots sit at the bottom-center of a cell.
/// </summary>
public class LevelBuilder
{
    public const string SceneDir = "Assets/_Project/Scenes";
    public const string TemplateScenePath = SceneDir + "/Ruins_L01.unity";
    public const string SpriteDir = "Assets/_Project/Art/Sprites";
    public const string ItemDir = "Assets/_Project/Data/Items";
    public const string EnemyDir = "Assets/_Project/Data/Enemies";
    public const string DialogueDir = "Assets/_Project/Data/Dialogue";

    private const string RuleTileDir = "Assets/_Project/Art/Tilesets/Ruins/RuleTiles";
    private const string PuzzleDir = "Assets/_Project/Prefabs/Puzzle";
    private const string EnvironmentDir = "Assets/_Project/Prefabs/Environment";

    // Flat things on the floor draw above the floor tilemaps (Ground 0 / 1) and below the player.
    public const int FloorObjectOrder = 5;

    private readonly string sceneName;
    private readonly HashSet<Vector3Int> floorCells = new HashSet<Vector3Int>();
    private Tilemap floor, detail, walls, collision;
    private TileBase floorTile, pathTile, wallTile, wallDarkTile, flowerTile, leavesTile, collisionTile;

    public Scene Scene { get; private set; }

    /// <summary>Parent of every gameplay object of the level.</summary>
    public GameObject Root { get; private set; }

    private LevelBuilder(string sceneName) => this.sceneName = sceneName;

    /// <summary>Opens <paramref name="sceneName"/> emptied of its old level content, or null if something is missing.</summary>
    public static LevelBuilder Begin(string sceneName)
    {
        var builder = new LevelBuilder(sceneName);
        return builder.Open() ? builder : null;
    }

    private bool Open()
    {
        floorTile = Load<TileBase>($"{RuleTileDir}/RT_Ruins_Floor.asset");
        pathTile = Load<TileBase>($"{RuleTileDir}/RT_Ruins_Path.asset");
        wallTile = Load<TileBase>($"{RuleTileDir}/RT_Ruins_Wall.asset");
        wallDarkTile = Load<TileBase>($"{RuleTileDir}/RT_Ruins_WallDark.asset");
        flowerTile = Load<TileBase>($"{RuleTileDir}/RT_Ruins_Flowers.asset");
        leavesTile = Load<TileBase>($"{RuleTileDir}/RT_Ruins_Leaves.asset");
        collisionTile = Load<TileBase>("Assets/_Project/Art/Tilesets/Ruins/Tiles/T_Collision.asset");
        var gridPrefab = Load<GameObject>(RuinsRuleTileBuilder.RoomGridPrefabPath);
        if (floorTile == null || pathTile == null || wallTile == null || wallDarkTile == null || collisionTile == null
            || gridPrefab == null)
        {
            Fail("Thiếu Rule Tile / RoomGrid. Chạy menu 1 → 3 trước.");
            return false;
        }
        if (Load<GameObject>($"{PuzzleDir}/StoneDoor.prefab") == null)
        {
            Fail("Thiếu prefab giải đố. Chạy menu 13 trước.");
            return false;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;

        string path = $"{SceneDir}/{sceneName}.unity";
        if (Load<SceneAsset>(path) == null && !AssetDatabase.CopyAsset(TemplateScenePath, path))
        {
            Fail($"Không copy được scene mẫu {TemplateScenePath}.");
            return false;
        }

        Scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        foreach (var go in Scene.GetRootGameObjects())
        {
            if (go.name.StartsWith("RoomGrid") || go.name == "Gameplay") Object.DestroyImmediate(go);
        }

        var grid = (GameObject)PrefabUtility.InstantiatePrefab(gridPrefab, Scene);
        grid.name = $"RoomGrid_{sceneName}";
        floor = grid.transform.Find("TM_Floor").GetComponent<Tilemap>();
        detail = grid.transform.Find("TM_FloorDetail").GetComponent<Tilemap>();
        walls = grid.transform.Find("TM_Walls").GetComponent<Tilemap>();
        collision = grid.transform.Find("TM_Collision").GetComponent<Tilemap>();
        Root = new GameObject("Gameplay");
        return true;
    }

    /// <summary>Collision around the playable area, collider geometry, Build Settings, save.</summary>
    public void Finish(Vector2 playerStart)
    {
        foreach (var c in floorCells)
        {
            for (int dx = -1; dx <= 1; dx++)
            for (int dy = -1; dy <= 1; dy++)
            {
                var n = new Vector3Int(c.x + dx, c.y + dy, 0);
                if (!floorCells.Contains(n)) collision.SetTile(n, collisionTile);
            }
        }
        // The tilemap collider only picks up tile changes on the next editor tick, but the scene is
        // saved right away: build the collider + composite now or the saved walls have holes.
        collision.GetComponent<TilemapCollider2D>().ProcessTilemapChanges();
        collision.GetComponent<CompositeCollider2D>().GenerateGeometry();

        var player = Object.FindFirstObjectByType<PlayerController>();
        if (player != null) player.transform.position = playerStart;
        var cam = Camera.main;
        if (cam != null) cam.transform.position = new Vector3(playerStart.x, playerStart.y, cam.transform.position.z);

        AddToBuildSettings(Scene.path);
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(Scene);
        EditorSceneManager.SaveScene(Scene);
        Debug.Log($"[LevelBuilder] Đã dựng {sceneName}.");
    }

    public static void AddToBuildSettings(string scenePath)
    {
        var buildScenes = EditorBuildSettings.scenes.ToList();
        if (buildScenes.Any(s => s.path == scenePath)) return;
        buildScenes.Add(new EditorBuildSettingsScene(scenePath, true));
        EditorBuildSettings.scenes = buildScenes.ToArray();
    }

    // ================================================================== Tiles

    /// <summary>Walkable floor (inclusive cell rectangle).</summary>
    public void Floor(int x0, int y0, int x1, int y1) => Fill(floor, floorTile, x0, y0, x1, y1, true);

    /// <summary>Walkable path, blended with the floor. Paint it after the walls; keep it ≥ 2 tiles wide.</summary>
    public void Path(int x0, int y0, int x1, int y1) => Fill(floor, pathTile, x0, y0, x1, y1, true);

    /// <summary>Wall (not walkable, floor painted underneath so floor corners only chamfer at the void).</summary>
    public void Wall(int x0, int y0, int x1, int y1, bool dark = false)
    {
        Fill(walls, dark ? wallDarkTile : wallTile, x0, y0, x1, y1, false);
        Fill(floor, floorTile, x0, y0, x1, y1, false);
    }

    public void Flowers(int x0, int y0, int x1, int y1) => Fill(detail, flowerTile, x0, y0, x1, y1, false);

    public void Leaves(int x0, int y0, int x1, int y1) => Fill(detail, leavesTile, x0, y0, x1, y1, false);

    /// <summary>Underground lake: drawn on the floor tilemap but not walkable (collision goes around it).</summary>
    public void Water(int x0, int y0, int x1, int y1) => Fill(floor, WaterTile(), x0, y0, x1, y1, false);

    private static TileBase WaterTile()
    {
        const string path = "Assets/_Project/Art/Tilesets/Ruins/Tiles/T_Water.asset";
        var tile = Load<Tile>(path);
        if (tile == null)
        {
            tile = ScriptableObject.CreateInstance<Tile>();
            AssetDatabase.CreateAsset(tile, path);
        }
        var deep = new Color32(28, 52, 92, 255);
        var light = new Color32(60, 100, 150, 255);
        tile.sprite = PlaceholderSprites.LoadOrCreate($"{SpriteDir}/Placeholder_Water.png", 20, 20, (x, y) =>
            (y == 5 && x >= 3 && x <= 8) || (y == 13 && x >= 11 && x <= 17) ? light : deep);
        // Placeholder sprites pivot at the bottom-center; tiles are anchored at the cell center.
        tile.transform = Matrix4x4.Translate(new Vector3(0f, -0.5f, 0f));
        tile.flags = TileFlags.LockTransform;
        tile.colliderType = Tile.ColliderType.None;
        EditorUtility.SetDirty(tile);
        return tile;
    }

    private void Fill(Tilemap map, TileBase tile, int x0, int y0, int x1, int y1, bool walkable)
    {
        if (tile == null) return;
        for (int x = x0; x <= x1; x++)
        for (int y = y0; y <= y1; y++)
        {
            var cell = new Vector3Int(x, y, 0);
            map.SetTile(cell, tile);
            if (walkable) floorCells.Add(cell);
        }
    }

    // ================================================================== Objects

    public GameObject Obj(string name, Vector2 position)
    {
        var go = new GameObject(name);
        go.transform.SetParent(Root.transform, false);
        go.transform.position = position;
        return go;
    }

    /// <summary>Instance of a Prefabs/Puzzle prefab (StoneDoor, SpikeGate, FloorSwitch, PushBlock...).</summary>
    public GameObject Puzzle(string prefabName, string name, Vector2 position) =>
        Instance($"{PuzzleDir}/{prefabName}.prefab", name, position);

    /// <summary>Instance of a Prefabs/Environment prop (Pillar, Sign, Rock, FloorButton...).</summary>
    public GameObject Prop(string prefabName, Vector2 position, string name = null) =>
        Instance($"{EnvironmentDir}/{prefabName}.prefab", name ?? prefabName, position);

    private GameObject Instance(string path, string name, Vector2 position)
    {
        var prefab = Load<GameObject>(path);
        if (prefab == null)
        {
            Debug.LogError($"[LevelBuilder] Không có prefab {path}.");
            return Obj(name, position);
        }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, Root.transform);
        go.name = name;
        go.transform.position = position;
        return go;
    }

    public void Spawn(string id, Vector2 position, Vector2Int facing)
    {
        var go = Obj($"Spawn_{id}", position);
        Set(go.AddComponent<SpawnPoint>(), so =>
        {
            so.FindProperty("id").stringValue = id;
            so.FindProperty("facing").vector2IntValue = facing;
        });
    }

    /// <summary>Camera clamp area; draw it over everything the camera may show, walls included.</summary>
    public void Room(string name, Vector2 center, Vector2 size)
    {
        var go = Obj($"Room_{name}", Vector2.zero);
        go.AddComponent<RoomBounds>();
        var box = go.GetComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.offset = center;
        box.size = size;
    }

    /// <summary>Dark room area (see <see cref="global::DarkZone"/>): only the torch and lit lamps light it.</summary>
    public GameObject DarkZone(Vector2 center, Vector2 size)
    {
        var go = Obj("DarkZone", center);
        go.AddComponent<global::DarkZone>();
        go.GetComponent<BoxCollider2D>().size = size;
        return go;
    }

    /// <summary>Walk-in exit to another scene (or to a spawn of this one when <paramref name="scene"/> is null).</summary>
    public void Exit(string name, Vector2 center, Vector2 size, string scene, string spawnId)
    {
        var go = Obj($"Exit_{name}", center);
        var transition = go.AddComponent<RoomTransition>();
        go.GetComponent<BoxCollider2D>().size = size;
        Set(transition, so =>
        {
            so.FindProperty("targetScene").stringValue = scene ?? "";
            so.FindProperty("targetSpawnId").stringValue = spawnId;
        });
    }

    /// <summary>Creates or overwrites Data/Dialogue/&lt;assetName&gt; with these pages.</summary>
    public static DialogueData Dialogue(string assetName, params string[] pages)
    {
        EnsureFolder(DialogueDir);
        string path = $"{DialogueDir}/{assetName}.asset";
        var data = Load<DialogueData>(path);
        if (data == null)
        {
            data = ScriptableObject.CreateInstance<DialogueData>();
            AssetDatabase.CreateAsset(data, path);
        }
        data.lines = pages.Select(p => new DialogueData.Line { text = p }).ToList();
        EditorUtility.SetDirty(data);
        return data;
    }

    public GameObject Sign(string name, Vector2 position, string dialogueAsset, params string[] pages)
    {
        var go = Prop("Sign", position, name);
        Set(go.AddComponent<DialogueInteractable>(), so =>
            so.FindProperty("dialogue").objectReferenceValue = Dialogue(dialogueAsset, pages));
        return go;
    }

    /// <summary>Talking NPC / readable object with a custom sprite (solid at its base).</summary>
    public GameObject Npc(string name, Vector2 position, Sprite sprite, Vector2 colliderSize, string dialogueAsset, params string[] pages)
    {
        var go = Obj(name, position);
        Renderer(go, sprite, false);
        Box(go, colliderSize, false);
        Set(go.AddComponent<DialogueInteractable>(), so =>
            so.FindProperty("dialogue").objectReferenceValue = Dialogue(dialogueAsset, pages));
        return go;
    }

    /// <summary>Plays once when the level is first entered.</summary>
    public void Intro(string flagId, string dialogueAsset, params string[] pages)
    {
        var go = Obj("IntroDialogue", Vector2.zero);
        Set(go.AddComponent<SceneIntroDialogue>(), so =>
        {
            so.FindProperty("flagId").stringValue = flagId;
            so.FindProperty("dialogue").objectReferenceValue = Dialogue(dialogueAsset, pages);
        });
    }

    /// <summary>Save Point; the player continues from <paramref name="spawnPosition"/> (spawn "campfire").</summary>
    public GameObject Campfire(Vector2 position, string locationName, Vector2 spawnPosition, params string[] restLines)
    {
        var go = Obj("SavePoint_Campfire", position);
        Renderer(go, SpriteAt("Placeholder_Campfire.png"), false);
        Box(go, new Vector2(0.8f, 0.4f), false);
        Set(go.AddComponent<SavePoint>(), so =>
        {
            so.FindProperty("locationName").stringValue = locationName;
            so.FindProperty("spawnId").stringValue = "campfire";
            if (restLines.Length > 0) SetStrings(so.FindProperty("lines"), restLines);
        });
        Spawn("campfire", spawnPosition, Vector2Int.up);
        return go;
    }

    public GameObject Chest(string name, Vector2 position, string flagId, int gold, params string[] itemAssets)
    {
        var go = Obj(name, position);
        Renderer(go, SpriteAt("Placeholder_Chest.png"), false);
        Box(go, new Vector2(0.9f, 0.5f), false);
        Set(go.AddComponent<ItemPickup>(), so =>
        {
            so.FindProperty("flagId").stringValue = flagId;
            so.FindProperty("gold").intValue = gold;
            so.FindProperty("openedSprite").objectReferenceValue = SpriteAt("Placeholder_ChestOpen.png");
            SetList(so.FindProperty("items"), itemAssets.Select(a => (Object)Item(a)).ToList());
        });
        return go;
    }

    /// <summary>Item lying on the floor (disappears once taken).</summary>
    public GameObject FloorItem(string name, Vector2 position, Sprite sprite, string flagId, params string[] itemAssets)
    {
        var go = Obj(name, position);
        Renderer(go, sprite, true);
        Box(go, new Vector2(0.8f, 0.8f), true);
        Set(go.AddComponent<ItemPickup>(), so =>
        {
            so.FindProperty("flagId").stringValue = flagId;
            so.FindProperty("hideWhenTaken").boolValue = true;
            SetList(so.FindProperty("items"), itemAssets.Select(a => (Object)Item(a)).ToList());
        });
        return go;
    }

    /// <summary>
    /// Enemy standing in the overworld (Z to fight). It hides once killed or spared.
    /// Enemies are given by asset name and loaded here: an asset loaded before <see cref="Begin"/>
    /// is unloaded by OpenScene and would be saved as a missing reference.
    /// </summary>
    public GameObject Encounter(string name, Vector2 position, Sprite sprite, Vector2 colliderSize,
        string encounterId, bool tutorial, DialogueData preBattle, params string[] enemyAssets)
    {
        var enemies = enemyAssets.Select(Enemy).Where(e => e != null).ToList();
        var go = Obj(name, position);
        Renderer(go, sprite, false);
        Box(go, colliderSize, false);
        Set(go.AddComponent<EncounterTrigger>(), so =>
        {
            var e = so.FindProperty("encounter");
            e.FindPropertyRelative("id").stringValue = encounterId;
            e.FindPropertyRelative("tutorial").boolValue = tutorial;
            e.FindPropertyRelative("countsTowardMemory").boolValue = false; // never in the Ruins (GDD)
            SetList(e.FindPropertyRelative("enemies"), enemies.Cast<Object>().ToList());
            so.FindProperty("preBattleDialogue").objectReferenceValue = preBattle;
        });
        return go;
    }

    /// <summary>Weak floor tile on cell (x, y): 1st step cracks it, 2nd drops the player to <paramref name="fallSpawnId"/> in this scene.</summary>
    public GameObject Cracked(int x, int y, string fallSpawnId)
    {
        var go = Puzzle("CrackedFloor", $"Crack_{x}_{y}", new Vector2(x + 0.5f, y));
        Set(go.GetComponent<CrackedFloor>(), so => so.FindProperty("fallSpawnId").stringValue = fallSpawnId);
        return go;
    }

    /// <summary>
    /// Lines + items once the encounter is over (see <see cref="EncounterAftermath"/>);
    /// <paramref name="activateWhenResolved"/> objects are only on after it.
    /// </summary>
    public EncounterAftermath Aftermath(string encounterId, string[] sparedLines, string[] sparedItems,
        string[] killedLines, params GameObject[] activateWhenResolved)
    {
        var go = Obj($"Aftermath_{encounterId}", Vector2.zero);
        var aftermath = go.AddComponent<EncounterAftermath>();
        Set(aftermath, so =>
        {
            so.FindProperty("encounterId").stringValue = encounterId;
            SetStrings(so.FindProperty("sparedLines"), sparedLines);
            SetStrings(so.FindProperty("killedLines"), killedLines);
            SetList(so.FindProperty("sparedItems"), sparedItems.Select(a => (Object)Item(a)).ToList());
            SetList(so.FindProperty("activateWhenResolved"), activateWhenResolved.Cast<Object>().ToList());
        });
        return aftermath;
    }

    /// <summary>Gate out of the Ruins: switches ActionMemory on, saves at <paramref name="spawnId"/>, shows Demo_End.</summary>
    public GameObject EndGate(Vector2 center, Vector2 size, string spawnId)
    {
        var go = Obj("EndOfDemoGate", center);
        go.AddComponent<EndOfDemoGate>();
        go.GetComponent<BoxCollider2D>().size = size;
        Set(go.GetComponent<EndOfDemoGate>(), so => so.FindProperty("spawnId").stringValue = spawnId);
        return go;
    }

    /// <summary>Flat decoration on the floor (glowing glyphs, map drawings...).</summary>
    public GameObject Decal(string name, Vector2 position, Sprite sprite, int order = FloorObjectOrder - 1)
    {
        var go = Obj(name, position);
        Renderer(go, sprite, true).sortingOrder = order;
        return go;
    }

    /// <summary>Soft point light (only visible where the scene light is not already full, e.g. a highlight).</summary>
    public static Light2D Glow(GameObject parent, Vector2 offset, Color color, float radius, float intensity)
    {
        var go = new GameObject("Glow");
        go.transform.SetParent(parent.transform, false);
        go.transform.localPosition = offset;
        var light = go.AddComponent<Light2D>();
        light.lightType = Light2D.LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.pointLightInnerRadius = 0f;
        light.pointLightOuterRadius = radius;
        light.falloffIntensity = 0.7f;
        return light;
    }

    // ================================================================== Component helpers

    /// <summary>Floor objects sit under the player on "Ground"; the rest Y-sort by pivot on "Objects".</summary>
    public static SpriteRenderer Renderer(GameObject go, Sprite sprite, bool floorObject)
    {
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingLayerName = floorObject ? "Ground" : "Objects";
        sr.sortingOrder = floorObject ? FloorObjectOrder : 0;
        sr.spriteSortPoint = SpriteSortPoint.Pivot;
        return sr;
    }

    /// <summary>Box sitting on the cell (pivot = bottom-center).</summary>
    public static BoxCollider2D Box(GameObject go, Vector2 size, bool trigger)
    {
        var box = go.AddComponent<BoxCollider2D>();
        box.isTrigger = trigger;
        box.size = size;
        box.offset = new Vector2(0f, Mathf.Min(size.y, 1f) * 0.5f);
        return box;
    }

    public static void Set(Object target, Action<SerializedObject> edit)
    {
        var so = new SerializedObject(target);
        edit(so);
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    public static void SetList(SerializedProperty prop, IList<Object> values)
    {
        prop.arraySize = values.Count;
        for (int i = 0; i < values.Count; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
    }

    public static void SetStrings(SerializedProperty prop, IList<string> values)
    {
        prop.arraySize = values.Count;
        for (int i = 0; i < values.Count; i++) prop.GetArrayElementAtIndex(i).stringValue = values[i];
    }

    // ================================================================== Assets

    public static T Load<T>(string path) where T : Object => AssetDatabase.LoadAssetAtPath<T>(path);

    public static Sprite SpriteAt(string fileName) => Load<Sprite>($"{SpriteDir}/{fileName}");

    public static ItemData Item(string assetName)
    {
        var item = Load<ItemData>($"{ItemDir}/{assetName}.asset");
        if (item == null) Debug.LogError($"[LevelBuilder] Không có item {assetName} (chạy menu 11 / 13).");
        return item;
    }

    public static EnemyData Enemy(string assetName)
    {
        var enemy = Load<EnemyData>($"{EnemyDir}/{assetName}.asset");
        if (enemy == null) Debug.LogError($"[LevelBuilder] Không có kẻ địch {assetName} (chạy menu 8).");
        return enemy;
    }

    /// <summary>Sprite cut from the Ruins tileset (obj_button_up, obj_hole...).</summary>
    public static Sprite TileSprite(string spriteName) =>
        AssetDatabase.LoadAllAssetsAtPath(TilesetSlicer.TilesetPath).OfType<Sprite>().FirstOrDefault(s => s.name == spriteName);

    public static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
    }

    private void Fail(string message) => EditorUtility.DisplayDialog(sceneName, message, "OK");
}
