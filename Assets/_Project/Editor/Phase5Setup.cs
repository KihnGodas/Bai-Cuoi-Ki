using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Phase 5: builds the Ruins levels (GDD "Thiết kế chi tiết cho 10 Level đầu") with
/// <see cref="LevelBuilder"/>, one menu per level. Run after menus 1 → 14. Each menu rebuilds its
/// scene from scratch (the scene is generated, do not hand-edit it — change the code instead).
/// Levels chain through exits: L01 north door → L02 → L03 → L04 ..., each with a way back.
///
///   15. L01 Cú Ngã Vào Tàn Tích: landing room (glowing control glyphs) + dark corridor, bright
///       floor switch (2 dull decoys) opens the north door.
///   16. L02 Hình Nộm Cổ: first campfire, the tutorial dummy blocks the stairs.
///   17. L03 Hành Lang Đá Rời: L-shaped room, push the block onto the switch (blocks only) to
///       lower the east spikes; reset button at the entrance; Kẹo Đá chest behind the spikes.
/// </summary>
public static class Phase5Setup
{
    private const string SignHeader = "* (Dòng chữ khắc trên bảng đá:)";

    // ================================================================== L01

    [MenuItem("Tools/Final Gem/15. Build Ruins_L01", false, 15)]
    public static void BuildL01()
    {
        var b = LevelBuilder.Begin("Ruins_L01");
        if (b == null) return;

        // Room 1 (x 0..13): the girl lands on a bed of golden leaves under the old well.
        b.Floor(0, 0, 13, 8);
        b.Wall(0, 9, 13, 11);
        // Corridor east.
        b.Floor(14, 3, 19, 6);
        b.Wall(14, 7, 19, 9);
        // Room 2 (x 20..29): dark stone corridor, door in the north wall at x 24..25.
        b.Floor(20, 0, 29, 10);
        b.Wall(20, 11, 23, 13, dark: true);
        b.Wall(26, 11, 29, 13, dark: true);
        b.Path(5, 3, 25, 4);
        b.Path(24, 5, 25, 13);
        b.Leaves(1, 2, 5, 6);
        b.Flowers(2, 3, 4, 4);
        b.Flowers(10, 0, 12, 1);

        b.Spawn("start", new Vector2(3.5f, 4f), Vector2Int.down);
        b.Spawn("door", new Vector2(25f, 10f), Vector2Int.down);
        b.Room("Room1", new Vector2(7f, 6f), new Vector2(14f, 12f));
        b.Room("Corridor", new Vector2(17f, 6.5f), new Vector2(6f, 7f));
        b.Room("Room2", new Vector2(25f, 7.5f), new Vector2(10f, 15f));

        b.Intro("L01_Intro", "DLG_L01_Intro",
            "* (Bạn rơi xuống từ miệng một cái giếng cổ...)",
            "* (Một thảm lá vàng đã đỡ lấy bạn.)\n* (Không có gì đau cả.)");

        // GDD: controls are glyphs glowing on the floor, the sign only confirms them.
        b.Decal("Glyph_Arrows", new Vector2(8f, 5f), ArrowsGlyph());
        b.Decal("Glyph_Z", new Vector2(3.5f, 5f), ZGlyph());
        b.Sign("Sign_Controls", new Vector2(3.5f, 6f), "DLG_L01_Sign",
            "* (Những ký hiệu cổ khắc trên tấm bảng đá khẽ phát sáng...)",
            "* Dùng <color=yellow>MŨI TÊN</color> hoặc <color=yellow>WASD</color> để di chuyển.",
            "* Nhấn <color=yellow>Z</color> để tương tác, <color=yellow>X</color> để huỷ, <color=yellow>C</color> để mở menu.");
        b.Prop("PillarBroken", new Vector2(11f, 6f));

        // Room 2: only the bright switch works (GDD "dẫm lên đúng công tắc sáng màu").
        var door = b.Puzzle("StoneDoor", "Door_North", new Vector2(25f, 11f));
        LevelBuilder.Set(door.GetComponent<Door>(), so =>
        {
            so.FindProperty("flagId").stringValue = "L01_Door";
            so.FindProperty("lockedText").stringValue = "* Cánh cửa đá đóng chặt.\n* Có vẻ một cơ chế nào đó điều khiển nó.";
        });
        var sw = b.Puzzle("FloorSwitch", "Switch_Bright", new Vector2(27.5f, 7f));
        LevelBuilder.Set(sw.GetComponent<FloorSwitch>(), so =>
        {
            so.FindProperty("mode").enumValueIndex = (int)FloorSwitch.Mode.Once;
            so.FindProperty("flagId").stringValue = "L01_Switch";
            LevelBuilder.SetList(so.FindProperty("targets"), new Object[] { door });
        });
        LevelBuilder.Glow(sw, new Vector2(0f, 0.3f), new Color(1f, 0.9f, 0.5f), 1.4f, 0.9f);
        foreach (var p in new[] { new Vector2(21.5f, 7f), new Vector2(27.5f, 1f) })
        {
            b.Prop("FloorButton", p, "Switch_Dull").GetComponent<SpriteRenderer>().color = new Color(0.45f, 0.45f, 0.5f);
        }
        b.Sign("Sign_Hint", new Vector2(22.5f, 10f), "DLG_L01_Hint",
            SignHeader,
            "* \"Phiến đá đã tắt chỉ còn là đá.\n* Hãy bước lên phiến đá còn giữ được ánh sáng.\"");
        b.Prop("Pillar", new Vector2(28.5f, 8.5f));

        b.Exit("North", new Vector2(25f, 12.6f), new Vector2(2f, 0.8f), "Ruins_L02", "start");
        b.Finish(new Vector2(3.5f, 4f));
    }

