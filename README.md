# Final Gem — Demo "Ruins" (Level 1 – 10)

> RPG turn-based + giải đố, đồ hoạ pixel 8-bit. Một cô bé lạc vào thế giới kỳ ảo và phải tìm đường trở về; trên đường đi, người chơi chọn **làm bạn** hoặc **tiêu diệt** các sinh vật mình gặp — và game sẽ ghi nhớ điều đó.

| Mục | Nội dung |
|---|---|
| Phạm vi demo | Khu vực 1 – **Ruins**, Level 1 → Level 10 (5 giải đố, 4 creep / mini-boss, 1 boss) |
| Nhân sự / thời gian | 1 người, **8 tuần** |
| Nền tảng | PC (Windows) |
| Engine | Unity **6000.3.11f1**, URP 2D |
| Package chính (đã có sẵn) | Input System, Tilemap + Tilemap Extras, 2D Sprite / Aseprite Importer, Timeline, Test Framework |
| Tài liệu gốc | [Tài liệu thiết kế game.docx](Tài%20liệu%20thiết%20kế%20game.docx) |

---

## 1. Core loop

```
 KHÁM PHÁ ──► CHẠM TRÁN ──► LỰA CHỌN ──────────────► PHÒNG THỦ ──► KẾT QUẢ
 (đi lại,     (NPC chặn     ├─ TẤN CÔNG: minigame    (điều khiển    ├─ Tiêu diệt: EXP + Vàng
  giải đố,     đường,       │   canh nhịp thanh       Trái tim Đỏ   └─ Làm bạn:   chỉ Vàng
  nhặt đồ,     chuyển       │   trượt                 né đạn trong
  nói chuyện)  sang battle) └─ LÀM BẠN: chọn câu      khung vuông)
                                thoại tăng thiện cảm
        ▲                                                                │
        └────────────────────────────────────────────────────────────────┘
```

Mỗi lượt chiến đấu: người chơi hành động → NPC luôn tấn công lại (phase phòng thủ) → lặp đến khi NPC bị hạ hoặc được tha.

---

## 2. Kiến trúc đề xuất

### Cấu trúc thư mục

```
Assets/_Project/
├── Scripts/
│   ├── Core/        GameManager, SceneLoader, SaveSystem, ActionMemory, Input wrapper
│   ├── Overworld/   PlayerController, Interactable, RoomTransition, CameraFollow
│   ├── Puzzle/      FloorSwitch, PushableBlock, ResetButton, CrackedFloor, TorchLight, Door
│   ├── Battle/      BattleManager, FightMinigame, ActMenu, SoulController, BulletPattern, Bullet
│   ├── Dialogue/    DialogueBox (typewriter), DialogueRunner
│   ├── UI/          HUD, BattleMenu, InventoryMenu, PauseMenu
│   └── Data/        ScriptableObject definitions
├── Data/            Asset .asset của Enemy / Item / Dialogue / AttackPattern
├── Scenes/          Boot, MainMenu, Ruins_L01 … Ruins_L10, Battle
├── Prefabs/
├── Art/             Sprites, Tilesets, Animations
└── Resources/Audio/ Music, SFX (load theo tên file, xem Phase 6)
```

### Hệ thống chính

| Hệ thống | Trách nhiệm |
|---|---|
| `GameState` / `BattleContext` | Trạng thái xuyên scene (static): `PlayerStats`, kết quả từng encounter, điểm hồi sinh. Chuyển Overworld ↔ Battle bằng load scene thường (không additive); `BattleContext` lưu scene + vị trí người chơi để quay về đúng chỗ |
| `PlayerStats` | LV, EXP, HP, AT, DF, Vàng. Công thức theo GDD: **HP = 16 + 4·LV**, **AT = 8 + 2·LV**, **DF = 1 + ⌊(LV − 1) / 4⌋** (+ trang bị) |
| `Inventory` / `Equipment` | Vật phẩm hồi máu, vũ khí (AT), giáp (DF) |
| `ActionMemory` | Đếm số NPC đã tiêu diệt / làm bạn. Các encounter ở Ruins có cờ `countsTowardMemory = false`; sau khi qua cổng L10 thì bật vĩnh viễn |
| `SaveSystem` | Lưu JSON vào `Application.persistentDataPath` tại các đống lửa trại (Save Point) |
| ScriptableObject | `EnemyData` (HP, AT, DF, EXP, Vàng, danh sách ACT, pattern), `ItemData`, `AttackPattern`, `DialogueData`, `ActOption` |
| `BattleManager` | State machine: `Intro → PlayerMenu → (Fight / Act / Item / Mercy) → EnemyTurn (Defense) → CheckResult → …` |
| `FightMinigame` | Thanh trượt chạy ngang, nhấn Z càng gần tâm sát thương càng cao |
| `ActMenu` | Chọn hành động/câu thoại; mỗi lựa chọn đúng tăng "mercy meter"; đủ → có thể Tha |
| `SoulController` | Trái tim Đỏ di chuyển tự do 4 hướng trong khung (`BoxCollider2D` làm biên) |
| `AttackPattern` / `AttackRunner` | Pattern đạn data-driven (ScriptableObject, nhiều `Wave`); đạn **trắng** = phải né, đạn **xanh lam** = gây sát thương chỉ khi trái tim đang di chuyển |

### Phím điều khiển

| Phím | Overworld | Battle |
|---|---|---|
| Mũi tên / WASD | Di chuyển | Chọn menu / điều khiển trái tim |
| Z | Tương tác / xác nhận | Xác nhận / canh nhịp tấn công |
| X | Huỷ | Huỷ |
| C | Mở menu (túi đồ, trạng thái) | — |
| Esc | Tạm dừng (Tiếp tục / Cài đặt / Về menu chính) | Tạm dừng |

