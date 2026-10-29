using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

/// <summary>
/// Phase 4 (puzzle mechanics) setup, run after menus 1 → 12:
///  13. Build the puzzle prefabs (Prefabs/Puzzle) and the 3 relic piece items (+ ItemDatabase).
///  14. Build Scenes/Puzzle_Test: a column of small rooms, each testing one or two mechanics.
///      Re-running rebuilds the scene from scratch (it is a test scene, do not hand-edit it).
///
/// Puzzle_Test layout (cells; rooms are 14×8 floor + 3 wall rows, linked by a gap at x 6..7):
///   R1 y 0..7    campfire (save + lights the torch), Chìa Khoá Cổ, 3 relic pieces, key door
///   R2 y 11..18  push block + hold switch → spike gate, reset button at the entrance
///   R3 y 22..29  dark room: 3 lamp pillars → sealed door (torch burns 20 s)
///   R4 y 33..40  relic pedestal + once switch → door, cracked floor patch (falls to "Below")
///   R5 y 44..51  chasm row: push a block in to bridge it, chest behind
///   Below x 20..33 y 0..7: the floor under R4, stairs (gap) back up to R4
/// </summary>
public static class Phase4Setup
{
    private const string PrefabDir = "Assets/_Project/Prefabs/Puzzle";
    private const string SpriteDir = "Assets/_Project/Art/Sprites";
    private const string ItemDir = "Assets/_Project/Data/Items";
    private const string DialogueDir = "Assets/_Project/Data/Dialogue";
    private const string ScenePath = "Assets/_Project/Scenes/Puzzle_Test.unity";
    private const string SourceScenePath = "Assets/_Project/Scenes/Ruins_L01.unity";
    private const string RuleTileDir = "Assets/_Project/Art/Tilesets/Ruins/RuleTiles";
    private const string GridName = "RoomGrid_PuzzleTest";

    // Every floor object (switches, spikes, cracks, holes, floor items) draws above the floor
    // tilemaps (Ground 0 / 1) and below the player.
    private const int FloorObjectOrder = 5;

    private static Dictionary<string, Sprite> tiles;

    // ================================================================== 13. Prefabs + items