    // ================================================================== L02

    [MenuItem("Tools/Final Gem/16. Build Ruins_L02", false, 16)]
    public static void BuildL02()
    {
        var b = LevelBuilder.Begin("Ruins_L02");
        if (b == null) return;

        // Small room (x 0..11, y 0..7), corridor from L01 in the south, stairs in the north wall.
        b.Floor(0, 0, 11, 7);
        b.Floor(5, -3, 6, -1);
        b.Wall(0, 8, 4, 10);
        b.Wall(7, 8, 11, 10);
        b.Path(5, -3, 6, 10);
        b.Flowers(8, 0, 10, 1);

        b.Spawn("start", new Vector2(6f, 0f), Vector2Int.up);
        b.Spawn("stairs", new Vector2(6f, 7.2f), Vector2Int.down);
        b.Room("Room", new Vector2(6f, 3.5f), new Vector2(12f, 15f));
        b.Exit("South", new Vector2(6f, -2.6f), new Vector2(2f, 0.8f), "Ruins_L01", "door");
        b.Exit("Stairs", new Vector2(6f, 9.6f), new Vector2(2f, 0.8f), "Ruins_L03", "start");

        b.Campfire(new Vector2(2.5f, 5f), "Tàn tích - Phòng Hình Nộm", new Vector2(2.5f, 3.8f));
        b.Prop("Pillar", new Vector2(9.5f, 5f));

        // The dummy stands in the 2-tile stairway: its collider fills it until the battle is over.
        var pre = LevelBuilder.Dialogue("DLG_L02_Dummy",
            "* (Một hình nộm gỗ cũ kỹ chắn ngay trước cầu thang...)",
            "* (Nó bỗng khẽ cử động!)");
        b.Encounter("Encounter_Dummy", new Vector2(6f, 8f), LevelBuilder.SpriteAt("Placeholder_Dummy.png"),
            new Vector2(2f, 0.5f), "L02_Dummy", true, pre, "ENM_Dummy");

        b.Finish(new Vector2(6f, 0f));
    }

    // ================================================================== L03

