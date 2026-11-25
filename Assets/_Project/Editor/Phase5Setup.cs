using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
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
///   18. L04 Wispy: the wisp blocks a 2-tile bridge over the underground lake.
///   19. L05 Phòng Bóng Tối: dark plaza, torch from the central campfire, 3 lamps → sealed door,
///       Dao Đồ Chơi, Chìa Khoá Cổ under the leaves (north-west) → locked door.
///   20. L06 Golem Nhỏ & Dơi Đá: double battle in front of the stairs down.
///   21. L07 Sàn Sập & Khối Đá Đôi: cracked field, 2 blocks into the 1-tile chasm; falling lands on the
///       lower floor (hint map, Dải Ruy Băng Cũ, stairs back up).
///   22. L08 Hiệp Sĩ Mù: hint NPC, mini-boss on the bridge, Bánh Quy Cổ Đại when spared.
///   23. L09 Đại Sảnh Ba Phong Ấn: last campfire, 3 side rooms (lamps / leaf piles / block on cracks)
///       give the 3 relic pieces, the pedestal opens the boss gate (Trái Tim Pha Lê Nhỏ behind it).
///   24. L10 Kẻ Canh Giữ: boss, farewell / last words, then the gate to Snow (end of the demo).
///   25. Demo_End: the "Hết demo" screen.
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
        NpcAnimationSetup.Attach(b.Encounter("Encounter_Dummy", new Vector2(6f, 8f), LevelBuilder.SpriteAt("Placeholder_Dummy.png"),
            new Vector2(2f, 0.5f), "L02_Dummy", true, pre, "ENM_Dummy"), "Dummy");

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
        NpcAnimationSetup.Attach(wispy, "Wispy");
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
        NpcAnimationSetup.Attach(b.Encounter("Encounter_GolemBat", new Vector2(6f, 10f), GolemBatSprite(),
            new Vector2(2f, 0.5f), "L06_GolemBat", false, pre, "ENM_Golem", "ENM_Bat"), "GolemBat");

        b.Finish(new Vector2(6f, 0f));
    }

    // ================================================================== L07

    // Upper floor of L07 (x 0..11, y 0..8): the cells that do NOT crack. They are exactly the
    // route needed to push both blocks into the 1-tile chasm at x 5 (map on the lower floor).
    private static bool L07Safe(int x, int y)
    {
        if (x <= 3 && y <= 3) return true;              // entrance (+ block 1 at (2, 2))
        if ((y == 1 || y == 2) && x >= 1 && x <= 10) return true; // rows to push the blocks to x 5
        return x == 5;                                  // column up to the chasm
    }

    [MenuItem("Tools/Final Gem/21. Build Ruins_L07", false, 21)]
    public static void BuildL07()
    {
        var b = LevelBuilder.Begin("Ruins_L07");
        if (b == null) return;

        // Upper floor: cracked field, chasm (y 9..10) only crossable at x 5 where 2 pits take the 2
        // blocks (the first block fills the near pit, the second rolls over it into the far one).
        b.Floor(1, -3, 2, -1);
        b.Floor(0, 0, 11, 8);
        b.Floor(5, 9, 5, 10);
        b.Floor(3, 11, 7, 12);
        b.Floor(5, 13, 6, 15);
        b.Wall(3, 13, 4, 15);
        b.Wall(7, 13, 7, 15);
        b.Path(1, -3, 2, 0);
        b.Path(5, 11, 6, 15);
        // Lower floor (x 20..31): safe, the hint map, the ribbon in a hidden corner, stairs back up.
        b.Floor(20, 0, 31, 8);
        b.Wall(20, 9, 20, 11, dark: true);
        b.Wall(23, 9, 31, 11, dark: true);
        b.Path(21, 4, 22, 11);
        b.Leaves(28, 6, 31, 8);

        b.Spawn("start", new Vector2(2f, 0f), Vector2Int.up);
        b.Spawn("north", new Vector2(6f, 12f), Vector2Int.down);
        b.Spawn("below", new Vector2(25.5f, 4f), Vector2Int.down);
        b.Room("Upper", new Vector2(6f, 6f), new Vector2(14f, 20f));
        b.Room("Lower", new Vector2(26f, 5.5f), new Vector2(14f, 13f));
        b.Exit("South", new Vector2(2f, -2.6f), new Vector2(2f, 0.8f), "Ruins_L06", "stairs");
        b.Exit("North", new Vector2(6f, 15.6f), new Vector2(2f, 0.8f), "Ruins_L08", "start");
        b.Exit("StairsUp", new Vector2(22f, 10.6f), new Vector2(2f, 0.8f), null, "start");

        for (int x = 0; x <= 11; x++)
        for (int y = 0; y <= 8; y++)
        {
            if (!L07Safe(x, y)) b.Cracked(x, y, "below");
        }

        var block1 = b.Puzzle("PushBlock", "Block1", new Vector2(2.5f, 2f));
        var block2 = b.Puzzle("PushBlock", "Block2", new Vector2(9.5f, 2f));
        LevelBuilder.Set(block1.GetComponent<PushableBlock>(), so => so.FindProperty("flagId").stringValue = "L07_Block1");
        LevelBuilder.Set(block2.GetComponent<PushableBlock>(), so => so.FindProperty("flagId").stringValue = "L07_Block2");
        for (int y = 9; y <= 10; y++)
        {
            var pit = b.Puzzle("Pit", $"Pit_{y}", new Vector2(5.5f, y));
            int row = y;
            LevelBuilder.Set(pit.GetComponent<Pit>(), so => so.FindProperty("flagId").stringValue = $"L07_Pit{row}");
        }
        var reset = b.Puzzle("ResetButton", "Reset", new Vector2(0.5f, 3f));
        LevelBuilder.Set(reset.GetComponent<ResetButton>(), so => LevelBuilder.SetList(so.FindProperty("blocks"),
            new Object[] { block1.GetComponent<PushableBlock>(), block2.GetComponent<PushableBlock>() }));
        b.Sign("Sign_Cracks", new Vector2(3.5f, 3f), "DLG_L07_Sign",
            SignHeader,
            "* \"Phiến đá nứt chỉ chịu nổi một bước chân.\n* Bước lần thứ hai, nó sẽ sụp xuống.\"",
            "* \"Kẻ đi lạc hãy tìm tấm bản đồ ở tầng dưới.\"");

        b.Npc("MapStone", new Vector2(24f, 7f), L07MapSprite(), new Vector2(1.6f, 0.5f), "DLG_L07_Map",
            "* (Một tấm bản đồ khắc trên phiến đá.)",
            "* (Những ô sáng là phiến đá chắc chắn.)\n* (Các ô tối... chắc chắn sẽ sụp.)",
            "* (Hai khối đá được vẽ dọc theo đường sáng,\n* cùng dồn về một chỗ hẹp trên miệng vực.)");
        b.Prop("Pillar", new Vector2(29f, 5f));
        b.Chest("Chest_Ribbon", new Vector2(30.5f, 7f), "L07_Chest", 0, "ITM_OldRibbon");

        b.Finish(new Vector2(2f, 0f));
    }

    // ================================================================== L08

    [MenuItem("Tools/Final Gem/22. Build Ruins_L08", false, 22)]
    public static void BuildL08()
    {
        var b = LevelBuilder.Begin("Ruins_L08");
        if (b == null) return;

        // Antechamber (the hint NPC) → 2-tile stone bridge over the void (the knight) → temple landing.
        b.Floor(4, -3, 5, -1);
        b.Floor(0, 0, 9, 5);
        b.Floor(4, 6, 5, 14);
        b.Floor(2, 15, 7, 17);
        b.Floor(4, 18, 5, 20);
        b.Wall(0, 6, 3, 8);
        b.Wall(6, 6, 9, 8);
        b.Wall(2, 18, 3, 20, dark: true);
        b.Wall(6, 18, 7, 20, dark: true);
        b.Path(4, -3, 5, 20);
        b.Flowers(7, 0, 8, 1);

        b.Spawn("start", new Vector2(5f, 0f), Vector2Int.up);
        b.Spawn("north", new Vector2(5f, 17f), Vector2Int.down);
        b.Room("Bridge", new Vector2(5f, 8.5f), new Vector2(12f, 25f));
        b.Exit("South", new Vector2(5f, -2.6f), new Vector2(2f, 0.8f), "Ruins_L07", "north");
        b.Exit("North", new Vector2(5f, 19.6f), new Vector2(2f, 0.8f), "Ruins_L09", "start");

        var hint = b.Npc("Npc_Hint", new Vector2(1.5f, 3f), HintNpcSprite(), new Vector2(0.7f, 0.4f), "DLG_L08_Hint",
            "* Ngươi định qua cầu à?\n* Hiệp Sĩ Mù gác ở đó đã nhiều năm rồi.",
            "* Ông ấy không nhìn thấy gì...\n* chỉ nghe tiếng động mà thôi.",
            "* <color=#7fc8ff>Hãy đứng yên như tượng đá\n* khi cơn gió xanh thổi qua.</color>",
            "* Và nếu không muốn đánh nhau...\n* hãy bước thật khẽ. Nhiều lần.");
        NpcAnimationSetup.Attach(hint, "HintNpc");

        var pre = LevelBuilder.Dialogue("DLG_L08_Knight",
            "* (Tiếng áo giáp vang lên giữa cây cầu...)",
            "* Hiệp Sĩ Mù: Ai đó?\n* Ta nghe thấy tiếng bước chân của ngươi.");
        NpcAnimationSetup.Attach(b.Encounter("Encounter_Knight", new Vector2(5f, 10f), KnightSprite(), new Vector2(2f, 0.5f),
            "L08_Knight", false, pre, "ENM_Knight"), "Knight");
        b.Aftermath("L08_Knight",
            new[]
            {
                "* Hiệp Sĩ Mù: ...Những bước chân nhẹ nhàng như vậy.\n* Ngươi không phải kẻ thù.",
                "* Hiệp Sĩ Mù: Cầm lấy. Ngươi sẽ cần nó cho chặng đường phía trước.",
            },
            new[] { "ITM_AncientCookie" },
            new[] { "* (Chiếc mũ giáp rỗng lăn lóc trên cây cầu đá...)" });

        b.Finish(new Vector2(5f, 0f));
    }

    // ================================================================== L09

    // Cells of the L09 east room (x 18..28, y 0..9) that do NOT crack: the block route along y 2
    // and up x 26 to the switch, then the way to the spike gate at x 22..23. Column x 17 (the
    // entrance) is never cracked.
    private static bool L09EastSafe(int x, int y)
    {
        if (y == 2 && x <= 25) return true;
        if (y == 1 && (x == 25 || x == 26)) return true;
        if (x == 26 && y >= 1 && y <= 7) return true;   // (26, 7) is the switch
        if (y == 6 && x >= 22 && x <= 25) return true;
        return (x == 22 || x == 23) && y >= 6;
    }

    [MenuItem("Tools/Final Gem/23. Build Ruins_L09", false, 23)]
    public static void BuildL09()
    {
        var b = LevelBuilder.Begin("Ruins_L09");
        if (b == null) return;

        // Hub (x 0..13, y 0..9): last campfire, relic pedestal + story, boss gate (north-east gap).
        b.Floor(6, -3, 7, -1);
        b.Floor(0, 0, 13, 9);
        b.Wall(0, 10, 1, 12);
        b.Wall(4, 10, 9, 12);
        b.Wall(12, 10, 13, 12);
        // West room (dark, 2 lamps → sealed alcove: Sun).
        b.Floor(-3, 4, -1, 5);
        b.Wall(-3, 6, -1, 8);
        b.Floor(-12, 0, -4, 9);
        b.Wall(-12, 10, -10, 12, dark: true);
        b.Wall(-7, 10, -4, 12, dark: true);
        b.Floor(-9, 10, -8, 12);
        b.Floor(-10, 13, -7, 15);
        b.Wall(-10, 16, -7, 18, dark: true);
        // Top room (search the leaf piles: Moon).
        b.Floor(2, 10, 3, 12);
        b.Floor(-1, 13, 6, 20);
        b.Wall(-1, 21, 6, 23);
        // East room (push the block over cracked floor → spikes: Star).
        b.Floor(14, 4, 16, 5);
        b.Wall(14, 6, 16, 8);
        b.Floor(17, 0, 28, 9);
        b.Wall(17, 10, 21, 12);
        b.Wall(24, 10, 28, 12);
        b.Floor(22, 10, 23, 12);
        b.Floor(21, 13, 24, 14);
        b.Wall(21, 15, 24, 17);
        // Boss gate → antechamber (Trái Tim Pha Lê Nhỏ) → L10.
        b.Floor(10, 10, 11, 12);
        b.Floor(9, 13, 12, 16);
        b.Wall(9, 17, 9, 19, dark: true);
        b.Wall(12, 17, 12, 19, dark: true);
        b.Path(6, -3, 7, 3);
        b.Path(-3, 4, 0, 5);
        b.Path(13, 4, 17, 5);
        b.Path(2, 10, 3, 13);
        b.Path(10, 10, 11, 19);
        b.Leaves(-1, 18, 1, 20);
        b.Leaves(4, 13, 6, 15);

        b.Spawn("start", new Vector2(7f, 0f), Vector2Int.up);
        b.Spawn("north", new Vector2(11f, 16f), Vector2Int.down);
        b.Spawn("east_in", new Vector2(16.5f, 4.5f), Vector2Int.right);
        b.Room("Hub", new Vector2(7f, 4.5f), new Vector2(20f, 17f));
        b.Room("West", new Vector2(-7.5f, 9f), new Vector2(11f, 20f));
        b.Room("East", new Vector2(22.5f, 8.5f), new Vector2(13f, 19f));
        b.Room("Top", new Vector2(2.5f, 18f), new Vector2(9f, 12f));
        b.Room("Gate", new Vector2(10.5f, 16.5f), new Vector2(5f, 9f));
        b.Exit("South", new Vector2(7f, -2.6f), new Vector2(2f, 0.8f), "Ruins_L08", "north");
        b.Exit("North", new Vector2(11f, 19.6f), new Vector2(2f, 0.8f), "Ruins_L10", "start");

        // --- Hub
        var fire = b.Campfire(new Vector2(7f, 4.5f), "Tàn tích - Đại Sảnh Ba Phong Ấn", new Vector2(7f, 3.3f),
            "* (Ánh lửa trại ấm áp xua đi cái lạnh của đại sảnh.)",
            "* (Phía sau cánh cổng lớn, có thứ gì đó đang chờ đợi.)\n* (Hãy kiểm tra trang bị và hồi đầy HP trước khi đi tiếp.)");
        LevelBuilder.Glow(fire, new Vector2(0f, 0.5f), new Color(1f, 0.7f, 0.4f), 3.5f, 0.8f);
        var gate = b.Puzzle("StoneDoor", "Door_BossGate", new Vector2(11f, 10f));
        LevelBuilder.Set(gate.GetComponent<Door>(), so =>
        {
            so.FindProperty("flagId").stringValue = "L09_Gate";
            so.FindProperty("lockedText").stringValue = "* Cánh cổng lớn bị phong ấn bằng ba lớp đá.\n* Có lẽ bệ phù điêu kia là chìa khoá.";
        });
        var pedestal = b.Puzzle("RelicPedestal", "Pedestal", new Vector2(3.5f, 7f));
        LevelBuilder.Set(pedestal.GetComponent<RelicPedestal>(), so =>
        {
            so.FindProperty("flagId").stringValue = "L09_Pedestal";
            LevelBuilder.SetList(so.FindProperty("targets"), new Object[] { gate });
        });
        b.Sign("Sign_Story", new Vector2(6f, 8f), "DLG_L09_Story",
            SignHeader,
            "* \"Mặt Trời thức giấc trước tiên, sưởi ấm tàn tích.\n* Khi Mặt Trời ngủ, Mặt Trăng lên ngôi.\"",
            "* \"Và sau cùng, những Vì Sao canh giấc\n* cho kẻ lữ hành tìm đường về nhà.\"");
        b.Chest("Chest_CrystalHeart", new Vector2(9.5f, 15f), "L09_Chest", 0, "ITM_CrystalHeart");

        // --- West: dark room, 2 lamps open the alcove with the Sun piece (torch from the hub campfire).
        b.DarkZone(new Vector2(-7.5f, 5f), new Vector2(9f, 10f));
        var sealW = b.Puzzle("StoneDoor", "Door_West", new Vector2(-8f, 10f));
        LevelBuilder.Set(sealW.GetComponent<Door>(), so =>
        {
            so.FindProperty("flagId").stringValue = "L09_SealWest";
            so.FindProperty("lockedText").stringValue = "* Cánh cửa khắc hình mặt trời.\n* Hai ngọn đèn hai bên đã tắt.";
        });
        var lampsW = new[] { new Vector2(-11f, 7f), new Vector2(-5f, 2f) };
        for (int i = 0; i < lampsW.Length; i++)
        {
            var lamp = b.Puzzle("LampPillar", $"LampWest{i + 1}", lampsW[i]);
            int n = i + 1;
            LevelBuilder.Set(lamp.GetComponent<LampPillar>(), so =>
            {
                so.FindProperty("flagId").stringValue = $"L09_Lamp{n}";
                LevelBuilder.SetList(so.FindProperty("targets"), new Object[] { sealW });
            });
        }
        b.FloorItem("Relic_Sun", new Vector2(-8.5f, 14f), LevelBuilder.SpriteAt("Placeholder_RelicSun.png"), "L09_Sun", "ITM_RelicSun");

        // --- Top: four leaf piles, the Moon piece is under the one farthest from the campfire.
        b.Sign("Sign_Top", new Vector2(2.5f, 20f), "DLG_L09_TopSign",
            SignHeader,
            "* \"Mặt Trăng ghét ánh lửa.\n* Nó trốn ở nơi xa ngọn lửa nhất.\"");
        b.FloorItem("Relic_Moon", new Vector2(-0.5f, 19f), LeafPileSprite(), "L09_Moon", "ITM_RelicMoon");
        foreach (var p in new[] { new Vector2(5.5f, 19f), new Vector2(0.5f, 14f), new Vector2(5.5f, 16f) })
        {
            b.Npc("LeafPile", p, LeafPileSprite(), new Vector2(0.8f, 0.3f), "DLG_L09_Leaves",
                "* (Bạn bới đống lá khô...)\n* (Chỉ có lá và bụi.)");
        }

        // --- East: push the block over the cracked floor onto the switch; spikes guard the Star piece.
        var block = b.Puzzle("PushBlock", "Block", new Vector2(19.5f, 2f));
        var spikes = new List<Object>();
        for (int x = 22; x <= 23; x++)
        {
            var g = b.Puzzle("SpikeGate", $"Spikes_{x}", new Vector2(x + 0.5f, 10f));
            int col = x;
            LevelBuilder.Set(g.GetComponent<Door>(), so => so.FindProperty("flagId").stringValue = $"L09_Spikes{col}");
            spikes.Add(g);
        }
        var sw = b.Puzzle("FloorSwitch", "Switch_Hold", new Vector2(26.5f, 7f));
        LevelBuilder.Set(sw.GetComponent<FloorSwitch>(), so =>
        {
            so.FindProperty("blocksOnly").boolValue = true;
            LevelBuilder.SetList(so.FindProperty("targets"), spikes);
        });
        var reset = b.Puzzle("ResetButton", "Reset", new Vector2(17.5f, 8f));
        LevelBuilder.Set(reset.GetComponent<ResetButton>(), so =>
            LevelBuilder.SetList(so.FindProperty("blocks"), new Object[] { block.GetComponent<PushableBlock>() }));
        for (int x = 18; x <= 28; x++)
        for (int y = 0; y <= 9; y++)
        {
            if (!L09EastSafe(x, y)) b.Cracked(x, y, "east_in");
        }
        b.FloorItem("Relic_Star", new Vector2(22.5f, 13f), LevelBuilder.SpriteAt("Placeholder_RelicStar.png"), "L09_Star", "ITM_RelicStar");

        b.Finish(new Vector2(7f, 0f));
    }

    // ================================================================== L10

    [MenuItem("Tools/Final Gem/24. Build Ruins_L10", false, 24)]
    public static void BuildL10()
    {
        var b = LevelBuilder.Begin("Ruins_L10");
        if (b == null) return;

        // Great vault with a huge campfire; the guardian stands in the north gate to Snow.
        b.Floor(7, -3, 8, -1);
        b.Floor(0, 0, 15, 11);
        b.Wall(0, 12, 6, 14, dark: true);
        b.Wall(9, 12, 15, 14, dark: true);
        b.Path(7, -3, 8, 14);

        b.Spawn("start", new Vector2(8f, 0f), Vector2Int.up);
        b.Spawn("gate", new Vector2(8f, 11f), Vector2Int.up);
        b.Room("Vault", new Vector2(8f, 6f), new Vector2(18f, 20f));
        b.Exit("South", new Vector2(8f, -2.6f), new Vector2(2f, 0.8f), "Ruins_L09", "north");

        var fire = b.Npc("BigCampfire", new Vector2(4f, 5f), LevelBuilder.SpriteAt("Placeholder_Campfire.png"),
            new Vector2(0.8f, 0.4f), "DLG_L10_Fire",
            "* (Một đống lửa cổ xưa cháy rực giữa căn hầm.)\n* (Tro tàn bay lên như những bông tuyết đen.)");
        fire.transform.localScale = new Vector3(2f, 2f, 1f);
        LevelBuilder.Glow(fire, new Vector2(0f, 0.5f), new Color(1f, 0.6f, 0.3f), 3f, 1f);
        FireParticles.Create(fire.transform, new Vector2(0f, 0.35f), 1f, 18f); // parent is already 2x
        foreach (var p in new[] { new Vector2(1.5f, 9f), new Vector2(14.5f, 9f), new Vector2(1.5f, 1f), new Vector2(14.5f, 1f) })
        {
            b.Prop("Pillar", p);
        }

        // Snow light behind the gate; the exit only exists once the guardian is spared or killed.
        var snow = b.Obj("SnowLight", new Vector2(8f, 14f));
        LevelBuilder.Glow(snow, Vector2.zero, new Color(0.8f, 0.9f, 1f), 2.5f, 0.9f);
        var endGate = b.EndGate(new Vector2(8f, 14.6f), new Vector2(2f, 0.8f), "gate");

        var pre = LevelBuilder.Dialogue("DLG_L10_Guardian",
            "* (Một bóng người cao lớn đứng trước cánh cổng phủ đầy tuyết trắng...)",
            "* Kẻ Canh Giữ: Dừng lại, đứa trẻ.\n* Bên ngoài cánh cổng này là một thế giới tàn nhẫn.",
            "* Kẻ Canh Giữ: Nếu muốn đi qua...\n* hãy cho ta thấy quyết tâm của ngươi.");
        NpcAnimationSetup.Attach(b.Encounter("Encounter_Guardian", new Vector2(8f, 12f), GuardianSprite(), new Vector2(2f, 0.5f),
            "L10_Guardian", false, pre, "ENM_Guardian"), "Guardian");
        b.Aftermath("L10_Guardian",
            new[]
            {
                "* Kẻ Canh Giữ: ...Ngươi thật sự không muốn làm hại ai.",
                "* Kẻ Canh Giữ: Cánh cổng này dẫn ra thế giới bên ngoài.\n* Hãy giữ lời hứa của ngươi... và sống sót.",
                "* (Cánh cổng phía Bắc từ từ mở ra.)\n* (Gió lạnh mang theo những bông tuyết ùa vào.)",
            },
            new string[0],
            new[]
            {
                "* Kẻ Canh Giữ: Hừ... vậy ra...\n* đó mới là con người thật của ngươi...",
                "* Kẻ Canh Giữ: Thế giới bên ngoài...\n* rồi sẽ nhớ điều này...",
                "* (Cánh cổng phía Bắc từ từ mở ra.)\n* (Gió lạnh mang theo những bông tuyết ùa vào.)",
            },
            snow, endGate);

        b.Finish(new Vector2(8f, 0f));
    }

    // ================================================================== Demo end

    [MenuItem("Tools/Final Gem/25. Build Demo_End Scene", false, 25)]
    public static void BuildDemoEnd()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        const string path = LevelBuilder.SceneDir + "/Demo_End.unity";
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        camGo.transform.position = new Vector3(0f, 0f, -10f);
        new GameObject("DemoEnd").AddComponent<DemoEndScreen>();

        EditorSceneManager.SaveScene(scene, path);
        LevelBuilder.AddToBuildSettings(path);
        Debug.Log("[Phase5Setup] Đã dựng Demo_End.");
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
        BuildL07();
        BuildL08();
        BuildL09();
        BuildL10();
        BuildDemoEnd();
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

    /// <summary>
    /// 36×39 map of the L07 upper floor carved in stone, 3 px per tile: light = safe tile, dark red =
    /// cracked, blue = the two pits, gray squares = the blocks. Drawn from <see cref="L07Safe"/>.
    /// </summary>
    private static Sprite L07MapSprite()
    {
        var stone = new Color32(90, 84, 78, 255);
        var safe = new Color32(225, 215, 170, 255);
        var cracked = new Color32(120, 45, 40, 255);
        var pit = new Color32(70, 120, 200, 255);
        var block = new Color32(160, 160, 170, 255);
        return PlaceholderSprites.LoadOrCreate($"{LevelBuilder.SpriteDir}/Placeholder_L07Map.png", 36, 39, (px, py) =>
        {
            int x = px / 3, y = py / 3;
            bool edge = px % 3 == 2 || py % 3 == 2;
            if (y <= 8)
            {
                if ((x == 2 || x == 9) && y == 2 && !edge) return block;
                return edge ? stone : L07Safe(x, y) ? safe : cracked;
            }
            if (y <= 10) return x == 5 && !edge ? pit : stone;
            return (x >= 3 && x <= 7 || y >= 13 && x >= 5 && x <= 6) && !edge ? safe : stone;
        });
    }

    /// <summary>14×18 small hooded ruins dweller.</summary>
    private static Sprite HintNpcSprite()
    {
        var cloak = new Color32(110, 140, 110, 255);
        var face = new Color32(230, 210, 180, 255);
        return PlaceholderSprites.LoadOrCreate($"{LevelBuilder.SpriteDir}/Placeholder_HintNpc.png", 14, 18, (x, y) =>
        {
            float dx = x - 6.5f;
            if (y >= 10 && dx * dx + (y - 13f) * (y - 13f) <= 16f)
                return dx * dx + (y - 12f) * (y - 12f) <= 4f ? face : cloak;
            if (y < 11 && Mathf.Abs(dx) <= 2f + (11 - y) * 0.4f) return cloak;
            return Clear;
        });
    }

    /// <summary>24×34 armored knight with a blindfold, sword at its side.</summary>
    private static Sprite KnightSprite()
    {
        var armor = new Color32(185, 190, 205, 255);
        var dark = new Color32(95, 100, 115, 255);
        var cloth = new Color32(200, 60, 60, 255);
        var blade = new Color32(225, 235, 255, 255);
        return PlaceholderSprites.LoadOrCreate($"{LevelBuilder.SpriteDir}/Placeholder_Knight.png", 24, 34, (x, y) =>
        {
            if (x >= 20 && x <= 21 && y >= 4 && y <= 26) return blade;      // sword
            if (x >= 18 && x <= 23 && y == 8) return dark;                  // hilt guard
            if (x >= 8 && x <= 15 && y >= 25 && y <= 32)                    // helmet
                return y == 28 || y == 29 ? cloth : armor;                  // blindfold
            if (x >= 6 && x <= 17 && y >= 10 && y <= 24) return y == 17 ? dark : armor; // body
            if ((x >= 7 && x <= 10 || x >= 13 && x <= 16) && y <= 9) return dark;        // legs
            return Clear;
        });
    }

    /// <summary>30×44 tall robed guardian wreathed in embers.</summary>
    private static Sprite GuardianSprite()
    {
        var robe = new Color32(70, 55, 60, 255);
        var ash = new Color32(150, 140, 135, 255);
        var ember = new Color32(255, 130, 50, 255);
        var eye = new Color32(255, 220, 120, 255);
        return PlaceholderSprites.LoadOrCreate($"{LevelBuilder.SpriteDir}/Placeholder_Guardian.png", 30, 44, (x, y) =>
        {
            float dx = x - 14.5f;
            if ((x == 12 || x == 17) && y == 36) return eye;
            if (y >= 31 && dx * dx + (y - 36f) * (y - 36f) <= 30f) return ash;     // head / hood
            if (y < 32 && Mathf.Abs(dx) <= 6f + (31 - y) * 0.25f)                  // robe
                return (x * 5 + y * 3) % 17 == 0 ? ember : robe;
            if (y >= 18 && y <= 26 && Mathf.Abs(dx) >= 9f && Mathf.Abs(dx) <= 13f && (x + y) % 4 == 0) return ember; // sparks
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