    [MenuItem("Tools/Final Gem/13. Build Puzzle Prefabs + Relic Items", false, 13)]
    public static void BuildPrefabs()
    {
        if (!LoadTileSprites()) return;
        EnsureFolder(PrefabDir);
        EnsureFolder(ItemDir);

        Item("ITM_RelicSun", "relic_sun", "Mảnh Phù Điêu Mặt Trời",
            "* Mảnh phù điêu khắc hình mặt trời đang mọc.");
        Item("ITM_RelicMoon", "relic_moon", "Mảnh Phù Điêu Mặt Trăng",
            "* Mảnh phù điêu khắc hình vầng trăng khuyết.");
        Item("ITM_RelicStar", "relic_star", "Mảnh Phù Điêu Ngôi Sao",
            "* Mảnh phù điêu khắc hình một ngôi sao nhỏ.");
        Phase3Setup.BuildItemData(); // re-collects every ItemData into the database

        Prefab("FloorSwitch", go =>
        {
            Renderer(go, tiles["obj_button_up"], floor: true);
            Box(go, new Vector2(0.6f, 0.6f), trigger: true);
            var so = new SerializedObject(go.AddComponent<FloorSwitch>());
            so.FindProperty("upSprite").objectReferenceValue = tiles["obj_button_up"];
            so.FindProperty("downSprite").objectReferenceValue = tiles["obj_button_down"];
            so.ApplyModifiedPropertiesWithoutUndo();
        });

        Prefab("StoneDoor", go =>
        {
            Renderer(go, tiles["obj_door"], floor: false);
            Box(go, new Vector2(2f, 1f), trigger: false); // blocks a 2-tile gap
            var so = new SerializedObject(go.AddComponent<Door>());
            so.FindProperty("closedSprite").objectReferenceValue = tiles["obj_door"];
            so.ApplyModifiedPropertiesWithoutUndo();
        });

        Prefab("SpikeGate", go =>
        {
            Renderer(go, tiles["obj_spikes_up"], floor: true);
            Box(go, Vector2.one, trigger: false);
            var so = new SerializedObject(go.AddComponent<Door>());
            so.FindProperty("closedSprite").objectReferenceValue = tiles["obj_spikes_up"];
            so.FindProperty("openSprite").objectReferenceValue = tiles["obj_spikes_down"];
            so.FindProperty("lockedText").stringValue = "* Hàng chông sắc nhọn chắn lối đi.";
            so.ApplyModifiedPropertiesWithoutUndo();
        });

        Prefab("PushBlock", go =>
        {
            Renderer(go, BlockSprite(), floor: false);
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            Box(go, new Vector2(0.9f, 0.9f), trigger: false);
            go.AddComponent<PushableBlock>();
        });

        Prefab("ResetButton", go =>
        {
            Renderer(go, tiles["obj_knob_red"], floor: true);
            Box(go, new Vector2(0.6f, 0.6f), trigger: true);
            go.AddComponent<ResetButton>();
        });

        Prefab("CrackedFloor", go =>
        {
            Box(go, new Vector2(0.8f, 0.8f), trigger: true);
            var visual = new GameObject("Visual");
            visual.transform.SetParent(go.transform, false);
            var sr = Renderer(visual, null, floor: true);
            var so = new SerializedObject(go.AddComponent<CrackedFloor>());
            so.FindProperty("crackedSprite").objectReferenceValue = tiles[TilesetSlicer.TileSpriteName(5, 9)];
            so.FindProperty("holeSprite").objectReferenceValue = tiles["obj_hole"];
            so.FindProperty("visual").objectReferenceValue = sr;
            so.ApplyModifiedPropertiesWithoutUndo();
        });

        Prefab("Pit", go =>
        {
            Renderer(go, tiles["obj_hole"], floor: true);
            Box(go, Vector2.one, trigger: false);
            var so = new SerializedObject(go.AddComponent<Pit>());
            so.FindProperty("filledSprite").objectReferenceValue = PitFilledSprite();
            so.ApplyModifiedPropertiesWithoutUndo();
        });

        Prefab("LampPillar", go =>
        {
            Group(go);
            Renderer(go, tiles["obj_pillar"], floor: false);
            Box(go, new Vector2(1.4f, 0.6f), trigger: false);
            var flame = new GameObject("Flame");
            flame.transform.SetParent(go.transform, false);
            flame.transform.localPosition = new Vector3(0f, 2.75f, 0f);
            Renderer(flame, FlameSprite(), floor: false).sortingOrder = 1;
            flame.SetActive(false);
            var so = new SerializedObject(go.AddComponent<LampPillar>());
            so.FindProperty("flame").objectReferenceValue = flame;
            so.FindProperty("lightOffset").vector2Value = new Vector2(0f, 3.1f);
            so.ApplyModifiedPropertiesWithoutUndo();
        });

        Prefab("RelicPedestal", go =>
        {
            Group(go);
            Renderer(go, PedestalSprite(), floor: false);
            Box(go, new Vector2(3f, 0.6f), trigger: false);
            for (int i = 0; i < 3; i++)
            {
                var slot = new GameObject($"Slot{i}");
                slot.transform.SetParent(go.transform, false);
                slot.transform.localPosition = new Vector3(i - 1f, 0.35f, 0f);
                var sr = Renderer(slot, null, floor: false);
                sr.sortingOrder = 1;
                sr.enabled = false;
                var box = slot.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = new Vector2(0.8f, 0.6f);
                slot.AddComponent<RelicSlot>();
            }
            var so = new SerializedObject(go.AddComponent<RelicPedestal>());
            SetList(so.FindProperty("pieces"), RelicItems().Cast<Object>().ToList());
            SetList(so.FindProperty("pieceSprites"), RelicSprites().Cast<Object>().ToList());
            so.ApplyModifiedPropertiesWithoutUndo();
        });

        AssetDatabase.SaveAssets();
        Debug.Log($"[Phase4Setup] Đã tạo prefab giải đố trong {PrefabDir} + 3 mảnh phù điêu.");
    }

    // ================================================================== 14. Test scene