    [MenuItem("Tools/Final Gem/17. Build Ruins_L03", false, 17)]
    public static void BuildL03()
    {
        var b = LevelBuilder.Begin("Ruins_L03");
        if (b == null) return;

        // L-shaped room: arm A x 0..17 y 0..5, arm B x 12..17 y 6..12. Entrance corridor in the
        // west, spike gate at x 18 (y 9..10) to a small room with the chest, exit east.
        b.Floor(-3, 2, -1, 3);
        b.Floor(0, 0, 17, 5);
        b.Floor(12, 6, 17, 12);
        b.Floor(18, 9, 18, 10);
        b.Floor(19, 8, 22, 11);
        b.Floor(23, 9, 24, 10);
        b.Wall(-3, 4, -1, 6);
        b.Wall(0, 6, 11, 8);
        b.Wall(12, 13, 17, 15);
        b.Wall(18, 11, 18, 13);
        b.Wall(19, 12, 22, 14);
        b.Wall(23, 11, 24, 13);
        b.Path(-3, 2, 3, 3);
        b.Path(18, 9, 24, 10);
        b.Leaves(8, 0, 10, 1);

        b.Spawn("start", new Vector2(-0.5f, 2.5f), Vector2Int.right);
        b.Spawn("east", new Vector2(23.5f, 9.5f), Vector2Int.left);
        b.Room("Hall", new Vector2(11f, 7.5f), new Vector2(30f, 17f));
        b.Exit("West", new Vector2(-2.5f, 3f), new Vector2(1f, 2f), "Ruins_L02", "stairs");
        b.Exit("East", new Vector2(24.5f, 10f), new Vector2(1f, 2f), "Ruins_L04", "start");

        // Solution: push the block right along y 2 to x 15, then up to the switch at (15, 11).
        // Pushed against the top wall of arm A it is stuck for good → reset button.
        var block = b.Puzzle("PushBlock", "Block", new Vector2(3.5f, 2f));
        var spikes = new List<Object>();
        for (int y = 9; y <= 10; y++)
        {
            var gate = b.Puzzle("SpikeGate", $"Spikes_{y}", new Vector2(18.5f, y));
            // Latched: once lowered they stay down, so coming back from L04 never traps the player.
            LevelBuilder.Set(gate.GetComponent<Door>(), so => so.FindProperty("flagId").stringValue = $"L03_Spikes{y}");
            spikes.Add(gate);
        }
        var sw = b.Puzzle("FloorSwitch", "Switch_Hold", new Vector2(15.5f, 11f));
        LevelBuilder.Set(sw.GetComponent<FloorSwitch>(), so =>
        {
            so.FindProperty("blocksOnly").boolValue = true;
            LevelBuilder.SetList(so.FindProperty("targets"), spikes);
        });
        var reset = b.Puzzle("ResetButton", "Reset", new Vector2(1.5f, 5f));
        LevelBuilder.Set(reset.GetComponent<ResetButton>(), so =>
            LevelBuilder.SetList(so.FindProperty("blocks"), new Object[] { block.GetComponent<PushableBlock>() }));
        b.Sign("Sign_Blocks", new Vector2(5.5f, 5f), "DLG_L03_Sign",
            SignHeader,
            "* \"Khối đá có viền sáng có thể đẩy được.\n* Chỉ sức nặng của đá mới làm công tắc lún xuống.\"",
            "* \"Lỡ đẩy kẹt? Hãy dẫm lên nút đỏ ở lối vào.\"");

        b.Chest("Chest_RockCandy", new Vector2(21.5f, 11f), "L03_Chest", 0, "ITM_RockCandy");

        b.Finish(new Vector2(-0.5f, 2.5f));
    }

    // ================================================================== L04

    [MenuItem("Tools/Final Gem/18. Build Ruins_L04", false, 18)]
    public static void BuildL04()
    {
        var b = LevelBuilder.Begin("Ruins_L04");
        if (b == null) return;

        // West landing x 0..4, 2-tile bridge (y 2..3) over the underground lake x 5..20, east landing x 21..25.
        b.Floor(-2, 2, -1, 3);
        b.Floor(0, 0, 4, 5);
        b.Floor(21, 0, 25, 5);
        b.Floor(26, 2, 27, 3);
        b.Water(5, 0, 20, 1);
        b.Water(5, 4, 20, 5);
        b.Wall(-2, 4, -1, 6);
        b.Wall(0, 6, 25, 8, dark: true);
        b.Wall(26, 4, 27, 6);
        b.Path(-2, 2, 27, 3); // also the bridge
        b.Flowers(1, 0, 2, 1);

        b.Spawn("start", new Vector2(0.5f, 2.5f), Vector2Int.right);
        b.Spawn("east", new Vector2(25.5f, 2.5f), Vector2Int.left);
        b.Room("Lake", new Vector2(12.5f, 4f), new Vector2(31f, 10f));
        b.Exit("West", new Vector2(-1.5f, 3f), new Vector2(1f, 2f), "Ruins_L03", "east");
        b.Exit("East", new Vector2(27.5f, 3f), new Vector2(1f, 2f), "Ruins_L05", "start");

        // Wispy floats in the middle of the bridge, blocking both rows.
        var pre = LevelBuilder.Dialogue("DLG_L04_Wispy",
            "* (Một đốm sáng nhỏ lơ lửng giữa cây cầu, phản chiếu xuống mặt hồ.)",
            "* Wispy: Ánh sáng của tớ...\n* ...có đẹp không?");
        var wispy = b.Encounter("Encounter_Wispy", new Vector2(12.5f, 2f), WispySprite(),
            new Vector2(1f, 2f), "L04_Wispy", false, pre, "ENM_Wispy");
        wispy.GetComponent<BoxCollider2D>().offset = new Vector2(0f, 1f);
        LevelBuilder.Glow(wispy, new Vector2(0f, 0.6f), new Color(0.7f, 0.9f, 1f), 2f, 0.8f);

        b.Finish(new Vector2(0.5f, 2.5f));
    }

