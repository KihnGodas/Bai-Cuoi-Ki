using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Phase 2 (Battle core) setup, run in order after menus 1 → 7:
///   8. Build the battle data assets: Hình Nộm Cổ (L2 tutorial), Wispy (L4: sine bullets + ACT chain),
///      Golem Nhỏ + Dơi Đá (L6: 2 enemies, panic), Hiệp Sĩ Mù (L8: blue swords, 3 consecutive ACTs),
///      Kẻ Canh Giữ (L10 boss: 2 phases, 6-turn ACT chain) and a debug enemy with every bullet shape.
///   9. Wire the Battle scene (BattleManager + debug encounter so the scene can be played directly).
///  10. Put a test Hình Nộm in Room 2 of Ruins_L01 (L02 does not exist until Phase 5).
/// All menus are safe to re-run: assets are overwritten in place, scene objects are reused.
/// </summary>
public static class Phase2Setup
{
    private const string EnemyDir = "Assets/_Project/Data/Enemies";
    private const string AttackDir = "Assets/_Project/Data/Attacks";
    private const string DialogueDir = "Assets/_Project/Data/Dialogue";
    private const string DummyPath = EnemyDir + "/ENM_Dummy.asset";
    private const string DummySpritePath = "Assets/_Project/Art/Sprites/Placeholder_Dummy.png"; // overworld art, 20×30

    // ---------------------------------------------------------------- 8. Data

