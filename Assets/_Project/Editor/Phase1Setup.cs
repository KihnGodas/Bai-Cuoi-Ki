using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Phase 1 (Overworld core) setup, run in order after menus 1 → 4:
///   5. Slice the player sprite sheet (Art/Sprites/Player.png, background already keyed out).
///   6. Build Prefabs/Player.prefab.
///   7. Wire Ruins_L01: spawn points, player, room bounds, camera follow, sign dialogue, door exit.
/// All menus are safe to re-run. Menu 4 (Paint layout) recreates RoomGrid_L01, so run 7 again after it.
///
/// Player.png layout (image coordinates, origin top-left): cell (row, col) at
/// x = 3 + 23·col, y = 3 + 33·row, size 20×30.
///   row 0 col 0..3: walk down   row 1 col 0..1: walk left   row 1 col 2..3: walk right
///   row 2 col 0..3: walk up     (frame 0 = idle pose)
/// </summary>
public static class Phase1Setup
{
    private const string PlayerSheetPath = "Assets/_Project/Art/Sprites/Player.png";
    private const string PlayerPrefabPath = "Assets/_Project/Prefabs/Player.prefab";
    private const string DialogueDir = "Assets/_Project/Data/Dialogue";
    private const string SignDialoguePath = DialogueDir + "/DLG_L01_Sign.asset";

    private const int CellW = 20, CellH = 30, StrideX = 23, StrideY = 33, Origin = 3;

    // sprite name, row, col
    private static readonly (string name, int row, int col)[] PlayerFrames =
    {
        ("player_down_0", 0, 0), ("player_down_1", 0, 1), ("player_down_2", 0, 2), ("player_down_3", 0, 3),
        ("player_left_0", 1, 0), ("player_left_1", 1, 1),
        ("player_right_0", 1, 2), ("player_right_1", 1, 3),
        ("player_up_0", 2, 0), ("player_up_1", 2, 1), ("player_up_2", 2, 2), ("player_up_3", 2, 3),
    };

    // ---------------------------------------------------------------- 5. Slice