    // ================================================================== L05

    [MenuItem("Tools/Final Gem/19. Build Ruins_L05", false, 19)]
    public static void BuildL05()
    {
        var b = LevelBuilder.Begin("Ruins_L05");
        if (b == null) return;

        // Dark plaza x 0..21 y 0..15 with the campfire in the middle. North: sealed door (3 lamps)
        // → lit antechamber (Dao Đồ Chơi) → locked door (Chìa Khoá Cổ) → L06.
        b.Floor(-3, 7, -1, 8);
        b.Floor(0, 0, 21, 15);
        b.Floor(7, 19, 14, 23);
        b.Wall(-3, 9, -1, 11);
        b.Wall(0, 16, 9, 18, dark: true);
        b.Wall(12, 16, 21, 18, dark: true);
        b.Wall(7, 24, 9, 26);
        b.Wall(12, 24, 14, 26);
        b.Path(-3, 7, 8, 8);
        b.Path(10, 10, 11, 26); // through both doorways
        b.Leaves(0, 12, 3, 15); // dry leaves in the north-west corner (the key is under them)
        b.Leaves(18, 0, 21, 1);

        b.Spawn("start", new Vector2(-0.5f, 7.5f), Vector2Int.right);
        b.Spawn("north", new Vector2(11f, 23f), Vector2Int.down);
        b.Room("Plaza", new Vector2(9.5f, 9f), new Vector2(27f, 20f));
        b.Room("Antechamber", new Vector2(11f, 23f), new Vector2(10f, 8f));
        b.Exit("West", new Vector2(-2.5f, 8f), new Vector2(1f, 2f), "Ruins_L04", "east");
        b.Exit("North", new Vector2(11f, 25.6f), new Vector2(2f, 0.8f), "Ruins_L06", "start");

        b.Intro("L05_Intro", "DLG_L05_Intro",
            "* (Một quảng trường tàn tích rộng lớn chìm trong màn đêm.)",
            "* (Ở chính giữa, một đống lửa trại vẫn đang cháy.)\n* (Có lẽ bạn có thể mồi một ngọn đuốc từ đó.)");
        b.DarkZone(new Vector2(11f, 8f), new Vector2(22f, 16f));

        // Resting at the campfire relights the torch (20 s); it glows so it can be found in the dark.
        var fire = b.Campfire(new Vector2(11f, 8f), "Tàn tích - Quảng trường tối", new Vector2(11f, 6.8f),
            "* (Ánh lửa trại xua tan bóng tối quanh bạn.)\n* (Bạn mồi lửa vào một nhánh cây khô.)");
        LevelBuilder.Glow(fire, new Vector2(0f, 0.5f), new Color(1f, 0.7f, 0.4f), 4f, 1f);

        var seal = b.Puzzle("StoneDoor", "Door_Seal", new Vector2(11f, 16f));
        LevelBuilder.Set(seal.GetComponent<Door>(), so =>
        {
            so.FindProperty("flagId").stringValue = "L05_Seal";
            so.FindProperty("lockedText").stringValue = "* Cánh cửa bị phong ấn.\n* Ba ngọn đèn đá quanh quảng trường đã tắt từ lâu.";
        });
        var lamps = new[] { new Vector2(19.5f, 12f), new Vector2(2.5f, 2f), new Vector2(19.5f, 2f) };
        for (int i = 0; i < lamps.Length; i++)
        {
            var lamp = b.Puzzle("LampPillar", $"Lamp{i + 1}", lamps[i]);
            int n = i + 1;
            LevelBuilder.Set(lamp.GetComponent<LampPillar>(), so =>
            {
                so.FindProperty("flagId").stringValue = $"L05_Lamp{n}";
                LevelBuilder.SetList(so.FindProperty("targets"), new Object[] { seal });
            });
        }
        b.FloorItem("LeafPile_Key", new Vector2(1.5f, 13f), LeafPileSprite(), "L05_Key", "ITM_AncientKey");

        // Antechamber (lit): the knife, then the locked door to L06.
        b.Chest("Chest_ToyKnife", new Vector2(8.5f, 22f), "L05_Chest", 0, "ITM_ToyKnife");
        var locked = b.Puzzle("StoneDoor", "Door_Locked", new Vector2(11f, 24f));
        LevelBuilder.Set(locked.GetComponent<Door>(), so =>
        {
            so.FindProperty("flagId").stringValue = "L05_KeyDoor";
            so.FindProperty("key").objectReferenceValue = LevelBuilder.Item("ITM_AncientKey");
            so.FindProperty("lockedText").stringValue = "* Cánh cửa bị khoá.\n* Ổ khoá cổ phủ đầy bụi.";
        });

        b.Finish(new Vector2(-0.5f, 7.5f));
    }