    [MenuItem("Tools/Final Gem/8. Build Battle Data", false, 8)]
    public static void BuildBattleData()
    {
        EnsureFolder(EnemyDir);
        EnsureFolder(AttackDir);

        // --- Hình Nộm Cổ (L2): 3 waves of slow drops in 5 s, cannot be lost (tutorial flag on the encounter).
        var drops = Pattern("ATK_Dummy_Drops", new Vector2(80f, 80f), 5f, "* ...",
            new AttackPattern.Wave { shape = WaveShape.Rain, startTime = 0.2f, count = 4, interval = 0.25f, speed = 40f, size = 3f },
            new AttackPattern.Wave { shape = WaveShape.Rain, startTime = 1.8f, count = 5, interval = 0.2f, speed = 45f, size = 3f },
            new AttackPattern.Wave { shape = WaveShape.Rain, startTime = 3.2f, count = 6, interval = 0.18f, speed = 50f, size = 3f });

        Enemy("ENM_Dummy", e =>
        {
            e.displayName = "Hình Nộm Cổ";
            e.sprite = BattleSprite("Dummy");
            e.placeholderColor = new Color(0.65f, 0.45f, 0.25f);
            e.checkText = "* Một hình nộm gỗ cũ kỹ dùng để luyện tập.\n* Có vẻ nó không muốn làm hại ai.";
            e.encounterText = "* Hình Nộm Cổ chắn đường!";
            e.flavorTexts = new List<string> { "* Hình Nộm Cổ đứng im lìm.", "* Gió lùa qua những khe gỗ nứt." };
            e.spareableText = "* Hình Nộm Cổ có vẻ hài lòng.\n* (Chọn MERCY → Tha)";
            e.maxHP = 15;
            e.attack = 1;
            e.defense = 0;
            e.expOnKill = 5;
            e.goldOnKill = 5;
            e.goldOnSpare = 5;
            e.acts = new List<EnemyData.ActOption>
            {
                new EnemyData.ActOption
                {
                    actName = "Nói chuyện",
                    lines = new List<string> { "* Bạn bắt chuyện với Hình Nộm.", "* Nó không trả lời...\n* nhưng có vẻ đang lắng nghe." },
                    mercyGain = 100,
                },
            };
            e.attacks = new List<AttackPattern> { drops };
        });

        // --- Wispy (L4 sample): sine wisps from both sides; "Khen ngợi ánh sáng" → "Khích lệ".
        var sine = Pattern("ATK_Wispy_Sine", new Vector2(120f, 80f), 6f, "* Lấp lánh~",
            new AttackPattern.Wave { shape = WaveShape.Sine, count = 10, interval = 0.5f, speed = 50f, size = 3f, amplitude = 12f, frequency = 1.2f });

        Enemy("ENM_Wispy", e =>
        {
            e.displayName = "Wispy";
            e.sprite = BattleSprite("Wispy");
            e.placeholderColor = new Color(0.8f, 0.95f, 1f);
            e.checkText = "* Một đốm sáng nhỏ lạc lối.\n* Rất thích được người khác chú ý.";
            e.encounterText = "* Wispy lững lờ bay tới!";
            e.flavorTexts = new List<string> { "* Wispy lơ lửng, toả ánh sáng yếu ớt.", "* Wispy liếc nhìn bạn đầy tò mò." };
            e.spareableText = "* Wispy đang vui vẻ nhảy múa.";
            e.maxHP = 18;
            e.attack = 4;
            e.defense = 0;
            e.expOnKill = 10;
            e.goldOnKill = 8;
            e.goldOnSpare = 10;
            e.acts = new List<EnemyData.ActOption>
            {
                new EnemyData.ActOption
                {
                    actName = "Khen ngợi ánh sáng",
                    lines = new List<string> { "* Bạn khen ánh sáng của Wispy thật đẹp.\n* Wispy sáng rực lên một chút." },
                    mercyGain = 30,
                },
                new EnemyData.ActOption
                {
                    actName = "Khích lệ",
                    lines = new List<string> { "* Bạn khích lệ Wispy.\n* Wispy vui vẻ xoay vòng!" },
                    mercyGain = 100,
                    requiresPreviousAct = "Khen ngợi ánh sáng",
                    wrongOrderLines = new List<string> { "* Wispy không hiểu bạn đang khích lệ điều gì..." },
                },
                new EnemyData.ActOption
                {
                    actName = "Đe doạ",
                    lines = new List<string> { "* Wispy co rúm lại sợ hãi." },
                    mercyGain = 0,
                },
            };
            e.attacks = new List<AttackPattern> { sine };
        });

        // --- L6 Golem Nhỏ & Dơi Đá: falling rocks + horizontal sound waves at the same time (a grid to
        // weave through diagonally). Spare the bat first ("Kể chuyện cười"), then "Nhường đường" works on
        // the golem. Killing one makes the other panic: faster, denser attacks.
        // Rewards (GDD, both): spare 18 Gold, kill 15 Gold + 22 EXP.
        var rocks = Pattern("ATK_Golem_Rocks", new Vector2(110f, 80f), 6f, "* Ầm... ầm...",
            new AttackPattern.Wave { shape = WaveShape.Rain, count = 9, interval = 0.6f, speed = 50f, size = 4f });
        var rocksPanic = Pattern("ATK_Golem_RocksPanic", new Vector2(110f, 80f), 6f, "* ẦM! ẦM! ẦM!",
            new AttackPattern.Wave { shape = WaveShape.Rain, count = 22, interval = 0.25f, speed = 80f, size = 4f });
        var waves = Pattern("ATK_Bat_Waves", new Vector2(110f, 80f), 6f, "* Kíttt~",
            new AttackPattern.Wave { shape = WaveShape.Horizontal, count = 8, interval = 0.7f, speed = 60f, size = 3f });
        var wavesPanic = Pattern("ATK_Bat_WavesPanic", new Vector2(110f, 80f), 6f, "* KÍTTTTT!!",
            new AttackPattern.Wave { shape = WaveShape.Horizontal, count = 18, interval = 0.3f, speed = 95f, size = 3f });

        Enemy("ENM_Golem", e =>
        {
            e.displayName = "Golem Nhỏ";
            e.sprite = BattleSprite("Golem");
            e.placeholderColor = new Color(0.55f, 0.5f, 0.45f);
            e.checkText = "* Một khối đá biết đi, chậm chạp nhưng tận tuỵ.\n* Nó chỉ làm theo người bạn Dơi Đá.";
            e.encounterText = "* Golem Nhỏ và Dơi Đá chặn lối xuống cầu thang!";
            e.flavorTexts = new List<string> { "* Golem Nhỏ đứng im như một tảng đá.", "* Golem Nhỏ liếc nhìn Dơi Đá chờ ra hiệu." };
            e.spareableText = "* Golem Nhỏ đã chịu nhường đường.";
            e.maxHP = 30;
            e.attack = 4;
            e.defense = 1;
            e.expOnKill = 11;
            e.goldOnKill = 8;
            e.goldOnSpare = 9;
            e.acts = new List<EnemyData.ActOption>
            {
                new EnemyData.ActOption
                {
                    actName = "Nhường đường",
                    lines = new List<string> { "* Bạn nép sang một bên, nhường lối cho Golem.", "* Golem Nhỏ gật gù...\n* Nó cũng bước sang một bên." },
                    mercyGain = 100,
                    requiresAllyCalmed = true,
                    wrongOrderLines = new List<string> { "* Golem Nhỏ liếc nhìn Dơi Đá đang vỗ cánh loạn xạ...\n* Nó không chịu nhúc nhích." },
                },
                new EnemyData.ActOption
                {
                    actName = "Đẩy",
                    lines = new List<string> { "* Bạn cố đẩy Golem Nhỏ.\n* Nó không suy suyển chút nào." },
                    mercyGain = 0,
                },
            };
            e.panicAttacks = new List<AttackPattern> { rocksPanic };
            e.panicText = "* Golem Nhỏ hoảng loạn!\n* Đá rơi dồn dập hơn!";
            e.attacks = new List<AttackPattern> { rocks };
        });

        Enemy("ENM_Bat", e =>
        {
            e.displayName = "Dơi Đá";
            e.sprite = BattleSprite("Bat");
            e.placeholderColor = new Color(0.45f, 0.4f, 0.6f);
            e.checkText = "* Một con dơi nhỏ hiếu động.\n* Nó rất thích nghe chuyện vui.";
            e.encounterText = "* Golem Nhỏ và Dơi Đá chặn lối xuống cầu thang!";
            e.flavorTexts = new List<string> { "* Dơi Đá bay vòng vòng, kêu inh ỏi.", "* Dơi Đá treo ngược và ngáp dài." };
            e.spareableText = "* Dơi Đá cười khúc khích không ngừng.";
            e.maxHP = 20;
            e.attack = 4;
            e.defense = 0;
            e.expOnKill = 11;
            e.goldOnKill = 7;
            e.goldOnSpare = 9;
            e.acts = new List<EnemyData.ActOption>
            {
                new EnemyData.ActOption
                {
                    actName = "Kể chuyện cười",
                    lines = new List<string> { "* Bạn kể chuyện con dơi đi lạc vì... quên bật đèn.", "* Dơi Đá cười lăn lộn!" },
                    mercyGain = 100,
                },
                new EnemyData.ActOption
                {
                    actName = "Xua đuổi",
                    lines = new List<string> { "* Bạn xua tay đuổi Dơi Đá.\n* Nó càng kêu to hơn." },
                    mercyGain = 0,
                },
            };
            e.panicAttacks = new List<AttackPattern> { wavesPanic };
            e.panicText = "* Dơi Đá hoảng loạn!\n* Sóng âm dồn dập và nhanh hơn!";
            e.attacks = new List<AttackPattern> { waves };
        });

        // --- L8 Hiệp Sĩ Mù (mini-boss): white swords (dodge) mixed with blue swords (stand still).
        // Spare: "Bước nhẹ nhàng" 3 turns in a row (34 mercy each, any other action resets it).
        // Rewards (GDD): spare 30 Gold (+ Bánh Quy Cổ Đại, given in the overworld), kill 35 EXP.
        var swords = Pattern("ATK_Knight_Swords", new Vector2(130f, 80f), 6f, "* ...Ta nghe thấy ngươi.",
            new AttackPattern.Wave { shape = WaveShape.Horizontal, count = 6, interval = 0.8f, speed = 70f, size = 3f },
            new AttackPattern.Wave { shape = WaveShape.Horizontal, color = BulletColor.Blue, startTime = 0.4f, count = 6, interval = 0.8f, speed = 70f, size = 3f });
        var blueWind = Pattern("ATK_Knight_BlueWind", new Vector2(120f, 80f), 6f, "* Gió xanh... hãy đứng yên.",
            new AttackPattern.Wave { shape = WaveShape.SweepVertical, color = BulletColor.Blue, count = 3, interval = 1.6f, speed = 45f, amplitude = 0f },
            new AttackPattern.Wave { shape = WaveShape.Rain, startTime = 0.8f, count = 8, interval = 0.6f, speed = 45f, size = 3f });
        var cross = Pattern("ATK_Knight_Cross", new Vector2(130f, 90f), 7f, "* Không ai qua được cây cầu này.",
            new AttackPattern.Wave { shape = WaveShape.SweepHorizontal, color = BulletColor.Blue, count = 3, interval = 2f, speed = 55f, amplitude = 0f },
            new AttackPattern.Wave { shape = WaveShape.Horizontal, startTime = 1f, count = 10, interval = 0.5f, speed = 80f, size = 3f });

        Enemy("ENM_Knight", e =>
        {
            e.displayName = "Hiệp Sĩ Mù";
            e.sprite = BattleSprite("Knight");
            e.battleMusic = Music.MiniBoss;
            e.placeholderColor = new Color(0.75f, 0.78f, 0.85f);
            e.checkText = "* Đội trưởng đội tuần tra, đã mù từ lâu.\n* Ông ấy chỉ nghe được tiếng động.";
            e.encounterText = "* Hiệp Sĩ Mù chặn giữa cây cầu!";
            e.flavorTexts = new List<string> { "* Hiệp Sĩ Mù nghiêng đầu lắng nghe.", "* Thanh kiếm của Hiệp Sĩ khẽ rung lên." };
            e.spareableText = "* Hiệp Sĩ Mù hạ kiếm xuống.";
            e.maxHP = 45;
            e.attack = 5;
            e.defense = 1;
            e.expOnKill = 35;
            e.goldOnKill = 0;
            e.goldOnSpare = 30;
            e.requireConsecutiveActs = true;
            e.acts = new List<EnemyData.ActOption>
            {
                new EnemyData.ActOption
                {
                    actName = "Bước nhẹ nhàng",
                    lines = new List<string> { "* Bạn bước thật khẽ, không gây ra tiếng động.", "* Hiệp Sĩ Mù có vẻ bối rối..." },
                    mercyGain = 34,
                },
                new EnemyData.ActOption
                {
                    actName = "Hét lớn",
                    lines = new List<string> { "* Bạn hét thật to!", "* Hiệp Sĩ Mù giận dữ vung kiếm về phía tiếng động!" },
                    mercyGain = 0,
                },
            };
            e.attacks = new List<AttackPattern> { swords, blueWind, cross };
        });

        // --- L10 Kẻ Canh Giữ Đống Tro Tàn (boss). Phase 1 (turns 1-3): spinning white fire rings in a
        // shrinking board. Phase 2 (turns 4-6, then repeating): horizontal / vertical fire sweeps mixed
        // with blue fire. Spare: "Trò chuyện" → "Hứa sẽ an toàn" → "Tha thứ" chained without a break
        // for 6 turns (17 mercy each). Rewards (GDD): spare 50 Gold, kill 80 EXP.
        var bossPatterns = new List<AttackPattern>
        {
            Pattern("ATK_Boss_Ring1", new Vector2(110f, 90f), 6f, "* Ngọn lửa này đã cháy hàng nghìn năm.",
                new AttackPattern.Wave { shape = WaveShape.ShrinkingRing, count = 3, interval = 1.8f, speed = 22f, amplitude = 44f, frequency = 50f, bulletsPerSpawn = 10 }),
            Pattern("ATK_Boss_Ring2", new Vector2(90f, 80f), 6f, "* Ngươi không thể rời khỏi nơi này.",
                new AttackPattern.Wave { shape = WaveShape.ShrinkingRing, count = 4, interval = 1.4f, speed = 25f, amplitude = 40f, frequency = -70f, bulletsPerSpawn = 11 }),
            Pattern("ATK_Boss_Ring3", new Vector2(70f, 70f), 6f, "* Thế giới bên ngoài sẽ huỷ hoại ngươi.",
                new AttackPattern.Wave { shape = WaveShape.ShrinkingRing, count = 4, interval = 1.3f, speed = 26f, amplitude = 34f, frequency = 90f, bulletsPerSpawn = 9 },
                new AttackPattern.Wave { shape = WaveShape.Rain, startTime = 0.5f, count = 8, interval = 0.6f, speed = 45f, size = 3f }),
            Pattern("ATK_Boss_SweepH", new Vector2(140f, 90f), 7f, "* Hãy nhìn ngọn lửa của ta!",
                new AttackPattern.Wave { shape = WaveShape.SweepHorizontal, count = 4, interval = 1.5f, speed = 70f, amplitude = 26f },
                new AttackPattern.Wave { shape = WaveShape.Rain, color = BulletColor.Blue, startTime = 0.7f, count = 12, interval = 0.45f, speed = 55f }),
            Pattern("ATK_Boss_SweepV", new Vector2(120f, 96f), 7f, "* Tro tàn... rồi sẽ phủ lên tất cả.",
                new AttackPattern.Wave { shape = WaveShape.SweepVertical, count = 4, interval = 1.5f, speed = 55f, amplitude = 28f },
                new AttackPattern.Wave { shape = WaveShape.Horizontal, color = BulletColor.Blue, startTime = 0.7f, count = 10, interval = 0.55f, speed = 70f }),
            Pattern("ATK_Boss_Cross", new Vector2(140f, 96f), 8f, "* ...Tại sao ngươi vẫn chưa gục ngã?",
                new AttackPattern.Wave { shape = WaveShape.SweepHorizontal, count = 3, interval = 2.4f, speed = 65f, amplitude = 28f },
                new AttackPattern.Wave { shape = WaveShape.SweepVertical, startTime = 1.2f, count = 3, interval = 2.4f, speed = 50f, amplitude = 30f },
                new AttackPattern.Wave { shape = WaveShape.Rain, color = BulletColor.Blue, startTime = 0.4f, count = 10, interval = 0.7f, speed = 50f }),
        };
        Enemy("ENM_Guardian", e =>
        {
            e.displayName = "Kẻ Canh Giữ";
            e.sprite = BattleSprite("Guardian");
            e.battleMusic = Music.Boss;
            e.placeholderColor = new Color(0.85f, 0.45f, 0.25f);
            e.checkText = "* Kẻ Canh Giữ Đống Tro Tàn.\n* Ông ấy đã bảo vệ cánh cổng này qua bao thế hệ.";
            e.encounterText = "* Kẻ Canh Giữ Đống Tro Tàn chặn trước cánh cổng!";
            e.flavorTexts = new List<string>
            {
                "* Ngọn lửa quanh Kẻ Canh Giữ bùng lên dữ dội.",
                "* Kẻ Canh Giữ nhìn bạn, ánh mắt đầy lo lắng.",
                "* Tro tàn lặng lẽ rơi xuống như tuyết.",
            };
            e.spareableText = "* Kẻ Canh Giữ từ từ hạ vũ khí xuống.";
            e.maxHP = 100;
            e.attack = 5;
            e.defense = 2;
            e.expOnKill = 80;
            e.goldOnKill = 0;
            e.goldOnSpare = 50;
            e.requireConsecutiveActs = true;
            e.acts = new List<EnemyData.ActOption>
            {
                new EnemyData.ActOption
                {
                    actName = "Trò chuyện",
                    lines = new List<string> { "* Bạn kể cho Kẻ Canh Giữ nghe về con đường đã đi qua.", "* Ông ấy im lặng lắng nghe." },
                    mercyGain = 17,
                },
                new EnemyData.ActOption
                {
                    actName = "Hứa sẽ an toàn",
                    lines = new List<string> { "* Bạn hứa sẽ cẩn thận ở thế giới bên ngoài.", "* Ngọn lửa của Kẻ Canh Giữ dịu đi một chút." },
                    mercyGain = 17,
                    requiresPreviousAct = "Trò chuyện",
                    wrongOrderLines = new List<string> { "* Kẻ Canh Giữ: Lời hứa của kẻ lạ mặt\n* chẳng có ý nghĩa gì với ta." },
                },
                new EnemyData.ActOption
                {
                    actName = "Tha thứ",
                    lines = new List<string> { "* Bạn nói rằng bạn không trách ông ấy.", "* Đôi tay Kẻ Canh Giữ khẽ run lên." },
                    mercyGain = 17,
                    requiresPreviousAct = "Hứa sẽ an toàn",
                    wrongOrderLines = new List<string> { "* Kẻ Canh Giữ: Tha thứ...?\n* Ngươi còn chưa hiểu ta là ai." },
                },
            };
            e.attacks = bossPatterns;
            e.attackLoopStart = 3; // turns 7+ stay in phase 2
        });

        // --- Debug: every bullet shape, one per turn (blue rain last).
        var debugPatterns = new List<AttackPattern>
        {
            Pattern("ATK_Debug_Rain", new Vector2(100f, 80f), 4f, "Rain",
                new AttackPattern.Wave { shape = WaveShape.Rain, count = 12, interval = 0.25f, speed = 60f }),
            Pattern("ATK_Debug_Horizontal", new Vector2(120f, 70f), 4f, "Horizontal",
                new AttackPattern.Wave { shape = WaveShape.Horizontal, count = 10, interval = 0.3f, speed = 70f }),
            Pattern("ATK_Debug_Ring", new Vector2(90f, 90f), 5f, "ShrinkingRing",
                new AttackPattern.Wave { shape = WaveShape.ShrinkingRing, count = 3, interval = 1.5f, speed = 25f, amplitude = 40f, frequency = 60f, bulletsPerSpawn = 10 }),
            Pattern("ATK_Debug_SweepH", new Vector2(140f, 80f), 5f, "SweepHorizontal",
                new AttackPattern.Wave { shape = WaveShape.SweepHorizontal, count = 4, interval = 1.1f, speed = 70f, amplitude = 24f }),
            Pattern("ATK_Debug_SweepV", new Vector2(100f, 90f), 5f, "SweepVertical",
                new AttackPattern.Wave { shape = WaveShape.SweepVertical, count = 4, interval = 1.1f, speed = 50f, amplitude = 26f }),
            Pattern("ATK_Debug_BlueRain", new Vector2(100f, 80f), 4f, "Blue: đứng yên!",
                new AttackPattern.Wave { shape = WaveShape.Rain, color = BulletColor.Blue, count = 20, interval = 0.15f, speed = 60f }),
        };
        Enemy("ENM_Debug", e =>
        {
            e.displayName = "Debug";
            e.placeholderColor = new Color(0.6f, 0.6f, 1f);
            e.checkText = "* Kẻ địch dùng để test mọi kiểu đạn.";
            e.encounterText = "* Debug xuất hiện. Mỗi lượt một kiểu đạn.";
            e.maxHP = 999;
            e.attack = 3;
            e.acts = new List<EnemyData.ActOption> { new EnemyData.ActOption { actName = "Kết thúc", lines = new List<string> { "* OK." }, mercyGain = 100 } };
            e.attacks = debugPatterns;
        });

        NpcAnimationSetup.ApplyBattleData(); // idle frames (Anim_*_Battle.png), saves the assets
        AssetDatabase.SaveAssets();
        Debug.Log("[Phase2Setup] Đã tạo dữ liệu battle trong Data/Enemies và Data/Attacks.");
    }