    [MenuItem("Tools/Final Gem/14. Build Puzzle Test Scene", false, 14)]
    public static void BuildTestScene()
    {
        if (!LoadTileSprites()) return;
        if (AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabDir}/PushBlock.prefab") == null
            || AssetDatabase.LoadAssetAtPath<ItemData>($"{ItemDir}/ITM_RelicSun.asset") == null)
        {
            EditorUtility.DisplayDialog("Puzzle Test", "Chạy menu 13 (Puzzle Prefabs) trước.", "OK");
            return;
        }
        var floorTile = Load<TileBase>($"{RuleTileDir}/RT_Ruins_Floor.asset");
        var pathTile = Load<TileBase>($"{RuleTileDir}/RT_Ruins_Path.asset");
        var wallTile = Load<TileBase>($"{RuleTileDir}/RT_Ruins_Wall.asset");
        var wallDarkTile = Load<TileBase>($"{RuleTileDir}/RT_Ruins_WallDark.asset");
        var collisionTile = Load<TileBase>("Assets/_Project/Art/Tilesets/Ruins/Tiles/T_Collision.asset");
        var gridPrefab = Load<GameObject>(RuinsRuleTileBuilder.RoomGridPrefabPath);
        var campfire = Load<Sprite>($"{SpriteDir}/Placeholder_Campfire.png");
        var chestClosed = Load<Sprite>($"{SpriteDir}/Placeholder_Chest.png");
        var chestOpen = Load<Sprite>($"{SpriteDir}/Placeholder_ChestOpen.png");
        if (floorTile == null || pathTile == null || wallTile == null || wallDarkTile == null || collisionTile == null
            || gridPrefab == null || campfire == null || chestClosed == null)
        {
            EditorUtility.DisplayDialog("Puzzle Test", "Thiếu tile / prefab / sprite. Chạy menu 1 → 3 và 12 trước.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        // Start from a copy of Ruins_L01 to inherit its camera (Pixel Perfect + CameraFollow),
        // Global Light 2D and player, then throw away its level content.
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null && !AssetDatabase.CopyAsset(SourceScenePath, ScenePath))
        {
            EditorUtility.DisplayDialog("Puzzle Test", $"Không copy được {SourceScenePath}.", "OK");
            return;
        }
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        foreach (var name in new[] { "RoomGrid_L01", GridName, "Gameplay" })
        {
            var old = GameObject.Find(name);
            if (old != null) Object.DestroyImmediate(old);
        }

        var grid = (GameObject)PrefabUtility.InstantiatePrefab(gridPrefab, scene);
        grid.name = GridName;
        var root = new GameObject("Gameplay");

        // ---------------------------------------------------------------- Tiles
        var floor = grid.transform.Find("TM_Floor").GetComponent<Tilemap>();
        var walls = grid.transform.Find("TM_Walls").GetComponent<Tilemap>();
        var collision = grid.transform.Find("TM_Collision").GetComponent<Tilemap>();
        var floorCells = new HashSet<Vector3Int>();

        void Floor(int x0, int y0, int x1, int y1, TileBase tile = null) =>
            Fill(floor, tile ?? floorTile, x0, y0, x1, y1, floorCells);
        void Wall(TileBase wall, int x0, int y0, int x1, int y1)
        {
            Fill(walls, wall, x0, y0, x1, y1);
            Fill(floor, floorTile, x0, y0, x1, y1); // floor under walls, so floor corners only chamfer at the void
        }

        int[] bases = { 0, 11, 22, 33, 44 };
        for (int r = 0; r < bases.Length; r++)
        {
            int b = bases[r];
            var wall = r == 2 ? wallDarkTile : wallTile;
            Floor(0, b, 13, b + 7);
            if (r < bases.Length - 1)
            {
                Wall(wall, 0, b + 8, 5, b + 10);
                Wall(wall, 8, b + 8, 13, b + 10);
                Floor(6, b + 8, 7, b + 10); // gap to the next room
            }
            else Wall(wall, 0, b + 8, 13, b + 10);
            Room(root, $"R{r + 1}", new Vector2(7f, b + 5.5f), new Vector2(16f, 11f));
        }
        Floor(6, 3, 7, 51, pathTile);

        // Below: the floor under R4, with stairs (a gap) back up.
        Floor(20, 0, 33, 7);
        Wall(wallDarkTile, 20, 8, 25, 10);
        Wall(wallDarkTile, 28, 8, 33, 10);
        Floor(26, 8, 27, 10);
        Floor(26, 4, 27, 10, pathTile);
        Room(root, "Below", new Vector2(27f, 5.5f), new Vector2(16f, 11f));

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

        // ---------------------------------------------------------------- R1: campfire, items, key door
        Spawn(root, "start", new Vector2(3.5f, 2f), Vector2Int.down);
        Spawn(root, "campfire", new Vector2(10.5f, 3.8f), Vector2Int.up);
        var fire = Obj(root, "SavePoint_Campfire", new Vector2(10.5f, 5f));
        Renderer(fire, campfire, floor: false);
        Box(fire, new Vector2(0.8f, 0.4f), trigger: false);
        var save = new SerializedObject(fire.AddComponent<SavePoint>());
        save.FindProperty("locationName").stringValue = "Phòng thử nghiệm";
        save.FindProperty("spawnId").stringValue = "campfire";
        save.ApplyModifiedPropertiesWithoutUndo();

        var relics = RelicItems();
        var relicSprites = RelicSprites();
        FloorItem(root, "Item_Key", new Vector2(1.5f, 6f), Load<ItemData>($"{ItemDir}/ITM_AncientKey.asset"), KeySprite(), "PT_Key");
        // Shuffled on purpose: the pedestal wants Sun, Moon, Star.
        FloorItem(root, "Item_RelicStar", new Vector2(3.5f, 6f), relics[2], relicSprites[2], "PT_RelicStar");
        FloorItem(root, "Item_RelicSun", new Vector2(4.5f, 6f), relics[0], relicSprites[0], "PT_RelicSun");
        FloorItem(root, "Item_RelicMoon", new Vector2(12.5f, 1f), relics[1], relicSprites[1], "PT_RelicMoon");

        var door1 = Place(root, "StoneDoor", "Door1_Key", new Vector2(7f, 8f));
        Set(door1.GetComponent<Door>(), so =>
        {
            so.FindProperty("flagId").stringValue = "PT_Door1";
            so.FindProperty("key").objectReferenceValue = Load<ItemData>($"{ItemDir}/ITM_AncientKey.asset");
            so.FindProperty("lockedText").stringValue = "* Cánh cửa đá bị khoá.\n* Có một ổ khoá cổ ở giữa.";
        });

        // ---------------------------------------------------------------- R2: block, hold switch, spikes, reset
        var block = Place(root, "PushBlock", "R2_Block", new Vector2(4.5f, 14f));
        var spikeL = Place(root, "SpikeGate", "R2_SpikeL", new Vector2(6.5f, 19f));
        var spikeR = Place(root, "SpikeGate", "R2_SpikeR", new Vector2(7.5f, 19f));
        var hold = Place(root, "FloorSwitch", "R2_HoldSwitch", new Vector2(10.5f, 16f));
        Set(hold.GetComponent<FloorSwitch>(), so => SetList(so.FindProperty("targets"), new Object[] { spikeL, spikeR }));
        var reset2 = Place(root, "ResetButton", "R2_Reset", new Vector2(1.5f, 11f));
        Set(reset2.GetComponent<ResetButton>(), so => SetList(so.FindProperty("blocks"), new Object[] { block.GetComponent<PushableBlock>() }));

        // ---------------------------------------------------------------- R3: dark room, lamps
        var dark = Obj(root, "R3_DarkZone", new Vector2(7f, 27.5f));
        dark.AddComponent<DarkZone>().GetComponent<BoxCollider2D>().size = new Vector2(16f, 11f);
        var door3 = Place(root, "StoneDoor", "Door3_Lamps", new Vector2(7f, 30f));
        Set(door3.GetComponent<Door>(), so =>
        {
            so.FindProperty("flagId").stringValue = "PT_Door3";
            so.FindProperty("lockedText").stringValue = "* Cánh cửa bị phong ấn.\n* Ba ngọn đèn quanh phòng đã tắt từ lâu.";
        });
        var lampPositions = new[] { new Vector2(2.5f, 26f), new Vector2(11.5f, 26f), new Vector2(3.5f, 23f) };
        for (int i = 0; i < lampPositions.Length; i++)
        {
            var lamp = Place(root, "LampPillar", $"R3_Lamp{i + 1}", lampPositions[i]);
            Set(lamp.GetComponent<LampPillar>(), so =>
            {
                so.FindProperty("flagId").stringValue = $"PT_Lamp{i + 1}";
                SetList(so.FindProperty("targets"), new Object[] { door3 });
            });
        }

        // ---------------------------------------------------------------- R4: pedestal, once switch, cracks
        Spawn(root, "r4_return", new Vector2(2.5f, 34f), Vector2Int.up);
        var door4 = Place(root, "StoneDoor", "Door4_Pedestal", new Vector2(7f, 41f));
        Set(door4.GetComponent<Door>(), so =>
        {
            so.FindProperty("flagId").stringValue = "PT_Door4";
            so.FindProperty("lockedText").stringValue = "* Cánh cửa không nhúc nhích.";
        });
        var pedestal = Place(root, "RelicPedestal", "R4_Pedestal", new Vector2(3.5f, 38f));
        Set(pedestal.GetComponent<RelicPedestal>(), so =>
        {
            so.FindProperty("flagId").stringValue = "PT_Pedestal";
            SetList(so.FindProperty("targets"), new Object[] { door4 });
        });
        var once = Place(root, "FloorSwitch", "R4_OnceSwitch", new Vector2(11.5f, 39f));
        Set(once.GetComponent<FloorSwitch>(), so =>
        {
            so.FindProperty("mode").enumValueIndex = (int)FloorSwitch.Mode.Once;
            so.FindProperty("flagId").stringValue = "PT_Switch4";
            SetList(so.FindProperty("targets"), new Object[] { door4 });
        });
        Sign(root, "R4_Sign", new Vector2(12.5f, 34f), "DLG_PuzzleTest_Relics", new[]
        {
            "* (Dòng chữ khắc trên bảng đá:)",
            "* \"Mặt Trời thức giấc trước tiên.\n* Khi nó ngủ, Mặt Trăng lên ngôi.\n* Và sau cùng, những Vì Sao canh giấc.\"",
        });
        for (int x = 9; x <= 11; x++)
        for (int y = 35; y <= 36; y++)
        {
            var crack = Place(root, "CrackedFloor", $"R4_Crack_{x}_{y}", new Vector2(x + 0.5f, y));
            Set(crack.GetComponent<CrackedFloor>(), so => so.FindProperty("fallSpawnId").stringValue = "below");
        }

        // ---------------------------------------------------------------- R5: chasm bridge
        var b1 = Place(root, "PushBlock", "R5_Block1", new Vector2(3.5f, 45f));
        var b2 = Place(root, "PushBlock", "R5_Block2", new Vector2(10.5f, 45f));
        Set(b1.GetComponent<PushableBlock>(), so => so.FindProperty("flagId").stringValue = "PT_Block1");
        Set(b2.GetComponent<PushableBlock>(), so => so.FindProperty("flagId").stringValue = "PT_Block2");
        for (int x = 0; x <= 13; x++)
        {
            var pit = Place(root, "Pit", $"R5_Pit_{x}", new Vector2(x + 0.5f, 47f));
            Set(pit.GetComponent<Pit>(), so => so.FindProperty("flagId").stringValue = $"PT_Pit{x}");
        }
        var reset5 = Place(root, "ResetButton", "R5_Reset", new Vector2(0.5f, 44f));
        Set(reset5.GetComponent<ResetButton>(), so => SetList(so.FindProperty("blocks"),
            new Object[] { b1.GetComponent<PushableBlock>(), b2.GetComponent<PushableBlock>() }));
        var chest = Obj(root, "R5_Chest", new Vector2(10.5f, 50f));
        Renderer(chest, chestClosed, floor: false);
        Box(chest, new Vector2(0.9f, 0.5f), trigger: false);
        var pickup = new SerializedObject(chest.AddComponent<ItemPickup>());
        pickup.FindProperty("flagId").stringValue = "PT_Chest";
        pickup.FindProperty("gold").intValue = 5;
        pickup.FindProperty("openedSprite").objectReferenceValue = chestOpen;
        SetList(pickup.FindProperty("items"), new Object[] { Load<ItemData>($"{ItemDir}/ITM_CrystalHeart.asset") });
        pickup.ApplyModifiedPropertiesWithoutUndo();

        // ---------------------------------------------------------------- Below
        Spawn(root, "below", new Vector2(26.5f, 3f), Vector2Int.down);
        var stairs = Obj(root, "Below_StairsUp", new Vector2(27f, 9.5f));
        var transition = stairs.AddComponent<RoomTransition>();
        stairs.GetComponent<BoxCollider2D>().size = new Vector2(2f, 1f);
        Set(transition, so => so.FindProperty("targetSpawnId").stringValue = "r4_return");

        // ---------------------------------------------------------------- Player, camera, build settings
        var player = Object.FindFirstObjectByType<PlayerController>();
        if (player != null) player.transform.position = new Vector3(3.5f, 2f, 0f);
        var cam = Camera.main;
        if (cam != null) cam.transform.position = new Vector3(7f, 5.5f, cam.transform.position.z);

        var buildScenes = EditorBuildSettings.scenes.ToList();
        if (buildScenes.All(s => s.path != ScenePath))
        {
            buildScenes.Add(new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = buildScenes.ToArray();
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[Phase4Setup] Đã dựng Puzzle_Test. Xoá save (menu Delete Save File) nếu muốn chơi lại từ đầu.");
    }

    // ================================================================== Scene helpers

    private static GameObject Obj(GameObject root, string name, Vector2 position)
    {
        var go = new GameObject(name);
        go.transform.SetParent(root.transform, false);
        go.transform.position = position;
        return go;
    }

    private static GameObject Place(GameObject root, string prefabName, string name, Vector2 position)
    {
        var prefab = Load<GameObject>($"{PrefabDir}/{prefabName}.prefab");
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, root.transform);
        go.name = name;
        go.transform.position = position;
        return go;
    }

    private static void Set(Object target, System.Action<SerializedObject> edit)
    {
        var so = new SerializedObject(target);
        edit(so);
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void Spawn(GameObject root, string id, Vector2 position, Vector2Int facing)
    {
        var go = Obj(root, $"Spawn_{id}", position);
        Set(go.AddComponent<SpawnPoint>(), so =>
        {
            so.FindProperty("id").stringValue = id;
            so.FindProperty("facing").vector2IntValue = facing;
        });
    }

    private static void Room(GameObject root, string name, Vector2 center, Vector2 size)
    {
        var go = Obj(root, $"Room_{name}", Vector2.zero);
        go.AddComponent<RoomBounds>();
        var box = go.GetComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.offset = center;
        box.size = size;
    }

    private static void FloorItem(GameObject root, string name, Vector2 position, ItemData item, Sprite sprite, string flagId)
    {
        var go = Obj(root, name, position);
        Renderer(go, sprite, floor: true);
        Box(go, new Vector2(0.8f, 0.8f), trigger: true);
        Set(go.AddComponent<ItemPickup>(), so =>
        {
            so.FindProperty("flagId").stringValue = flagId;
            so.FindProperty("hideWhenTaken").boolValue = true;
            SetList(so.FindProperty("items"), new Object[] { item });
        });
    }

    private static void Sign(GameObject root, string name, Vector2 position, string dialogueName, string[] lines)
    {
        string path = $"{DialogueDir}/{dialogueName}.asset";
        var data = Load<DialogueData>(path);
        if (data == null)
        {
            EnsureFolder(DialogueDir);
            data = ScriptableObject.CreateInstance<DialogueData>();
            AssetDatabase.CreateAsset(data, path);
        }
        data.lines = lines.Select(l => new DialogueData.Line { text = l }).ToList();
        EditorUtility.SetDirty(data);

        var prefab = Load<GameObject>("Assets/_Project/Prefabs/Environment/Sign.prefab");
        GameObject go;
        if (prefab != null)
        {
            go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, root.transform);
            go.name = name;
            go.transform.position = position;
        }
        else
        {
            go = Obj(root, name, position);
            Renderer(go, tiles["obj_sign"], floor: false);
            Box(go, new Vector2(0.8f, 0.5f), trigger: false);
        }
        Set(go.AddComponent<DialogueInteractable>(), so => so.FindProperty("dialogue").objectReferenceValue = data);
    }

    private static void Fill(Tilemap map, TileBase tile, int x0, int y0, int x1, int y1, HashSet<Vector3Int> record = null)
    {
        for (int x = x0; x <= x1; x++)
        for (int y = y0; y <= y1; y++)
        {
            var cell = new Vector3Int(x, y, 0);
            map.SetTile(cell, tile);
            record?.Add(cell);
        }
    }

    // ================================================================== Prefab / component helpers

    private static void Prefab(string name, System.Action<GameObject> build)
    {
        var go = new GameObject(name);
        try
        {
            build(go);
            PrefabUtility.SaveAsPrefabAsset(go, $"{PrefabDir}/{name}.prefab");
        }
        finally
        {
            Object.DestroyImmediate(go);
        }
    }

    /// <summary>Floor objects sit under the player on "Ground"; the rest sort by pivot on "Objects".</summary>
    private static SpriteRenderer Renderer(GameObject go, Sprite sprite, bool floor)
    {
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingLayerName = floor ? "Ground" : "Objects";
        sr.sortingOrder = floor ? FloorObjectOrder : 0;
        sr.spriteSortPoint = SpriteSortPoint.Pivot;
        return sr;
    }

    /// <summary>Box sitting on the cell (pivot = bottom-center).</summary>
    private static void Box(GameObject go, Vector2 size, bool trigger)
    {
        var box = go.AddComponent<BoxCollider2D>();
        box.isTrigger = trigger;
        box.size = size;
        box.offset = new Vector2(0f, Mathf.Min(size.y, 1f) * 0.5f);
    }

    /// <summary>Tall props with child sprites sort as one object.</summary>
    private static void Group(GameObject go)
    {
        var group = go.AddComponent<SortingGroup>();
        group.sortingLayerName = "Objects";
    }

    private static void SetList(SerializedProperty prop, IList<Object> values)
    {
        prop.arraySize = values.Count;
        for (int i = 0; i < values.Count; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
    }

    private static void Item(string assetName, string id, string displayName, string description)
    {
        string path = $"{ItemDir}/{assetName}.asset";
        var item = Load<ItemData>(path);
        if (item == null)
        {
            item = ScriptableObject.CreateInstance<ItemData>();
            AssetDatabase.CreateAsset(item, path);
        }
        item.id = id;
        item.displayName = displayName;
        item.description = description;
        item.type = ItemType.Key;
        EditorUtility.SetDirty(item);
    }

    private static ItemData[] RelicItems() => new[]
    {
        Load<ItemData>($"{ItemDir}/ITM_RelicSun.asset"),
        Load<ItemData>($"{ItemDir}/ITM_RelicMoon.asset"),
        Load<ItemData>($"{ItemDir}/ITM_RelicStar.asset"),
    };

    private static bool LoadTileSprites()
    {
        tiles = AssetDatabase.LoadAllAssetsAtPath(TilesetSlicer.TilesetPath).OfType<Sprite>().ToDictionary(s => s.name);
        if (tiles.Count > 0) return true;
        EditorUtility.DisplayDialog("Puzzle", "Chưa cắt tileset. Chạy menu 1 (Slice Ruins Tileset) trước.", "OK");
        return false;
    }

    private static T Load<T>(string path) where T : Object => AssetDatabase.LoadAssetAtPath<T>(path);

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
    }

    // ================================================================== Placeholder sprites

    private static readonly Color32 Clear = new Color32(0, 0, 0, 0);

    /// <summary>20×20 stone block with a bright rim, so it reads differently from walls (GDD).</summary>
    private static Sprite BlockSprite()
    {
        var rim = new Color32(235, 225, 170, 255);
        var face = new Color32(125, 120, 130, 255);
        var dark = new Color32(80, 76, 90, 255);
        var top = new Color32(160, 155, 165, 255);
        return PlaceholderSprites.LoadOrCreate($"{SpriteDir}/Placeholder_PushBlock.png", 20, 20, (x, y) =>
        {
            if (x == 0 || x == 19 || y == 0 || y == 19) return rim;
            if (y >= 14) return top;
            if ((x == 6 && y >= 4 && y <= 8) || (y == 8 && x >= 6 && x <= 11) || (x == 13 && y >= 2 && y <= 5)) return dark;
            return face;
        });
    }

    /// <summary>20×20 chasm tile filled by a block (the block's top, sunk to floor level).</summary>
    private static Sprite PitFilledSprite()
    {
        var edge = new Color32(60, 55, 70, 255);
        var face = new Color32(110, 105, 115, 255);
        return PlaceholderSprites.LoadOrCreate($"{SpriteDir}/Placeholder_PitFilled.png", 20, 20, (x, y) =>
            x <= 1 || x >= 18 || y <= 1 || y >= 18 ? edge : face);
    }

    /// <summary>10×12 lamp flame.</summary>
    private static Sprite FlameSprite()
    {
        var outer = new Color32(255, 140, 30, 255);
        var core = new Color32(255, 235, 120, 255);
        return PlaceholderSprites.LoadOrCreate($"{SpriteDir}/Placeholder_LampFlame.png", 10, 12, (x, y) =>
        {
            float half = 4.5f - y * 0.35f;
            float dx = Mathf.Abs(x - 4.5f);
            if (dx > half) return Clear;
            return dx < half - 1.5f && y < 8 ? core : outer;
        });
    }

    /// <summary>60×20 stone pedestal with 3 sockets.</summary>
    private static Sprite PedestalSprite()
    {
        var stone = new Color32(140, 130, 120, 255);
        var dark = new Color32(85, 78, 72, 255);
        var hole = new Color32(40, 36, 34, 255);
        return PlaceholderSprites.LoadOrCreate($"{SpriteDir}/Placeholder_Pedestal.png", 60, 20, (x, y) =>
        {
            if (x < 1 || x > 58 || y > 17) return Clear;
            if (x == 1 || x == 58 || y == 0 || y == 17) return dark;
            int local = x % 20;
            if (y >= 7 && y <= 14 && local >= 6 && local <= 13) return hole;
            return stone;
        });
    }

    /// <summary>14×8 gold key.</summary>
    private static Sprite KeySprite()
    {
        var gold = new Color32(240, 200, 60, 255);
        var dark = new Color32(150, 110, 30, 255);
        return PlaceholderSprites.LoadOrCreate($"{SpriteDir}/Placeholder_Key.png", 14, 8, (x, y) =>
        {
            float dx = x - 3f, dy = y - 4f;
            float d = dx * dx + dy * dy;
            if (d <= 2f) return Clear;
            if (d <= 9.5f) return d >= 6f ? dark : gold;
            if (x >= 6 && x <= 13 && (y == 4 || y == 3)) return gold;
            if ((x == 10 || x == 12) && y < 3 && y >= 1) return gold;
            return Clear;
        });
    }

    /// <summary>12×12 relic piece icons: Sun, Moon, Star (same order as <see cref="RelicItems"/>).</summary>
    private static Sprite[] RelicSprites()
    {
        var plate = new Color32(120, 110, 100, 255);
        var rim = new Color32(70, 64, 58, 255);
        Color32 Plate(int x, int y, out bool inside)
        {
            inside = x >= 1 && x <= 10 && y >= 1 && y <= 10;
            if (x == 0 || x == 11 || y == 0 || y == 11) return rim;
            return plate;
        }
        var sun = PlaceholderSprites.LoadOrCreate($"{SpriteDir}/Placeholder_RelicSun.png", 12, 12, (x, y) =>
        {
            var c = Plate(x, y, out _);
            float dx = x - 5.5f, dy = y - 5.5f;
            if (dx * dx + dy * dy <= 6.5f) return new Color32(255, 200, 40, 255);
            if ((Mathf.Abs(dx) < 0.6f || Mathf.Abs(dy) < 0.6f || Mathf.Abs(Mathf.Abs(dx) - Mathf.Abs(dy)) < 0.6f)
                && dx * dx + dy * dy <= 20f) return new Color32(255, 160, 30, 255);
            return c;
        });
        var moon = PlaceholderSprites.LoadOrCreate($"{SpriteDir}/Placeholder_RelicMoon.png", 12, 12, (x, y) =>
        {
            var c = Plate(x, y, out _);
            float dx = x - 5.5f, dy = y - 5.5f;
            float ox = x - 7.5f, oy = y - 6.5f;
            if (dx * dx + dy * dy <= 16f && ox * ox + oy * oy > 10f) return new Color32(190, 215, 255, 255);
            return c;
        });
        var star = PlaceholderSprites.LoadOrCreate($"{SpriteDir}/Placeholder_RelicStar.png", 12, 12, (x, y) =>
        {
            var c = Plate(x, y, out _);
            float dx = Mathf.Abs(x - 5.5f), dy = Mathf.Abs(y - 5.5f);
            if (dx + dy <= 3f || (dx < 0.6f && dy <= 4.6f) || (dy < 0.6f && dx <= 4.6f)) return new Color32(255, 255, 210, 255);
            return c;
        });
        return new[] { sun, moon, star };
    }
}