    // ================================================================== L06

    [MenuItem("Tools/Final Gem/20. Build Ruins_L06", false, 20)]
    public static void BuildL06()
    {
        var b = LevelBuilder.Begin("Ruins_L06");
        if (b == null) return;

        // The room behind the locked door: Golem Nhỏ + Dơi Đá guard the stairs down (north wall gap).
        b.Floor(5, -3, 6, -1);
        b.Floor(0, 0, 11, 9);
        b.Wall(0, 10, 4, 12, dark: true);
        b.Wall(7, 10, 11, 12, dark: true);
        b.Path(5, -3, 6, 12);

        b.Spawn("start", new Vector2(6f, 0f), Vector2Int.up);
        b.Spawn("stairs", new Vector2(6f, 9.2f), Vector2Int.down);
        b.Room("Room", new Vector2(6f, 4.5f), new Vector2(12f, 17f));
        b.Exit("South", new Vector2(6f, -2.6f), new Vector2(2f, 0.8f), "Ruins_L05", "north");
        b.Exit("Stairs", new Vector2(6f, 11.6f), new Vector2(2f, 0.8f), "Ruins_L07", "start");

        b.Prop("Pillar", new Vector2(2f, 7f));
        b.Prop("PillarIvy", new Vector2(10f, 7f));
        b.Prop("Rock", new Vector2(1.5f, 1f));

        var pre = LevelBuilder.Dialogue("DLG_L06_Guards",
            "* (Hai sinh vật đang canh giữ cầu thang dẫn xuống tầng ngầm...)",
            "* Dơi Đá: Kíttt! Có người tới kìa!\n* Golem Nhỏ: ...Ừm.");
        b.Encounter("Encounter_GolemBat", new Vector2(6f, 10f), GolemBatSprite(),
            new Vector2(2f, 0.5f), "L06_GolemBat", false, pre, "ENM_Golem", "ENM_Bat");

        b.Finish(new Vector2(6f, 0f));
    }

    // ================================================================== All

    [MenuItem("Tools/Final Gem/Build All Ruins Levels", false, 40)]
    public static void BuildAll()
    {
        // L01 first: it is the template the other levels are copied from.
        BuildL01();
        BuildL02();
        BuildL03();
        BuildL04();
        BuildL05();
        BuildL06();
    }

    // ================================================================== Placeholder sprites

    private static readonly Color32 Clear = new Color32(0, 0, 0, 0);
    private static readonly Color32 GlyphLine = new Color32(150, 235, 255, 230);
    private static readonly Color32 GlyphFill = new Color32(70, 140, 180, 90);

    /// <summary>38×25 arrow keys (↑ on top, ← ↓ → below) drawn as glowing floor lines.</summary>
    private static Sprite ArrowsGlyph()
    {
        return PlaceholderSprites.LoadOrCreate($"{LevelBuilder.SpriteDir}/Placeholder_GlyphArrows.png", 38, 25, (x, y) =>
        {
            if (y <= 11)
            {
                if (x <= 11) return Key(x, y, Vector2Int.left);
                if (x >= 13 && x <= 24) return Key(x - 13, y, Vector2Int.down);
                if (x >= 26) return Key(x - 26, y, Vector2Int.right);
            }
            else if (y >= 13 && x >= 13 && x <= 24) return Key(x - 13, y - 13, Vector2Int.up);
            return Clear;
        });
    }