---

## 3. Lộ trình các Phase (8 tuần)

| Phase | Thời gian | Kết quả cần đạt |
|---|---|---|
| [0 – Setup](#phase-0--setup-project) | Tuần 1 (2–3 ngày đầu) | Project sạch, có git, chạy được scene rỗng |
| [1 – Overworld core](#phase-1--overworld-core) | Tuần 1 – 2 | Đi lại, tương tác, hội thoại, chuyển phòng |
| [2 – Battle core](#phase-2--battle-core) | Tuần 2 – 4 | Một trận đấu hoàn chỉnh cả 2 nhánh |
| [3 – Hệ thống RPG & dữ liệu](#phase-3--hệ-thống-rpg--dữ-liệu) | Tuần 4 | Túi đồ, trang bị, save/load, ghi nhớ hành động |
| [4 – Cơ chế giải đố](#phase-4--cơ-chế-giải-đố) | Tuần 5 | Bộ "lego" giải đố tái sử dụng được |
| [5 – Dựng 10 level Ruins](#phase-5--dựng-10-level-ruins) | Tuần 5 – 7 | Chơi được từ L1 đến hết L10 |
| [6 – Art, Audio, UI polish](#phase-6--art-audio-ui-polish) | Tuần 7 | Thay placeholder, có âm thanh, menu |
| [7 – Test, cân bằng, build](#phase-7--test-cân-bằng-build) | Tuần 8 | File `.exe` chạy ổn định |
| [Stretch (tuỳ chọn)](#stretch-tuỳ-chọn) | Nếu dư thời gian | Teaser phá bức tường thứ 4 |

> **Nguyên tắc solo dev:** làm gameplay bằng hình khối / sprite placeholder đến hết Phase 5. Chỉ thay art thật ở Phase 6 để không bị kẹt tiến độ.

---

### Phase 0 – Setup project

**Mục tiêu:** nền móng kỹ thuật để các phase sau không phải sửa lại.

- [x] `git init` + `.gitignore` cho Unity (bỏ `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `*.csproj`, `*.slnx`)
- [x] Tạo cây thư mục `Assets/_Project/...` như mục 2
- [x] Xoá `SampleScene` / `NewEmptyCSharpScript.cs`; tạo scene `Boot`, `MainMenu`, `Battle`, `Ruins_L01`
- [x] Camera: thêm **Pixel Perfect Camera** (URP 2D), độ phân giải tham chiếu 320×240, **PPU 20** (1 tile = 20 px = 1 unit → màn hình hiển thị 16×12 tile), Filter Mode = Point cho sprite
- [x] Cấu hình `InputSystem_Actions`: action map `Overworld` (Move, Interact, Cancel, Menu) và `Battle` (Move, Confirm, Cancel)
- [x] Chuẩn bị sprite placeholder: nhân vật, tường, sàn, khối đá, trái tim, đạn
- [x] Sorting Layers: `Ground`, `Objects`, `Player`, `Above`, `UI`

**Done khi:** mở `Boot` → load được `Ruins_L01` rỗng, commit đầu tiên lên git.

---

### Phase 1 – Overworld core

**Mục tiêu:** người chơi đi lại được trong một căn phòng và tương tác với thế giới.

- [x] `PlayerController`: di chuyển 4 hướng, va chạm với Tilemap (`TilemapCollider2D` + `CompositeCollider2D`), animation 4 hướng
- [x] `Interactable` (interface/base class): nhấn Z khi đứng cạnh và nhìn vào vật → gọi `Interact()`
- [x] `DialogueBox`: hiện chữ kiểu typewriter, Z để sang trang, X để hiện hết chữ
- [ ] Font **pixel** tiếng Việt có dấu tại `Resources/Fonts/DialogueFont` — *đã có, chờ kiểm tra*: **KVN-97** (`Assets/_Project/font/kvn-97.ttf`, đủ bộ chữ tiếng Việt), tạo bằng menu 26. Font vẽ trên lưới 9 px / em: đang dùng SDF nên hiển thị tốt ở mọi cỡ; muốn nét pixel sắc tuyệt đối thì đổi cỡ chữ UI sang bội số của 9 (Phase 6). Ký tự font không có (→, ♥...) tự lấy từ LiberationSans SDF
- [x] Bảng chỉ dẫn / NPC nói chuyện dùng `DialogueData`
- [x] `RoomTransition`: cửa / lối đi chuyển giữa các phòng hoặc scene, có fade đen
- [x] `CameraFollow` có giới hạn biên phòng
- [x] Khoá input người chơi khi đang hội thoại / chuyển cảnh

**Done khi:** đi được qua 2 phòng của L1, đọc được bảng chỉ dẫn.

---

### Phase 2 – Battle core

**Mục tiêu:** phase lớn nhất — một trận đấu chơi trọn vẹn theo cả nhánh Tấn công và Làm bạn.

**2a. Luồng trận đấu**
- [x] `EncounterTrigger` ở overworld → hiệu ứng chạm trán (nháy; âm thanh gắn ở Phase 6) → load scene `Battle` với `EnemyData`
- [x] `BattleManager` state machine theo lượt; hỗ trợ **1 hoặc 2 kẻ địch** (cần cho L6)
- [x] UI battle: HP bar người chơi, khung text mô tả trạng thái NPC, 4 nút **FIGHT / ACT / ITEM / MERCY**

**2b. Tấn công**
- [x] `FightMinigame`: thanh trượt, tính hệ số sát thương theo độ lệch tâm
- [x] Công thức sát thương dùng AT người chơi và DF kẻ địch; hiệu ứng rung + số damage

**2c. Làm bạn**
- [x] `ActMenu`: danh sách ACT từ `EnemyData`; lựa chọn đúng/sai/chuỗi đúng thứ tự tăng mercy
- [x] MERCY → Tha khi mercy đủ; tên NPC đổi màu vàng khi có thể tha

**2d. Phòng thủ**
- [x] Khung chiến đấu (bullet board) có thể đổi kích thước
- [x] `SoulController` – Trái tim Đỏ 4 hướng, i-frame sau khi trúng đạn
- [x] `Bullet` trắng (né) và **xanh lam** (chỉ gây sát thương khi trái tim di chuyển)
- [x] `BulletPattern` data-driven: rơi thẳng, bay hình sin, bay ngang, vòng tròn co lại, sóng quét ngang/dọc
- [x] Pattern kết thúc sau N giây → về lượt người chơi

**2e. Kết thúc trận**
- [x] Thắng → cộng EXP/Vàng, kiểm tra level-up theo bảng EXP (mục 6), trở về overworld đúng vị trí
- [x] Thua → màn Game Over → về điểm hồi sinh (`GameState.RespawnScene`, tạm thời = scene vừa rời đi)
- [x] Game Over load lại từ Save Point gần nhất (làm cùng `SaveSystem` ở Phase 3)
- [x] Cờ "tutorial" cho L2: đạn chỉ gây 1 dmg và tự trượt khi HP < 5

**Done khi:** đánh được trận Hình Nộm (L2) theo cả 2 nhánh và quay về overworld.

> Trạng thái: **xong, đã playtest**. L02 chưa có (Phase 5) nên Hình Nộm test được đặt ở Room 2 của `Ruins_L01` (menu 10). Scene `Battle` cũng chạy thẳng được trong Editor nhờ *Debug Encounter* của `BattleManager`.

---

### Phase 3 – Hệ thống RPG & dữ liệu

- [x] `PlayerStats` với công thức HP/AT/DF và bảng EXP (làm sớm ở Phase 2)
- [x] `Inventory` (giới hạn số ô), dùng item trong battle (ITEM) và ngoài overworld (menu C)
- [x] `Equipment`: vũ khí (Dao Đồ Chơi +3 AT), giáp (Dải Ruy Băng Cũ +2 DF)
- [x] Item hồi máu: Kẹo Đá (+10 HP), Bánh Quy Cổ Đại (hồi đầy), Trái Tim Pha Lê Nhỏ (+20 HP)
- [x] `SavePoint` (đống lửa trại): hồi đầy HP + lưu game
- [x] `SaveSystem`: lưu stats, túi đồ, level hiện tại, các NPC đã xử lý, trạng thái câu đố đã giải
- [x] `ActionMemory`: ghi lại kill/spare theo ID NPC, cờ `countsTowardMemory`
- [x] Màn hình trạng thái (LV, HP, AT, DF, EXP, Vàng)

**Done khi:** thoát game → vào lại → tiếp tục đúng trạng thái tại đống lửa.

> Trạng thái: **xong, đã playtest**. Vào game từ scene `Boot`: có file save thì tiếp tục tại đống lửa đã lưu, không có thì New Game (Main Menu thật làm ở Phase 6). Game Over cũng load lại save gần nhất. Trạng thái câu đố / rương lưu bằng *flag* trong `GameState` (`SetFlag` / `HasFlag`) — các cơ chế Phase 4 dùng chung cơ chế này. Đống lửa + rương test đặt ở Room 1 của `Ruins_L01` (menu 12).

---

### Phase 4 – Cơ chế giải đố

Mỗi cơ chế là một prefab độc lập, có thể kết nối với nhau qua sự kiện (`UnityEvent` hoặc interface `IActivatable`).

Code nằm ở `Scripts/Puzzle/`, prefab ở `Prefabs/Puzzle/`. Nguồn tín hiệu (`SignalSource`: công tắc, trụ đèn, bệ phù điêu) kéo các object nhận (`ISignalReceiver`: cửa, hàng chông) vào danh sách **Targets**. Trạng thái lưu bằng *flag* (`flagId`) nên giữ nguyên sau khi save/load.

- [x] `FloorSwitch` – công tắc sàn: **Hold** (giữ khi người / khối đá đứng lên, tuỳ chọn *chỉ khối đá*) hoặc **Once** (bấm một lần, lưu flag)
- [x] `Door` – cửa đá / hàng chông (`SpikeGate` là prefab dùng chung script): mở khi đủ **tất cả** hoặc **bất kỳ** tín hiệu, hoặc bằng chìa khoá (Z khi có item); có thể khoá mở vĩnh viễn bằng flag
- [x] `PushableBlock` – đẩy theo ô lưới (đi vào khối ~0.2 s), không đi xuyên tường / khối khác / cửa đóng; viền sáng để phân biệt với tường
- [x] `ResetButton` – nút **dẫm lên** ở đầu phòng (GDD L3), đưa các khối về vị trí ban đầu
- [x] `CrackedFloor` – bước lần 1 nứt, lần 2 sập → rơi xuống tầng dưới (SpawnPoint trong cùng scene hoặc scene khác, không mất máu)
- [x] `Pit` – ô vực: người không đi qua được, đẩy khối đá xuống để lấp thành cầu (GDD L7 "tạo cầu qua vực")
- [x] `PlayerTorch` + `DarkZone` – Light 2D của URP: trong vùng tối, Global Light tối đi, chỉ còn vùng sáng quanh người chơi; đuốc thắp ở đống lửa cháy 20 giây (nhấp nháy mạnh 3 giây cuối)
- [x] `LampPillar` – trụ đèn thắp bằng đuốc (lưu flag); Z vào trụ đã sáng để thắp lại đuốc
- [x] `Pickup` – dùng `ItemPickup` có sẵn (Phase 3) cho Chìa Khoá Cổ, mảnh phù điêu, rương đồ
- [x] `RelicPedestal` – 3 hốc; Z vào một hốc để xoay vòng các mảnh đang mang (trống → mảnh 1 → mảnh 2 → … → trống); đúng thứ tự Mặt Trời → Mặt Trăng → Ngôi Sao thì phát tín hiệu

**Done khi:** có một scene test chứa tất cả cơ chế hoạt động đúng.

> Trạng thái: **xong, đã playtest** trong scene `Puzzle_Test` (menu 13 → 14). Bố cục: 5 phòng xếp dọc nối bằng lối đi ở giữa — R1 đống lửa + chìa khoá + 3 mảnh phù điêu + cửa khoá; R2 khối đá + công tắc giữ → hàng chông + nút Reset; R3 phòng tối + 3 trụ đèn → cửa phong ấn; R4 bệ phù điêu + công tắc một lần → cửa, ô sàn nứt rơi xuống phòng *Below* (có cầu thang quay lại); R5 hàng vực, đẩy khối đá lấp để tới rương.

---

### Phase 5 – Dựng 10 level Ruins

Dùng lại các prefab của Phase 1 – 4, mỗi level là 1 scene (`Ruins_L01` … `Ruins_L10`). Bảng theo dõi ở mục 4.

Mỗi level được **dựng bằng code** (`Editor/Phase5Setup.cs`, dùng bộ helper `Editor/LevelBuilder.cs`) giống `Puzzle_Test`: menu của level copy scene mẫu `Ruins_L01` (camera, Global Light, Player) nếu chưa có, xoá `RoomGrid_*` + `Gameplay` cũ rồi dựng lại, tự sinh collision và thêm vào Build Settings. **Không sửa tay các scene này** — sửa code rồi chạy lại menu. Các level nối nhau bằng lối ra (có đường quay lại); lối ra tới level chưa dựng chỉ ghi cảnh báo trong Console.

- [x] **L1 – Cú Ngã Vào Tàn Tích:** 2 phòng, ký hiệu điều khiển phát sáng trên sàn, công tắc mở cửa đá — *xong, đã playtest* (lời dẫn rơi xuống giếng; chỉ công tắc sáng mở cửa, 2 công tắc mờ là mồi)
- [x] **L2 – Hình Nộm Cổ:** đống lửa trại đầu tiên, battle tutorial (3 đợt giọt nước, 5 giây) — *xong, đã playtest* (Hình Nộm chắn kín cầu thang đến khi đánh / tha)
- [x] **L3 – Hành Lang Đá Rời:** phòng chữ L, 1 khối đá, 1 công tắc, nút Reset, rương Kẹo Đá — *xong, đã playtest* (đẩy khối sang phải theo hàng y 2 tới x 15 rồi đẩy lên công tắc; hàng chông hạ vĩnh viễn)
- [x] **L4 – Wispy:** cầu qua hồ ngầm; đạn sin từ 2 bên; ACT "Khen ngợi ánh sáng" → "Khích lệ" — *xong, đã playtest* (Wispy chắn kín cầu 2 ô; nước là ô không đi được)
- [x] **L5 – Phòng Bóng Tối & Ngọn Đuốc:** quảng trường tối, 3 trụ đèn, Chìa Khoá Cổ góc Tây Bắc, Dao Đồ Chơi — *xong, đã playtest* (Z vào đống lửa giữa quảng trường để thắp đuốc; 3 trụ đèn mở cửa phong ấn phía Bắc → phòng sáng có rương Dao Đồ Chơi → cửa khoá cần Chìa Khoá Cổ dưới đống lá góc Tây Bắc)
- [x] **L6 – Golem Nhỏ & Dơi Đá:** 2 địch, đá rơi dọc + sóng âm ngang; ACT "Kể chuyện cười" (Dơi) → "Nhường đường" (Golem); địch còn lại hoảng loạn nếu 1 con bị giết — *xong, đã playtest*. Battle có thêm 2 tuỳ chọn trong `EnemyData`: ACT `requiresAllyCalmed` (chỉ có tác dụng khi đồng đội đã tha được / đã đi) và `panicAttacks` + `panicText` (đổi bộ pattern khi đồng đội bị giết)
- [x] **L7 – Mê Cung Sàn Sập & Khối Đá Đôi:** 2 tầng, bản đồ gợi ý ở tầng dưới, Dải Ruy Băng Cũ — *xong, đã playtest* (2 tầng trong cùng 1 scene; vực chỉ qua được ở 1 cột có 2 ô vực: khối thứ nhất lấp ô gần, khối thứ hai lăn qua lấp ô xa; ô an toàn = đúng đường đẩy 2 khối, các ô khác nứt; rơi xuống tầng dưới có bản đồ, rương và cầu thang về đầu phòng)
- [x] **L8 – Hiệp Sĩ Mù (mini-boss):** kiếm trắng + kiếm xanh; ACT "Bước nhẹ nhàng" 3 lượt liên tiếp; NPC gợi ý trước cửa — *xong, đã playtest* (tha → nhận Bánh Quy Cổ Đại qua `EncounterAftermath`)
- [x] **L9 – Đại Sảnh Ba Phong Ấn:** hub + 3 phòng nhỏ, 3 mảnh phù điêu, Save Point cuối trước boss — *xong, đã playtest* (Tây: phòng tối 2 trụ đèn → Mặt Trời; Trên: 4 đống lá → Mặt Trăng; Đông: đẩy khối trên sàn nứt → Ngôi Sao; bệ phù điêu mở cổng boss, sau cổng có rương Trái Tim Pha Lê Nhỏ)
- [x] **L10 – Kẻ Canh Giữ Đống Tro Tàn (boss):** — *xong, đã playtest*
  - Giai đoạn 1 (lượt 1–3): vòng lửa trắng xoay, thu hẹp khung (110×90 → 90×80 → 70×70)
  - Giai đoạn 2 (lượt 4–6): sóng lửa ngang/dọc xen đạn xanh; từ lượt 7 lặp lại giai đoạn 2 (`EnemyData.attackLoopStart`)
  - Làm bạn: "Trò chuyện" → "Hứa sẽ an toàn" → "Tha thứ" liên tục 6 lượt (17 mercy / lượt, sai thứ tự hoặc đánh là về 0)
  - Kết thúc: lời thoại tạm biệt / trăn trối (`EncounterAftermath`), mở cổng ra Snow, bật `ActionMemory` vĩnh viễn + tự lưu khi bước qua cổng (`EndOfDemoGate`), màn hình "Hết demo" (scene `Demo_End`, `DemoEndScreen`)

**Done khi:** chơi liền mạch từ L1 đến hết L10 (~35–45 phút) theo cả 2 nhánh.

> Trạng thái: **xong, đã playtest** — chơi liền mạch L1 → L10 → màn "Hết demo" theo cả 2 nhánh. Dựng lại toàn bộ bằng menu 8 → **Build All Ruins Levels**. Cân bằng chỉ số (HP / damage boss, lượng item hồi máu cho nhánh Làm bạn LV 1) để ở Phase 7.

---

### Phase 6 – Art, Audio, UI polish

- [x] Tileset Ruins + Rule Tile (tạm dùng asset tham khảo, xem [mục 8](#8-dựng-map-bằng-tilemap) và [Credits](#9-credits--license))
- [ ] Thay tileset tham khảo bằng art tự vẽ — **quyết định Phase 7: giữ nguyên** cho demo học tập, chỉ thay nếu phát hành công khai
- [x] Sprite nhân vật + animation 4 hướng (`Player.png`, `PlayerSpriteAnimator`); 6 kẻ địch có idle animation (`Anim_*` + `SpriteLoopAnimator`, sinh bằng `Tools/ArtGen/npc_art.ps1`)
- [x] **6.1 Hệ thống âm thanh** (chờ playtest): `AudioManager` trên `[Systems]` — nhạc lặp, chuyển mượt khi đổi scene, nhạc Ruins chơi tiếp đúng chỗ sau battle; SFX gắn vào chữ chạy, menu, chạm trán, đánh / trúng đạn / tan biến / tha, hồi máu, level-up, lưu, nhặt đồ, đẩy đá, sàn nứt / sập, thắp đèn, cửa, công tắc, phù điêu, vỡ tim. Âm lượng lưu trong `PlayerPrefs` (chỉnh ở Settings – 6.2). Không có tiếng bước chân (cố ý, giống Undertale)
- [ ] Nhạc / SFX thật thay cho âm thanh tạm — **quyết định Phase 7: giữ nguyên** âm thanh tạm cho demo. Cách thay nếu cần: đặt file cùng tên vào `Resources/Audio/Music` hoặc `Resources/Audio/SFX` (wav / ogg / mp3), **xoá file `.wav` tạm cùng tên**. Nhạc nên lặp liền mạch. Nhạc battle chọn theo `EnemyData.battleMusic` (Hiệp Sĩ Mù = MiniBoss, Kẻ Canh Giữ = Boss)
- [x] **6.2 UI nền tảng** (chờ playtest): theme chung trong `UIFactory` (màu, cỡ chữ 9 / 12 / 18 / 36, thanh bar, nền mờ); `MenuList` (danh sách + con trỏ trái tim, dùng cho mọi menu) và `ConfirmBox` (hỏi Có / Không). `DialogueBox`, `BattleUI`, menu C, menu lưu dùng chung các helper này
- [x] **6.3 Màn hình** (chờ playtest):
  - `Boot` → `MainMenu`: Tiếp tục (hiện tên, LV, giờ chơi, địa điểm của file save; xám nếu chưa có) / Trò chơi mới (có save thì hỏi trước rồi **xoá save**) / Cài đặt / Thoát
  - **Pause** (Esc): ở overworld khi đang tự do đi lại, và trong battle; dừng thời gian (`timeScale = 0`) và khoá phím battle
  - **Settings** (từ Main Menu hoặc Pause): âm lượng nhạc / hiệu ứng (bước 10%), toàn màn hình, VSync (lưu `PlayerPrefs`)
  - **Game Over**: trái tim nứt → vỡ thành mảnh → chữ GAME OVER hiện dần → chọn *Tiếp tục* (về đống lửa gần nhất) hoặc *Về menu chính*
- [x] **6.4 Hiệu ứng UI** (chờ playtest): `UIPanelAnim` (Fade / Pop / GrowY / trượt / Drop, chạy bằng unscaled time, toạ độ làm tròn theo pixel) và `CursorGlide` (trái tim lướt giữa các lựa chọn). Menu C trượt vào từ hai bên; hộp lưu, hộp xác nhận, Cài đặt bật ra kiểu Pop; Pause rơi từ trên xuống; hộp thoại mở dần từ dưới lên và có mũi tên ▼ nhấp nhô khi chờ Z; HUD battle trượt lên, bong bóng lời thoại bật ra; Main Menu có intro (Z / X để bỏ qua), tiêu đề nhấp nhô, dòng gợi ý nhịp sáng-tối; màn Hết demo hiện dần từng phần
- [x] Hiệu ứng (chờ playtest): rung màn hình trong battle (`Shaker`), flash trúng đạn (tim trắng + viền bullet board đỏ), particle lửa pixel cho lửa trại / trụ đèn / đuốc người chơi (`FireParticles`); chuyển cảnh đã có từ Phase 1

**Done khi:** nhân vật/quái có animation và phần art tạm (tileset, âm thanh, prop placeholder) được chấp nhận cho đồ án.

> Trạng thái: **xong theo phạm vi đã chốt** (25/11/2026). Tileset Ruins, audio tạm và các prop placeholder (campfire, chest, block, cửa, phù điêu…) **giữ nguyên**; NPC/quái đã có idle animation. Phase 7 chỉ còn test, cân bằng và build.

---

### Phase 7 – Test, cân bằng, build

- [ ] Playtest **nhánh Làm bạn** (giữ LV 1, 20 HP) và **nhánh Sát sinh** (đạt ~LV 4)
- [ ] Cân bằng damage đạn, HP kẻ địch, số lượng item hồi máu sao cho nhánh Làm bạn vẫn qua được boss L10
- [ ] Kiểm tra L2 không thể thua; các gợi ý (L7 bản đồ, L8 câu chữ xanh) đủ rõ
- [ ] Kiểm tra kẹt khối đá, rơi khỏi map, save/load tại mọi đống lửa
- [x] EditMode test cho công thức `PlayerStats` và bảng EXP — **71 test pass** (`Assets/Tests/EditMode/PlayerStatsTests.cs`)
- [x] Build script Windows x64 + tên game / icon / version (`Editor/BuildScript.cs`, `Art/AppIcon.png`) — đã build thử thành công trong bản copy sạch; còn build cuối từ project thật
- [ ] Chạy thử `.exe` trên máy khác / Windows Sandbox
- [ ] Quay video demo / chụp ảnh cho báo cáo đồ án

**Done khi:** file build chạy hết demo không lỗi, có video trình bày.

> Trạng thái kỹ thuật (25/11/2026):
> - Runtime tách assembly `FinalGem.Runtime.asmdef`; test assembly `FinalGem.Tests.EditMode.asmdef`.
> - Chạy test: Unity Test Runner → EditMode, hoặc CLI `Unity.exe -batchmode -projectPath <project> -runTests -testPlatform EditMode -testResults TestResults.xml`.
> - Build: menu **Tools ▸ Final Gem ▸ Build Windows x64** (hoặc `-executeMethod BuildScript.BuildFromCommandLine`). Output `Builds/Windows/v1.0.0/Final Gem.exe`, Mono x64, icon `AppIcon.png`; script chặn build nếu Build Settings thiếu/sai thứ tự 15 scene.
> - **Dev tools (chỉ trong Editor):** F1 overlay · H hồi đầy HP · G bất tử · R chơi lại màn · M đánh dấu encounter đã tha · I thêm item test · B battle debug · phím `1…9/0` nhảy tới Ruins L01…L10.
>
> **Baseline cân bằng trước playtest:** sát thương mỗi đạn = `max(1, ATK − DF/5)`. Ở LV1 (DF 1–3) boss L10 gây **5 dmg/lần trúng** (20 HP = 4 lần), 6 lượt phòng thủ. Vật phẩm hồi máu nhánh Làm bạn: Kẹo Đá +10 (L3), Bánh Quy hồi đầy (thưởng tha L8), Trái Tim Pha Lê +20 (L9) + đống lửa L2/L5/L9. Sau playtest chỉ chỉnh **data** (`ENM_Guardian.attack`, `ATK_Boss_*`, thêm item L9) và ghi lại số trước/sau.

---

### Stretch (tuỳ chọn)

Chỉ làm khi Phase 7 đã xong sớm:

- [ ] Teaser **phá bức tường thứ 4**: sau boss L10, game ghi một file `.txt` (vd. `ghi_nho.txt`) vào thư mục cài game với nội dung thay đổi theo lựa chọn của người chơi. Bọc trong `try/catch`, ưu tiên ghi vào `Application.dataPath/..`, fallback `persistentDataPath`
- [ ] Glitch UI nhẹ (shader / nhảy chữ) nếu người chơi đã tiêu diệt boss
- [ ] Prototype Trái tim Xanh dương (trọng lực) để giới thiệu khu vực Snow

---

## 4. Bảng theo dõi level

| Level | Tên | Loại | Cơ chế chính | Reward | Trạng thái |
|---|---|---|---|---|---|
| 1 | Cú Ngã Vào Tàn Tích | Giải đố | Di chuyển, tương tác Z, công tắc sàn | Mở lối vào trung tâm Ruins | ☑ |
| 2 | Hình Nộm Cổ | Chiến đấu (tutorial) | Battle UI, FIGHT/ACT, Trái tim Đỏ | Save Point, 5 Vàng (+5 EXP) | ☑ |
| 3 | Hành Lang Đá Rời | Giải đố | Đẩy khối, nút Reset | Kẹo Đá (+10 HP) | ☑ |
| 4 | Wispy | Chiến đấu | ACT theo tính cách NPC, đạn sin | 10 Vàng / 8 Vàng + 10 EXP | ☑ |
| 5 | Phòng Bóng Tối & Ngọn Đuốc | Giải đố | Tìm đồ, vùng sáng, đuốc 20s | Chìa Khoá Cổ, Dao Đồ Chơi (+3 AT) | ☑ |
| 6 | Golem Nhỏ & Dơi Đá | Chiến đấu | 2 kẻ địch, đạn giao thoa | 18 Vàng / 15 Vàng + 22 EXP | ☑ |
| 7 | Mê Cung Sàn Sập & Khối Đá Đôi | Giải đố | Sàn nứt, 2 tầng, đẩy 2 khối | Dải Ruy Băng Cũ (+2 DF) | ☑ |
| 8 | Hiệp Sĩ Mù | Mini-boss | Đạn xanh (đứng yên) | 30 Vàng + Bánh Quy Cổ Đại / +35 EXP | ☑ |
| 9 | Đại Sảnh Ba Phong Ấn | Giải đố tổng hợp | Tìm đồ + thắp lửa + đẩy đá | Mở cổng boss, Trái Tim Pha Lê Nhỏ | ☑ |
| 10 | Kẻ Canh Giữ Đống Tro Tàn | Boss | Boss 2 giai đoạn, quyết định đạo đức | 50 Vàng / +80 EXP, mở Snow, bật ghi nhớ | ☑ |

---

## 5. Rủi ro & lưu ý

| Rủi ro | Cách xử lý |
|---|---|
| Phase 2 (Battle) phình to, trễ tiến độ | Làm pattern đạn data-driven ngay từ đầu; nếu trễ, cắt bớt số pattern của creep, giữ đủ cho L8 & L10 |
| Art chiếm quá nhiều thời gian khi làm 1 mình | Placeholder đến hết Phase 5; dùng tileset/asset pixel miễn phí có license phù hợp nếu cần |
| Nhánh Làm bạn (LV 1, 20 HP) quá khó ở boss | Đảm bảo đủ item hồi máu trước L10 (L8, L9); test riêng nhánh này ở Phase 7 |
| Gợi ý giải đố / ACT không đủ rõ | Mô tả trạng thái NPC phải "gợi" được hành động đúng; cho 1–2 người chơi thử mù |
| Font tiếng Việt pixel thiếu dấu | Chọn font sớm ở Phase 1 (TextMeshPro + font pixel hỗ trợ Unicode tiếng Việt) |
| Ghi file ra ngoài game bị antivirus / quyền ghi chặn | Chỉ là stretch goal; luôn có `try/catch` và fallback |

---

## 6. Phụ lục — Level curve nhân vật (nhánh Sát sinh)

| LV | Tổng EXP | EXP cần thêm | HP tối đa |
|---|---|---|---|
| 1 | 0 | 10 | 20 |
| 2 | 10 | 20 | 24 |
| 3 | 30 | 40 | 28 |
| 4 | 70 | 50 | 32 |
| 5 – 8 | 120 – 500 | 80 – 300 | 36 – 48 |
| 9 – 12 | 800 – 2500 | 400 – 1500 | 52 – 64 |
| 13 – 16 | 3500 – 10000 | 1500 – 5000 | 68 – 80 |
| 17 – 20 | 15000 – 99999 | 10000 – 49999 | 84 – 99 |

Trong demo Ruins, tổng EXP tối đa ≈ 5 + 10 + 22 + 35 + 80 = **152** → nhân vật đạt khoảng **LV 4–5**.

---

## 7. Ngoài phạm vi demo (làm sau)

- Khu vực **Snow** (L11–20): câu đố trượt băng, Trái tim Xanh dương (trọng lực), Cửa hàng, Hộp cất đồ
- Khu vực **Waterfall** (L21–30): bản đồ tàng hình, Trái tim Xanh lá (khiên 4 hướng), nhiệm vụ phụ
- Khu vực **Magma Core** (L31–40): băng chuyền, laser, Trái tim Vàng (bắn trả), Fast Travel, glitch UI
- Khu vực **The Citadel** (L41–50): khung chiến đấu biến dạng, boss tạo file thật trên Windows, Phán Quyết Cuối Cùng, 2 kết cục
- Độ khó thay đổi theo `ActionMemory` (lời thoại, nhạc, sức mạnh kẻ địch)

---

## 8. Dựng map bằng Tilemap

### File

| Đường dẫn | Nội dung |
|---|---|
| `Assets/_Project/Art/Tilesets/Ruins/ruins_tileset.png` | Tileset đã tách nền trong suốt (bản gốc: `ruins_tileset_src.png`) |
| `.../Ruins/RuleTiles/` | `RT_Ruins_Floor`, `RT_Ruins_Path`, `RT_Ruins_Wall`, `RT_Ruins_WallDark`, `RT_Ruins_Leaves`, `RT_Ruins_Flowers` |
| `.../Ruins/Tiles/` | Tile lẻ `T_rRR_cCC` (đúng vị trí hàng/cột trên tileset) + `T_Collision` |
| `.../Ruins/Palettes/Ruins.prefab` | Tile Palette: hàng trên cùng là Rule Tile, bên dưới là toàn bộ tileset |
| `Assets/_Project/Prefabs/Environment/` | `RoomGrid` (khung Tilemap chuẩn) + vật thể: Door, Pillar, Sign, Rock, FloorButton, … |
| `Docs/Reference/` | Ảnh full map Ruins, chỉ dùng tham khảo bố cục (không import vào Unity) |

### Menu `Tools ▸ Final Gem` (chạy theo thứ tự)

1. **Slice Ruins Tileset**: thiết lập import pixel art và cắt tileset (lưới 20×20, offset 1, padding 1, bỏ ô trống)
2. **Build Ruins Rule Tiles + Palette**: tạo Rule Tile, tile lẻ, tile va chạm và Tile Palette
3. **Build Ruins Prefabs**: tạo `RoomGrid` và prefab vật thể
4. **Paint Ruins_L01 Layout**: vẽ sẵn layout Level 1 (cần mở scene `Ruins_L01` trước)
5. **Slice Player Sprite**: cắt `Art/Sprites/Player.png` (đã tách nền; bản gốc `Player_src.png`) thành 12 frame đi 4 hướng
6. **Build Player Prefab**: tạo `Prefabs/Player.prefab` (Rigidbody2D, collider ở chân, di chuyển, tương tác, animation)
7. **Setup Ruins_L01 Gameplay**: tạo object `Gameplay` (SpawnPoint, RoomBounds từng phòng, lối ra cửa Bắc), đặt Player, gắn `CameraFollow` cho camera và hội thoại cho bảng chỉ dẫn. Chạy lại sau mỗi lần dùng menu 4
8. **Build Battle Data**: tạo `Data/Enemies` (`ENM_Dummy` – Hình Nộm Cổ, `ENM_Wispy` – mẫu L4, `ENM_Debug` – mỗi lượt một kiểu đạn) và `Data/Attacks`
9. **Setup Battle Scene**: thêm `BattleManager` vào scene `Battle` (cần mở scene `Battle` trước). Bấm Play trong scene này để test thẳng trận *Debug Encounter* (đổi kẻ địch trong Inspector)
10. **Add Test Dummy to Ruins_L01**: đặt Hình Nộm test ở Room 2 (cần mở `Ruins_L01`; chạy sau menu 7 và 8)
11. **Build Item Data**: tạo vật phẩm trong `Data/Items` và `Resources/ItemDatabase` (danh sách mọi `ItemData` để save/load theo `id`). **Chạy lại mỗi khi thêm item mới**
12. **Add Save Point + Test Chest to Ruins_L01**: đống lửa (hồi đầy HP + lưu) và rương test (Kẹo Đá, Dao Đồ Chơi, Dải Ruy Băng Cũ, 10 Vàng) ở Room 1
13. **Build Puzzle Prefabs + Relic Items**: tạo prefab giải đố trong `Prefabs/Puzzle` và 3 mảnh phù điêu (`ITM_RelicSun/Moon/Star`), cập nhật `ItemDatabase`
14. **Build Puzzle Test Scene**: dựng lại toàn bộ `Scenes/Puzzle_Test.unity` (copy camera / Global Light / Player từ `Ruins_L01`) và thêm vào Build Settings. Scene này dựng tự động, không nên sửa tay
26. **Build Dialogue Font (KVN-97)**: tạo `Resources/Fonts/DialogueFont` (TMP Font Asset, atlas tĩnh gồm ASCII + toàn bộ chữ tiếng Việt, dự phòng LiberationSans) — hộp thoại, battle và menu tự dùng font này. Chạy lại nếu thay file `.ttf`
27. **Generate Placeholder Audio**: tạo âm thanh 8-bit tạm (`.wav`) cho mọi `Sfx` / `Music` trong `Resources/Audio`. Chỉ tạo file còn thiếu — file đã có (kể cả nhạc thật) không bị ghi đè; xoá file nào để tạo lại file đó
15 → 24. **Build Ruins_L01 … L10** (Phase 5): dựng lại scene của level đó từ đầu (xem Phase 5). 25. **Build Demo_End Scene**: màn hình "Hết demo". Chạy lại **menu 8** trước để có dữ liệu Golem Nhỏ / Dơi Đá / Hiệp Sĩ Mù / Kẻ Canh Giữ. **Build All Ruins Levels** chạy tất cả theo thứ tự (L01 trước vì là scene mẫu). Từ Phase 5, menu 4 / 7 / 10 / 12 (layout cũ + đồ test trong `Ruins_L01`) **không dùng nữa** — chạy lại chúng sẽ thêm lại đồ test vào L01
- **Delete Save File**: xoá file save (`%USERPROFILE%/AppData/LocalLow/<company>/<product>/save0.json`) để chơi lại từ đầu

Các menu chạy lại nhiều lần đều an toàn: asset được ghi đè tại chỗ nên tham chiếu trong scene không bị mất.

### Cấu trúc mỗi level (`RoomGrid`)

| Tilemap | Sorting Layer | Vẽ gì |
|---|---|---|
| `TM_Floor` | Ground 0 | `RT_Ruins_Floor` + `RT_Ruins_Path` (**cùng một tilemap** để hai loại tự nối góc bo tròn) |
| `TM_FloorDetail` | Ground 1 | Hoa, lá, vết nứt, đá vụn (tile lẻ hàng 4–6, cột 24–31) |
| `TM_Walls` | Objects | `RT_Ruins_Wall` / `RT_Ruins_WallDark` |
| `TM_Above` | Above | Những gì phải che lên người chơi |
| `TM_Collision` | Above 100 | `T_Collision`; vẫn hiện trong Scene view, tự ẩn khi Play |

### Quy tắc vẽ

- Vẽ **sàn cả bên dưới tường**: Rule Tile sàn chỉ vát góc ở những cạnh giáp khoảng trống.
- Đường đi (`Path`) nên **rộng ít nhất 2 ô** để góc bo tròn hiển thị đúng.
- Tường cao 3 ô; hàng dưới cùng tự đổi thành chân tường.
- Vật thể (cột, cửa, biển báo) có pivot ở đáy và *Sort Point = Pivot*. Renderer2D đã bật sắp xếp theo trục Y, nên nhân vật đi phía sau vật thể sẽ bị che đúng — với điều kiện Player và vật thể **cùng sorting layer `Objects`, cùng order 0** (sắp xếp Y chỉ có tác dụng trong cùng layer + order).
- Vật thể phẳng trên sàn (công tắc, nút, chông đã hạ) đặt ở `Ground` order 5 để luôn nằm dưới chân nhân vật. `TM_Walls` ở `Objects` order −10 nên tường luôn nằm sau; thứ gì cần che nhân vật thì vẽ vào `TM_Above`.

---

## 9. Credits / License

- Tileset Ruins trong `Art/Tilesets/Ruins/` và ảnh trong `Docs/Reference/` lấy từ **Undertale (© Toby Fox)**, chỉ dùng làm art tạm cho **đồ án học tập, không phát hành công khai hay thương mại**.