    // ---------------------------------------------------------------- 9. Battle scene

    [MenuItem("Tools/Final Gem/9. Setup Battle Scene", false, 9)]
    public static void SetupBattleScene()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.name != BattleContext.BattleSceneName)
        {
            EditorUtility.DisplayDialog("Setup Battle", "Hãy mở scene Battle trước.", "OK");
            return;
        }
        var dummy = AssetDatabase.LoadAssetAtPath<EnemyData>(DummyPath);
        if (dummy == null)
        {
            EditorUtility.DisplayDialog("Setup Battle", "Chưa có dữ liệu. Chạy menu 8 trước.", "OK");
            return;
        }

        var placeholder = GameObject.Find("BattleRoot_TODO_Phase2");
        if (placeholder != null) Undo.DestroyObjectImmediate(placeholder);

        var manager = Object.FindFirstObjectByType<BattleManager>();
        if (manager == null)
        {
            var go = new GameObject("BattleManager");
            Undo.RegisterCreatedObjectUndo(go, "Setup Battle");
            manager = Undo.AddComponent<BattleManager>(go);
        }

        var so = new SerializedObject(manager);
        SetEncounter(so.FindProperty("debugEncounter"), "Debug_Dummy", true, dummy);
        so.ApplyModifiedProperties();

        var cam = Camera.main;
        if (cam != null)
        {
            Undo.RecordObject(cam.transform, "Setup Battle");
            cam.transform.position = new Vector3(0f, 0f, -10f);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("[Phase2Setup] Đã thiết lập scene Battle. Nhớ Save scene (Ctrl+S).");
    }

    // ---------------------------------------------------------------- 10. Test encounter in L01

    [MenuItem("Tools/Final Gem/10. Add Test Dummy to Ruins_L01", false, 10)]
    public static void AddTestDummy()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.name != "Ruins_L01")
        {
            EditorUtility.DisplayDialog("Test Dummy", "Hãy mở scene Ruins_L01 trước.", "OK");
            return;
        }
        var dummy = AssetDatabase.LoadAssetAtPath<EnemyData>(DummyPath);
        var root = GameObject.Find("Gameplay");
        if (dummy == null || root == null)
        {
            EditorUtility.DisplayDialog("Test Dummy", "Chạy menu 7 (Setup Ruins_L01) và menu 8 (Battle Data) trước.", "OK");
            return;
        }

        var t = root.transform.Find("Encounter_TestDummy");
        GameObject go;
        if (t != null) go = t.gameObject;
        else
        {
            go = new GameObject("Encounter_TestDummy");
            go.transform.SetParent(root.transform, false);
            Undo.RegisterCreatedObjectUndo(go, "Add Test Dummy");
        }
        // Room 2 floor is x 20..29, y 0..10; keep clear of the path (x 24..25) and the floor button.
        go.transform.position = new Vector3(22f, 7f, 0f);

        var sr = GetOrAdd<SpriteRenderer>(go);
        sr.sprite = LoadOrCreateDummySprite();
        sr.sortingLayerName = "Objects";
        sr.spriteSortPoint = SpriteSortPoint.Pivot;

        var box = GetOrAdd<BoxCollider2D>(go);
        box.size = new Vector2(0.8f, 0.4f);
        box.offset = new Vector2(0f, 0.2f);

        var trigger = GetOrAdd<EncounterTrigger>(go);
        var so = new SerializedObject(trigger);
        SetEncounter(so.FindProperty("encounter"), "L01_TestDummy", true, dummy);
        so.FindProperty("preBattleDialogue").objectReferenceValue = LoadOrCreateDummyDialogue();
        so.ApplyModifiedProperties();
        NpcAnimationSetup.Attach(go, "Dummy");

        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("[Phase2Setup] Đã đặt Hình Nộm test trong Room 2. Nhớ Save scene (Ctrl+S).");
    }

    // ---------------------------------------------------------------- Helpers

    private static void SetEncounter(SerializedProperty encounter, string id, bool tutorial, params EnemyData[] enemies)
    {
        encounter.FindPropertyRelative("id").stringValue = id;
        encounter.FindPropertyRelative("tutorial").boolValue = tutorial;
        var list = encounter.FindPropertyRelative("enemies");
        list.arraySize = enemies.Length;
        for (int i = 0; i < enemies.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = enemies[i];
    }

    private static AttackPattern Pattern(string assetName, Vector2 boardSize, float duration, string intro, params AttackPattern.Wave[] waves)
    {
        var p = LoadOrCreate<AttackPattern>($"{AttackDir}/{assetName}.asset");
        p.boardSize = boardSize;
        p.duration = duration;
        p.introLine = intro;
        p.waves = new List<AttackPattern.Wave>(waves);
        EditorUtility.SetDirty(p);
        return p;
    }

    private static void Enemy(string assetName, System.Action<EnemyData> fill)
    {
        var e = LoadOrCreate<EnemyData>($"{EnemyDir}/{assetName}.asset");
        fill(e);
        EditorUtility.SetDirty(e);
    }

    /// <summary>Battle art for an enemy: Art/Sprites/{name}_Battle.png (the overworld art at 2×).</summary>
    private static Sprite BattleSprite(string name) =>
        AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/_Project/Art/Sprites/{name}_Battle.png");

    /// <summary>Overwrites in place so references from scenes keep working.</summary>
    private static T LoadOrCreate<T>(string path) where T : ScriptableObject
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset != null) return asset;
        asset = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }

    private static DialogueData LoadOrCreateDummyDialogue()
    {
        EnsureFolder(DialogueDir);
        var data = LoadOrCreate<DialogueData>(DialogueDir + "/DLG_L01_TestDummy.asset");
        data.lines = new List<DialogueData.Line>
        {
            new DialogueData.Line { text = "* (Một hình nộm gỗ cũ kỹ chắn ngang lối đi...)" },
            new DialogueData.Line { text = "* (Nó bỗng khẽ cử động!)" },
        };
        EditorUtility.SetDirty(data);
        AssetDatabase.SaveAssets();
        return data;
    }

    /// <summary>20×30 px placeholder: round head, body, arms and a post. Pivot at the bottom.</summary>
    private static Sprite LoadOrCreateDummySprite()
    {
        var wood = new Color32(166, 115, 64, 255);
        var dark = new Color32(102, 66, 33, 255);
        return PlaceholderSprites.LoadOrCreate(DummySpritePath, 20, 30, (x, y) =>
        {
            bool head = (x - 9.5f) * (x - 9.5f) + (y - 24f) * (y - 24f) <= 22f;
            bool body = x >= 7 && x <= 12 && y >= 9 && y <= 19;
            bool arms = x >= 2 && x <= 17 && y >= 15 && y <= 16;
            bool post = x >= 9 && x <= 10 && y <= 8;
            bool baseBlock = x >= 6 && x <= 13 && y <= 1;
            if (head || body || arms) return wood;
            if (post || baseBlock) return dark;
            return new Color32(0, 0, 0, 0);
        });
    }

    // Not "GetComponent() ?? Add()": in the Editor a missing component is a fake-null object.
    private static T GetOrAdd<T>(GameObject go) where T : Component
    {
        var c = go.GetComponent<T>();
        return c != null ? c : Undo.AddComponent<T>(go);
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
    }
}