    [MenuItem("Tools/Final Gem/5. Slice Player Sprite", false, 5)]
    public static void SlicePlayer()
    {
        var importer = AssetImporter.GetAtPath(PlayerSheetPath) as TextureImporter;
        if (importer == null)
        {
            Debug.LogError($"[Phase1Setup] Không tìm thấy {PlayerSheetPath}");
            return;
        }

        TilesetSlicer.ApplyPixelArtSettings(importer, SpriteImportMode.Multiple);
        importer.SaveAndReimport();

        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(PlayerSheetPath);
        int height = texture.height;

        var factory = new SpriteDataProviderFactories();
        factory.Init();
        var provider = factory.GetSpriteEditorDataProviderFromObject(importer);
        provider.InitSpriteEditorDataProvider();

        var existingIds = provider.GetSpriteRects().ToDictionary(r => r.name, r => r.spriteID);
        var rects = new List<SpriteRect>();
        foreach (var f in PlayerFrames)
        {
            int x = Origin + StrideX * f.col;
            int yTop = Origin + StrideY * f.row;
            rects.Add(new SpriteRect
            {
                name = f.name,
                rect = new Rect(x, height - yTop - CellH, CellW, CellH),
                alignment = SpriteAlignment.BottomCenter,
                pivot = new Vector2(0.5f, 0f),
                spriteID = existingIds.TryGetValue(f.name, out var id) ? id : GUID.Generate(),
            });
        }
        provider.SetSpriteRects(rects.ToArray());

        var nameProvider = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
        nameProvider?.SetNameFileIdPairs(rects.Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)));

        provider.Apply();
        importer.SaveAndReimport();
        Debug.Log($"[Phase1Setup] Đã cắt {rects.Count} sprite Player.");
    }

    // ---------------------------------------------------------------- 6. Player prefab

    [MenuItem("Tools/Final Gem/6. Build Player Prefab", false, 6)]
    public static void BuildPlayerPrefab()
    {
        var sprites = AssetDatabase.LoadAllAssetsAtPath(PlayerSheetPath).OfType<Sprite>()
            .ToDictionary(s => s.name);
        if (!sprites.ContainsKey("player_down_0"))
        {
            Debug.LogError("[Phase1Setup] Chưa có sprite Player. Chạy 'Tools/Final Gem/5. Slice Player Sprite' trước.");
            return;
        }
        Sprite[] Frames(string dir) => sprites.Values.Where(s => s.name.StartsWith($"player_{dir}_"))
            .OrderBy(s => s.name).ToArray();

        var go = new GameObject("Player") { tag = "Player" };
        try
        {
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprites["player_down_0"];
            // Same layer as props so the Y sort (feet pivot) decides who is in front of a pillar.
            sr.sortingLayerName = "Objects";
            sr.spriteSortPoint = SpriteSortPoint.Pivot;

            var rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            // Feet only, so the player can overlap the base of walls / props visually.
            var box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(0.7f, 0.4f);
            box.offset = new Vector2(0f, 0.2f);

            go.AddComponent<PlayerController>();
            go.AddComponent<PlayerInteractor>();
            var animator = go.AddComponent<PlayerSpriteAnimator>();

            var so = new SerializedObject(animator);
            so.FindProperty("spriteRenderer").objectReferenceValue = sr;
            SetArray(so.FindProperty("down"), Frames("down"));
            SetArray(so.FindProperty("up"), Frames("up"));
            SetArray(so.FindProperty("left"), Frames("left"));
            SetArray(so.FindProperty("right"), Frames("right"));
            so.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(go, PlayerPrefabPath);
        }
        finally
        {
            Object.DestroyImmediate(go);
        }
        Debug.Log($"[Phase1Setup] Đã tạo {PlayerPrefabPath}");
    }

    // ---------------------------------------------------------------- 7. Ruins_L01 wiring

    [MenuItem("Tools/Final Gem/7. Setup Ruins_L01 Gameplay", false, 7)]
    public static void SetupRuinsL01()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.name != "Ruins_L01")
        {
            EditorUtility.DisplayDialog("Setup Ruins_L01", "Hãy mở scene Ruins_L01 trước.", "OK");
            return;
        }
        var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
        if (playerPrefab == null)
        {
            EditorUtility.DisplayDialog("Setup Ruins_L01", "Chưa có Player prefab. Chạy menu 5 → 6 trước.", "OK");
            return;
        }

        // Gameplay objects live outside RoomGrid_L01 so repainting the layout does not delete them.
        var root = GameObject.Find("Gameplay");
        if (root == null) root = CreateUndoable("Gameplay", null);

        // Coordinates match RuinsL01LayoutPainter: Room 1 cells x 0..13 y 0..11,
        // corridor x 14..19 y 3..9, Room 2 x 20..29 y 0..13 (door on its North wall at x 24..25).
        Spawn(root, "start", new Vector3(3.5f, 4f), Vector2Int.down);
        Spawn(root, "door", new Vector3(25f, 9f), Vector2Int.down);

        var rooms = Child(root, "Rooms");
        Room(rooms, "Room1", new Vector2(7f, 6f), new Vector2(14f, 12f));
        Room(rooms, "Corridor", new Vector2(17f, 6.5f), new Vector2(6f, 7f));
        Room(rooms, "Room2", new Vector2(25f, 7f), new Vector2(10f, 14f));

        // Temporary: the door reloads this level at "door" to exercise scene loading.
        // Phase 4/5 will gate it behind the floor switch and point it to Ruins_L02.
        Transition(root, "Exit_NorthDoor", new Vector2(25f, 10.75f), new Vector2(1.6f, 0.5f), "Ruins_L01", "door");

        var player = Object.FindFirstObjectByType<PlayerController>();
        if (player == null)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab, scene);
            go.transform.position = new Vector3(3.5f, 4f);
            Undo.RegisterCreatedObjectUndo(go, "Setup Ruins_L01");
        }

        var cam = Camera.main;
        if (cam != null) GetOrAdd<CameraFollow>(cam.gameObject);

        SetupSign();

        // The Phase 0 placeholder spawn is replaced by SpawnPoint "start".
        var oldSpawn = GameObject.Find("RoomGrid_L01/PlayerSpawn");
        if (oldSpawn != null) Undo.DestroyObjectImmediate(oldSpawn);

        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("[Phase1Setup] Đã thiết lập gameplay cho Ruins_L01. Nhớ Save scene (Ctrl+S).");
    }

    private static void SetupSign()
    {
        var grid = GameObject.Find("RoomGrid_L01");
        var sign = grid != null
            ? grid.GetComponentsInChildren<Transform>().FirstOrDefault(t => t.name.StartsWith("Sign"))
            : null;
        if (sign == null)
        {
            Debug.LogWarning("[Phase1Setup] Không tìm thấy Sign trong RoomGrid_L01 (chạy menu 4 trước).");
            return;
        }

        var interactable = GetOrAdd<DialogueInteractable>(sign.gameObject);
        var so = new SerializedObject(interactable);
        so.FindProperty("dialogue").objectReferenceValue = LoadOrCreateSignDialogue();
        so.ApplyModifiedProperties();
    }

    private static DialogueData LoadOrCreateSignDialogue()
    {
        var data = AssetDatabase.LoadAssetAtPath<DialogueData>(SignDialoguePath);
        if (data != null) return data;

        EnsureFolder(DialogueDir);
        data = ScriptableObject.CreateInstance<DialogueData>();
        data.lines = new List<DialogueData.Line>
        {
            new DialogueData.Line { text = "* (Những ký hiệu cổ khắc trên tấm bảng đá khẽ phát sáng...)" },
            new DialogueData.Line { text = "* Dùng <color=yellow>MŨI TÊN</color> hoặc <color=yellow>WASD</color> để di chuyển." },
            new DialogueData.Line { text = "* Nhấn <color=yellow>Z</color> để tương tác, <color=yellow>X</color> để huỷ, <color=yellow>C</color> để mở menu." },
        };
        AssetDatabase.CreateAsset(data, SignDialoguePath);
        AssetDatabase.SaveAssets();
        return data;
    }

    // ---------------------------------------------------------------- Helpers

    private static void Spawn(GameObject root, string id, Vector3 position, Vector2Int facing)
    {
        var go = Child(root, $"Spawn_{id}");
        go.transform.position = position;
        var spawn = GetOrAdd<SpawnPoint>(go);
        var so = new SerializedObject(spawn);
        so.FindProperty("id").stringValue = id;
        so.FindProperty("facing").vector2IntValue = facing;
        so.ApplyModifiedProperties();
    }

    private static void Room(GameObject parent, string name, Vector2 center, Vector2 size)
    {
        var go = Child(parent, name);
        go.transform.position = Vector3.zero;
        GetOrAdd<RoomBounds>(go); // BoxCollider2D is added by RequireComponent
        var box = go.GetComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.offset = center;
        box.size = size;
    }

    private static void Transition(GameObject root, string name, Vector2 center, Vector2 size, string scene, string spawnId)
    {
        var go = Child(root, name);
        go.transform.position = center;
        var transition = GetOrAdd<RoomTransition>(go);
        var box = go.GetComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.offset = Vector2.zero;
        box.size = size;

        var so = new SerializedObject(transition);
        so.FindProperty("targetScene").stringValue = scene;
        so.FindProperty("targetSpawnId").stringValue = spawnId;
        so.ApplyModifiedProperties();
    }

    // Not "GetComponent() ?? Add()": in the Editor a missing component is a fake-null object.
    private static T GetOrAdd<T>(GameObject go) where T : Component
    {
        var c = go.GetComponent<T>();
        return c != null ? c : Undo.AddComponent<T>(go);
    }

    private static GameObject Child(GameObject parent, string name)
    {
        var t = parent.transform.Find(name);
        return t != null ? t.gameObject : CreateUndoable(name, parent.transform);
    }

    private static GameObject CreateUndoable(string name, Transform parent)
    {
        var go = new GameObject(name);
        if (parent != null) go.transform.SetParent(parent, false);
        Undo.RegisterCreatedObjectUndo(go, "Setup Ruins_L01");
        return go;
    }

    private static void SetArray(SerializedProperty prop, Sprite[] values)
    {
        prop.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
    }
}