    /// <summary>12×12 key with a "Z".</summary>
    private static Sprite ZGlyph()
    {
        return PlaceholderSprites.LoadOrCreate($"{LevelBuilder.SpriteDir}/Placeholder_GlyphZ.png", 12, 12, (x, y) =>
        {
            if (x == 0 || x == 11 || y == 0 || y == 11) return GlyphLine;
            bool z = (y == 9 && x >= 3 && x <= 8) || (y == 2 && x >= 3 && x <= 8)
                || (y > 2 && y < 9 && Mathf.Abs(x - (3 + (y - 2) * 5f / 7f)) < 0.75f);
            return z ? GlyphLine : GlyphFill;
        });
    }

    /// <summary>16×20 glowing wisp floating above its pivot.</summary>
    private static Sprite WispySprite()
    {
        var core = new Color32(240, 250, 255, 255);
        var halo = new Color32(150, 210, 255, 170);
        return PlaceholderSprites.LoadOrCreate($"{LevelBuilder.SpriteDir}/Placeholder_Wispy.png", 16, 20, (x, y) =>
        {
            float d = (x - 7.5f) * (x - 7.5f) + (y - 12f) * (y - 12f);
            if (d <= 9f) return core;
            if (d <= 28f) return halo;
            if (y >= 4 && y < 8 && Mathf.Abs(x - 7.5f) < (y - 3) * 0.5f) return halo; // wispy tail
            return Clear;
        });
    }

    /// <summary>20×12 pile of dry leaves.</summary>
    private static Sprite LeafPileSprite()
    {
        var leaf = new Color32(200, 150, 60, 255);
        var dark = new Color32(140, 95, 40, 255);
        return PlaceholderSprites.LoadOrCreate($"{LevelBuilder.SpriteDir}/Placeholder_LeafPile.png", 20, 12, (x, y) =>
        {
            float dx = (x - 9.5f) / 9.5f, dy = y / 11f;
            if (dx * dx + dy * dy > 1f) return Clear;
            return (x * 7 + y * 3) % 5 == 0 ? dark : leaf;
        });
    }

    /// <summary>40×30: the stone golem (left) with the bat hovering beside it.</summary>
    private static Sprite GolemBatSprite()
    {
        var stone = new Color32(140, 128, 115, 255);
        var crack = new Color32(85, 78, 70, 255);
        var bat = new Color32(110, 95, 150, 255);
        var eye = new Color32(255, 230, 120, 255);
        return PlaceholderSprites.LoadOrCreate($"{LevelBuilder.SpriteDir}/Placeholder_GolemBat.png", 40, 30, (x, y) =>
        {
            // Golem: body block + head block, x 2..21.
            bool golemBody = x >= 3 && x <= 20 && y <= 15;
            bool golemHead = x >= 7 && x <= 16 && y >= 16 && y <= 24;
            if ((x == 10 || x == 13) && y == 21) return eye;
            if (golemBody || golemHead) return (x == 8 && y >= 4 && y <= 10) || (y == 10 && x >= 8 && x <= 14) ? crack : stone;
            // Bat: round body with two wings, around (31, 20).
            float bx = x - 31f, by = y - 20f;
            if (bx * bx + by * by <= 9f) return (x == 30 || x == 32) && y == 21 ? eye : bat;
            if (Mathf.Abs(bx) >= 3f && Mathf.Abs(bx) <= 8f && by >= -1f && by <= 3f - Mathf.Abs(bx) * 0.3f) return bat;
            return Clear;
        });
    }

    /// <summary>One 12×12 key: outline + arrow pointing <paramref name="dir"/>.</summary>
    private static Color32 Key(int x, int y, Vector2Int dir)
    {
        if (x == 0 || x == 11 || y == 0 || y == 11) return GlyphLine;
        // Rotate so the arrow is always drawn pointing up in (u, v).
        float u = x, v = y;
        if (dir == Vector2Int.down) v = 11 - y;
        else if (dir == Vector2Int.left) { u = y; v = 11 - x; }
        else if (dir == Vector2Int.right) { u = y; v = x; }
        bool head = v >= 5 && v <= 9 && Mathf.Abs(u - 5.5f) <= (9 - v) * 0.8f + 0.5f;
        bool stem = v >= 2 && v < 5 && u >= 5 && u <= 6;
        return head || stem ? GlyphLine : GlyphFill;
    }
}
