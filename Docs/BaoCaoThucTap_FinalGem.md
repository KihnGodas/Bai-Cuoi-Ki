# BÁO CÁO THỰC TẬP CHUYÊN SÂU

**Đề tài: "Nghiên cứu thể loại game nhập vai theo lượt kết hợp giải đố và phát triển trò chơi Final Gem"**

Giảng viên hướng dẫn: [Giảng viên hướng dẫn]

Sinh viên thực hiện: [Họ và tên] - [MSSV]

Lớp: [Lớp]

Hà Nội - 2026

<!-- break -->

## LỜI CẢM ƠN

Lời đầu tiên, em xin bày tỏ lòng biết ơn chân thành và sâu sắc nhất đến Ban lãnh đạo cùng toàn thể quý thầy cô tại Học viện Công nghệ Bưu chính Viễn thông. Trong suốt thời gian học tập và thực hiện đồ án, em đã được tạo mọi điều kiện thuận lợi nhất để tiếp cận với môi trường làm việc thực tế, chuyên nghiệp và năng động, giúp em rút ngắn khoảng cách giữa lý thuyết học đường và thực tiễn sản xuất phần mềm.

Đặc biệt, em xin gửi lời cảm ơn trân trọng nhất tới [Giảng viên hướng dẫn]. Thầy/cô không chỉ là người định hướng mà còn là người trực tiếp chỉ bảo, tận tình giúp đỡ em trong suốt quá trình nghiên cứu thể loại game, xây dựng ý tưởng, thiết kế tài liệu GDD và phát triển kỹ thuật cho dự án Final Gem. Những kiến thức chuyên sâu mà thầy/cô chia sẻ về quy trình vận hành game, cách tối ưu hóa trải nghiệm người dùng (UX) hay các nguyên tắc thiết kế gameplay là những hành trang vô giá, giúp em có cái nhìn thực tế và sắc bén hơn về ngành công nghiệp game đầy tiềm năng.

Bên cạnh đó, em cũng xin cảm ơn các thầy cô khoa Đa phương tiện - Học viện Công nghệ Bưu chính Viễn thông đã trang bị cho em nền tảng kiến thức vững chắc để em có thể hoàn thành tốt môn học Thực tập Chuyên sâu này.

Cuối cùng, mặc dù đã có nhiều cố gắng nhưng dự án và báo cáo khó tránh khỏi những thiếu sót, em rất mong nhận được những ý kiến đóng góp quý báu từ quý thầy cô và nhà trường để sản phẩm Final Gem ngày càng hoàn thiện hơn.

Em xin chân thành cảm ơn!

Hà Nội, tháng 12 năm 2026

Sinh viên thực hiện

[Họ và tên]

<!-- break -->

## MỤC LỤC

*(Trong file Word, mục lục được tạo tự động: bấm chuột phải vào mục lục → Update Field để cập nhật số trang)*

<!-- break -->

## DANH MỤC HÌNH ẢNH - BẢNG BIỂU

Hình 2.1. Sơ đồ vòng lặp cốt lõi (Core Loop) của Final Gem

Hình 2.2. Biểu đồ tuần tự 1: Chạy Game

Hình 2.3. Biểu đồ tuần tự 2: Trình tự chiến đấu và kết thúc trận đánh

Hình 3.1. Cấu trúc thư mục dự án Final Gem

Hình 3.2. Giao diện Boot / Main Menu

Hình 3.3. Giao diện Overworld (khu vực Ruins)

Hình 3.4. Giao diện chiến đấu theo lượt (Battle UI)

Hình 3.5. Minigame canh nhịp tấn công (Fight Minigame)

Hình 3.6. Pha phòng thủ - Trái tim Đỏ né đạn trong khung chiến đấu

Hình 3.7. Hộp thoại hội thoại (Dialogue Box) và Menu Làm bạn (ACT)

Hình 3.8. Giao diện Tool dựng level tự động (Tools ▸ Final Gem)

Hình 3.9. Sprite nhân vật và các quái vật chính

Hình 3.10. Tileset Ruins và Tile Palette

Hình 3.11. Trận Boss L10 - Kẻ Canh Giữ Đống Tro Tàn

Hình 3.12. Màn hình "Hết demo" (Demo_End)

Bảng 2.1. Công thức chỉ số nhân vật

Bảng 2.2. Bảng EXP và đường cong cấp độ nhân vật

Bảng 2.3. Bảng theo dõi 10 level khu vực Ruins

Bảng 3.1. Các gói thư viện sử dụng trong dự án

Bảng 3.2. Các hệ thống chính trong kiến trúc dự án

Bảng 3.3. Quy chuẩn Sorting Layer

Bảng 3.4. Danh mục hiệu ứng âm thanh theo sự kiện

Bảng 3.5. Tổng hợp kết quả kiểm thử và đóng gói

<!-- break -->

## DANH MỤC CÁC THUẬT NGỮ VÀ TỪ VIẾT TẮT

| Thuật ngữ / Từ viết tắt | Định nghĩa |
|---|---|
| GDD | Tài liệu thiết kế game (Game Design Document) dùng để định hướng dự án. |
| RPG | Thể loại game nhập vai (Role-Playing Game). |
| Turn-based | Lối chơi theo lượt: các bên lần lượt thực hiện hành động. |
| Bullet-hell | Thể loại né đạn dày đặc trên màn hình. |
| Mercy | Cơ chế tha mạng / làm bạn với NPC thay vì tiêu diệt. |
| Overworld | Màn chơi khám phá bên ngoài màn hình chiến đấu. |
| NPC | Nhân vật do máy điều khiển (Non-Player Character). |
| HP / AT / DF | Máu tối đa / Tấn công / Phòng thủ của nhân vật. |
| EXP / LV | Điểm kinh nghiệm / Cấp độ nhân vật. |
| GDD, SO | ScriptableObject - loại asset của Unity dùng lưu dữ liệu (kẻ địch, vật phẩm, đòn đánh...). |
| URP | Universal Render Pipeline của Unity. |
| PPU | Pixel Per Unit - số pixel tương ứng 1 đơn vị trong game. |
| FPS | Số khung hình trên giây (Frames Per Second). |
| UI / UX | Giao diện người dùng / Trải nghiệm người dùng. |
| JSON | Định dạng dữ liệu dùng lưu file save của game. |
| SFX / BGM | Hiệu ứng âm thanh / Nhạc nền. |
| i-frame | Khoảng thời gian bất tử tạm thời sau khi trúng đạn. |
| Core Loop | Vòng lặp cốt lõi: hành động → nhận thưởng → tiến trình. |
| Save Point | Điểm lưu game (đống lửa trại trong Final Gem). |
| ActionMemory | Hệ thống ghi nhớ hành vi tiêu diệt / làm bạn của người chơi. |
| Tilemap / Rule Tile | Hệ thống lưới ô của Unity dùng dựng bản đồ pixel. |
| Pixel Art | Phong cách đồ hoạ điểm ảnh. |
| Demo | Bản chơi thử giới hạn phạm vi (Final Gem: khu vực Ruins, Level 1-10). |
| State Machine | Máy trạng thái dùng điều phối luồng chiến đấu. |

<!-- break -->

## LỜI MỞ ĐẦU

Trong kỷ nguyên số hiện nay, ngành công nghiệp trò chơi điện tử đang chứng kiến sự phát triển mạnh mẽ và không ngừng chuyển dịch. Từ những trò chơi giải trí đơn thuần, thị trường dần hướng tới những sản phẩm có chiều sâu hơn, đòi hỏi sự kết hợp tinh tế giữa thao tác đơn giản và tư duy chiến thuật. Đặc biệt, sự vươn lên của các tựa game độc lập (indie game) đã mở ra những hướng đi mới, thu hút đông đảo người chơi nhờ việc cân bằng hoàn hảo giữa tính dễ tiếp cận và khả năng giữ chân người dùng thông qua các hệ thống tường thuật và lựa chọn có hệ quả.

Nhận thức được tiềm năng to lớn này và mong muốn áp dụng những kiến thức chuyên môn chuyên sâu của ngành Công nghệ Đa phương tiện vào thực tiễn, em đã quyết định lựa chọn nghiên cứu thể loại game nhập vai theo lượt kết hợp giải đố và phát triển dự án game mang tên "Final Gem" cho kỳ Thực tập chuyên sâu. Về cốt lõi, "Final Gem" là một tựa game RPG theo lượt kết hợp giải đố, đồ hoạ pixel 8-bit, nơi người chơi đồng hành cùng một cô bé lạc vào thế giới kỳ ảo và trên hành trình tìm đường trở về, người chơi phải lựa chọn làm bạn hoặc tiêu diệt các sinh vật mình gặp - và game sẽ ghi nhớ điều đó.

Dự án tập trung vào việc phân tích tâm lý người chơi, xây dựng tài liệu thiết kế trò chơi (GDD), và hiện thực hóa logic hệ thống bằng ngôn ngữ C# trên nền tảng game engine Unity. Quá trình triển khai dự án cũng là cơ hội để em thực hành quy trình làm game thực tế: từ việc xử lý, tối ưu hóa và tích hợp các tài nguyên đồ hoạ pixel vào không gian 2D, cho đến việc thiết kế hệ thống chiến đấu, các cơ chế giải đố và tinh chỉnh trải nghiệm người dùng (UX).

Báo cáo này được trình bày nhằm tổng kết lại toàn bộ quá trình nghiên cứu, phân tích, thiết kế và xây dựng dự án. Nội dung báo cáo được chia thành 4 chương chính:

- Chương I: Tổng quan lý thuyết - Trình bày về xu hướng dòng game RPG kết hợp Puzzle, cơ sở tâm lý học và các công nghệ sử dụng.
- Chương II: Phân tích và thiết kế hệ thống - Chi tiết hóa tài liệu GDD, các cơ chế gameplay cốt lõi và kiến trúc hệ thống.
- Chương III: Xây dựng dự án Final Gem - Mô tả quá trình chuẩn bị môi trường, xây dựng giao diện và xử lý logic thực tế.
- Chương IV: Kết luận - Tóm tắt thành tựu, bài học kinh nghiệm và hướng phát triển tương lai.

Mặc dù đã nỗ lực hết sức trong quá trình làm việc và tổng hợp báo cáo, nhưng do giới hạn về thời gian và kinh nghiệm thực tiễn, dự án chắc chắn không tránh khỏi những thiếu sót. Em rất mong nhận được sự góp ý và chỉ bảo từ quý thầy cô và nhà trường để sản phẩm ngày càng hoàn thiện hơn, đồng thời làm hành trang quý báu cho con đường phát triển nghề nghiệp sau này.

<!-- break -->

# CHƯƠNG I: TỔNG QUAN LÝ THUYẾT

## 1.1. Tổng quan về game

### 1.1.1. Giới thiệu về Game

Về bản chất, trò chơi điện tử là một hệ thống phần mềm tương tác, nơi người dùng trực tiếp tác động vào các đối tượng kỹ thuật số trên màn hình để đạt được mục tiêu giải trí hoặc mô phỏng. Thông qua các thiết bị ngoại vi như chuột, bàn phím hay tay cầm, người chơi thực hiện các thao tác điều khiển trong một môi trường được xây dựng kịch bản sẵn. Đây là sản phẩm của sự giao thoa giữa kỹ thuật lập trình, mỹ thuật đồ hoạ, thiết kế âm thanh và nghệ thuật sắp đặt trải nghiệm người dùng; dự án game "Final Gem" là một minh chứng cụ thể cho sự kết hợp này.

### 1.1.2. Lịch sử và sự phát triển của thể loại RPG kết hợp Puzzle

Dòng game nhập vai (RPG) có nguồn gốc từ các trò chơi nhập vai trên bàn giấy (tabletop) như *Dungeons & Dragons*, nơi người chơi hóa thân vào nhân vật, đối mặt kẻ địch theo lượt và phát triển nhân vật thông qua chỉ số và kinh nghiệm. Khi chuyển lên nền tảng máy tính và console, RPG dần định hình hai nhánh lớn: CRPG (phương Tây, chú trọng lựa chọn và hệ thống) và JRPG (Nhật Bản, chú trọng cốt truyện, nhân vật và trận đấu theo lượt). Các tựa game kinh điển như *Final Fantasy*, *Dragon Quest*, *Pokémon* đã phổ cập cơ chế "đánh theo lượt - chọn lệnh - chịu đòn" tới đại chúng.

Song song với RPG, dòng game giải đố (Puzzle) phát triển từ những bài toán logic và trò chơi trí tuệ kinh điển, dần hòa quyện với yếu tố phiêu lưu trong các tựa game như *The Legend of Zelda* - nơi câu đố được đặt trong không gian khám phá, đẩy đá, mở cửa, thắp đuốc. Từ năm 2015, *Undertale* của Toby Fox đã tạo nên một bước ngoặt lớn khi kết hợp RPG theo lượt với phần phòng thủ né đạn (bullet-hell) và cơ chế "tha mạng" (mercy), biến hệ thống chiến đấu thành một phương tiện kể chuyện đạo đức. Sự thành công của *Undertale* mở ra làn sóng game indie theo mô hình này, đồng thời chứng minh rằng một sản phẩm nhỏ, đồ hoạ pixel 8-bit vẫn có thể tạo được chiều sâu trải nghiệm nếu cơ chế được thiết kế khéo léo.

Nắm bắt tiến trình này, dự án "Final Gem" được phát triển nhằm mang đến một trải nghiệm nhập vai có chiều sâu: kết hợp tư duy logic không gian (Spatial Thinking) của thể loại giải đố với cơ chế chiến đấu theo lượt, né đạn và lựa chọn đạo đức, tạo ra thử thách chiến thuật hấp dẫn thay vì chỉ dừng lại ở các thao tác chạm cơ bản.

### 1.1.3. Cơ sở tâm lý học của dòng game RPG giải đố

Sự phổ biến rộng rãi của thể loại RPG kết hợp Puzzle là kết quả của sự hội tụ chặt chẽ giữa tâm lý học hành vi, đặc điểm nhân khẩu học và các chiến lược thiết kế trải nghiệm.

**Động lực tâm lý và hiệu ứng giải toả:** Game giải đố đánh trúng tâm lý bẩm sinh của con người là tìm kiếm sự trật tự từ những thứ hỗn loạn. Việc giải quyết thành công các câu đố mang lại cảm giác "thành tựu vi mô" (Productive Time-killing), giúp người chơi lấp đầy thời gian rảnh rỗi một cách hữu ích. Bên cạnh đó, sự kết hợp của hiệu ứng âm thanh thoả mãn và hình ảnh mượt mà giúp não bộ giải phóng Dopamine, đưa người chơi vào trạng thái tập trung sâu (Flow State) và giải toả căng thẳng hiệu quả.

**Tự sự tương tác và hệ quả lựa chọn:** RPG khai thác nhu cầu tự sự của con người bằng cách trao quyền lựa chọn cho người chơi. Khi game "ghi nhớ" hành vi (làm bạn hay tiêu diệt NPC), mỗi quyết định trở nên có trọng lượng, tạo cảm giác trách nhiệm và khiến người chơi gắn kết với thế giới trong game hơn. Đây chính là cơ chế tâm lý mà Final Gem hướng tới với hệ thống ActionMemory.

**Đặc điểm nhân khẩu học và tính phổ quát:** Lối chơi RPG giải đố thường dựa trên biểu tượng, màu sắc và hình khối, giúp xoá bỏ rào cản ngôn ngữ và dễ dàng lan toả trên quy mô toàn cầu. Thể loại này đặc biệt thu hút người chơi yêu thích tường thuật sâu sắc và các game pixel hoài niệm, đồng thời vẫn duy trì sức hút với nhóm người dùng trẻ nhờ phong cách đồ hoạ 8-bit.

**Mô hình kinh doanh:** Các game indie pixel-art thường được phân phối qua các nền tảng như Steam với mô hình mua một lần (premium) hoặc bản demo miễn phí, tối ưu hoá chi phí phát triển nhỏ nhờ đội ngũ gọn nhẹ. Final Gem ở giai đoạn hiện tại là một demo học tập trên nền tảng PC, hướng tới việc hoàn thiện trải nghiệm trước khi tính đến các mô hình phát hành tiếp theo.

Được định hình dựa trên những xu hướng này, dự án "Final Gem" tập trung xây dựng lối chơi nhập vai không rào cản ngôn ngữ, tích hợp hệ thống chiến đấu theo lượt, hệ thống vật phẩm và các cơ chế giải đố đa dạng cùng hiệu ứng hình ảnh rực rỡ. Trò chơi hướng tới việc đáp ứng nhu cầu giải trí, xả stress và rèn luyện tư duy cho một tập khách hàng đại chúng rộng lớn, đồng thời xây dựng một mô hình vận hành tiềm năng.

## 1.2. Ngôn ngữ lập trình C#

### 1.2.1. Tổng quan về ngôn ngữ C#

C# là một ngôn ngữ lập trình hướng đối tượng hiện đại, được phát triển bởi Microsoft trên nền tảng .NET. C# thừa hưởng nhiều ưu điểm từ các ngôn ngữ như C++ và Java, với cú pháp rõ ràng, chặt chẽ và thân thiện với lập trình viên. Nhờ khả năng dễ học, đa dạng thư viện hỗ trợ và tính năng mạnh mẽ, C# trở thành lựa chọn hàng đầu trong nhiều lĩnh vực, đặc biệt là phát triển game với Unity.

### 1.2.2. Ứng dụng của C# trong phát triển game Unity

C# được Unity sử dụng làm ngôn ngữ lập trình chính để xử lý logic game, xây dựng hệ thống điều khiển và tương tác giữa các thành phần trong trò chơi. Lập trình viên có thể viết script C# để quản lý hành vi của đối tượng, xử lý va chạm, điều khiển chuyển động, phản hồi sự kiện và tạo ra các hiệu ứng phức tạp. Các script C# thường kế thừa từ lớp `MonoBehaviour` để tận dụng các phương thức vòng đời (`Start`, `Update`, `FixedUpdate`...) cũng như truy cập tài nguyên và dòng sự kiện của engine. Trong Final Gem, toàn bộ logic gameplay - từ di chuyển, chiến đấu, giải đố đến lưu trữ - đều được hiện thực bằng C#.

## 1.3. Game Engine Unity

### 1.3.1. Giới thiệu về Unity

Unity là một nền tảng phát triển game đa nền tảng (cross-platform game engine) nổi tiếng do Unity Technologies phát triển. Unity hỗ trợ cả 2D và 3D, cho phép lập trình viên xây dựng các sản phẩm game, mô phỏng, thực tế ảo cho nhiều hệ điều hành như Windows, macOS, Android, iOS và các hệ máy chơi game. Dự án Final Gem sử dụng Unity phiên bản 6000.3.11f1 (Unity 6) cùng gói URP 2D Renderer, hướng tới nền tảng PC (Windows).

### 1.3.2. Đặc điểm nổi bật của Unity

- **Đa nền tảng:** Build và triển khai sản phẩm lên nhiều thiết bị chỉ với một mã nguồn chung.
- **Hỗ trợ nhiều loại tài nguyên:** Import dễ dàng hình ảnh, mô hình 3D, âm thanh, video, vật liệu...
- **Giao diện trực quan:** Hệ thống Scene Editor giúp thao tác kéo, thả, sắp xếp, điều chỉnh các đối tượng thuận tiện.
- **Thế mạnh về cộng đồng và Asset Store:** Kho tài nguyên phong phú hỗ trợ tối đa cho phát triển nhanh và tiết kiệm thời gian.
- **Đồng bộ với ngôn ngữ C#:** Cung cấp môi trường lập trình bằng C# giúp tận dụng tối đa sức mạnh của hướng đối tượng.
- **Hệ sinh thái 2D hoàn chỉnh:** Tilemap, Sprite Editor, Aseprite Importer, Input System... phù hợp với game pixel art.

### 1.3.3. URP 2D và Pixel Perfect Camera

Với các dự án pixel art, việc giữ cho điểm ảnh sắc nét là yêu cầu sống còn. Unity cung cấp URP 2D Renderer kết hợp component Pixel Perfect Camera, cho phép thiết lập độ phân giải tham chiếu và PPU (Pixel Per Unit) để mỗi pixel của sprite ánh xạ chính xác lên pixel màn hình, tránh hiện tượng nhoè hoặc lệch điểm ảnh khi camera di chuyển. Final Gem sử dụng độ phân giải tham chiếu 320×240 với PPU 20 (1 ô tile = 20 px = 1 unit), nhờ đó màn hình hiển thị trọn vẹn 16×12 ô tile và toàn bộ đồ hoạ giữ được độ sắc nét đặc trưng của phong cách 8-bit.

### Tiểu kết chương I

Chương I đã cung cấp cái nhìn tổng quan về bối cảnh phát triển của trò chơi nhập vai kết hợp giải đố trên nền tảng PC. Dòng game này đã chuyển mình từ các trò chơi RPG theo lượt cổ điển sang sự kết hợp với cơ chế né đạn, giải đố và tường thuật lựa chọn, hiện đang định hình thành những trải nghiệm indie giàu chiều sâu với đồ hoạ pixel 8-bit và mô hình phát hành gọn nhẹ. Thành công của thể loại này bắt nguồn từ việc đánh trúng tâm lý tò mò, nhu cầu tự sự, cảm giác thành tựu và khả năng tiếp cận người dùng phổ quát. Dự án "Final Gem" được xây dựng dựa trên sự phân tích này, hướng đến việc tạo ra một trải nghiệm nhập vai có chiều sâu bằng cách kết hợp tư duy không gian với cơ chế chiến đấu động và hệ thống ghi nhớ hành động. Về mặt công nghệ, dự án sử dụng Unity Engine, URP 2D và ngôn ngữ lập trình C# để đảm bảo hiệu suất và khả năng mở rộng trên nhiều nền tảng.

<!-- break -->

# CHƯƠNG II: PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG

## 2.1. Tổng quan GDD

### 2.1.1. Gameplay - Mô tả chung

- **Thể loại:** RPG theo lượt (turn-based), giải đố, đồ hoạ pixel 8-bit.
- **Nền tảng:** PC (Windows).
- **Đối tượng:** Người yêu thích RPG cổ điển, game đồ hoạ pixel 8-bit và các trải nghiệm tường thuật có lựa chọn.

**Core Gameplay:** Người chơi điều khiển một cô bé lạc vào thế giới kỳ ảo, khám phá các khu vực, giải đố và thu thập vật phẩm. Khi bị NPC chặn đường, trò chơi chuyển sang màn hình chiến đấu theo lượt: người chơi lựa chọn TẤN CÔNG (minigame canh nhịp) hoặc LÀM BẠN (đối thoại tăng thiện cảm), sau đó luôn phải chịu lượt phản công của NPC bằng việc điều khiển Trái tim Đỏ né đạn trong khung vuông. Kết quả: tiêu diệt NPC (nhận EXP + Vàng) hoặc làm bạn (chỉ nhận Vàng).

**Core Loop:**

- **Action:** Người chơi khám phá bản đồ, giải đố và thực hiện lựa chọn Tấn công / Làm bạn trong chiến đấu.
- **Reward:** Người chơi nhận Vàng, EXP, vật phẩm, mở khoá đường đi và cốt truyện.
- **Progress:** Nhân vật lên cấp (nhánh Sát sinh), thu thập trang bị, mở khóa kỹ năng mới (Lưu game, Hộp đồ, LÀM BẠN) và tiến sâu qua 10 level của khu vực Ruins.

```
        ┌─────────────────────────────────────────────────┐
        ▼                                                 │
   KHÁM PHÁ ──► CHẠM TRÁN ──► LỰA CHỌN ──────► PHÒNG THỦ ─► KẾT QUẢ
   (đi lại,     (NPC chặn     ├ TẤN CÔNG: canh nhịp  (né đạn Trái  ├ Tiêu diệt: EXP + Vàng
    giải đố,     đường,       │  thanh trượt         tim Đỏ trong  └ Làm bạn:   chỉ Vàng
    nhặt đồ,     chuyển       └ LÀM BẠN: chọn ACT    khung vuông)
    nói chuyện)  sang battle)    tăng thiện cảm)
```

Vòng lặp lớn giữa các màn: KHÁM PHÁ → GIẢI ĐỐ → BATTLE → THƯỞNG (EXP / Vàng / item / trang bị) → màn tiếp theo, chốt nhịp bằng đống lửa (hồi HP + lưu save); hết L10 (boss) → "Hết demo".

*Hình 2.1. Sơ đồ vòng lặp cốt lõi (Core Loop) của Final Gem*

### 2.1.2. Các thực thể chính trong Game

- **Nhân vật chính (Player):** Cô bé di chuyển 4 hướng trên bản đồ. Trạng thái: `Exploration` (tự do đi lại) → `InDialogue` (bị khoá input khi hội thoại) → `InBattle` (chuyển sang scene chiến đấu) → `GameOver` (khi HP về 0).
- **NPC / Kẻ địch (Enemy):** Các sinh vật kỳ ảo chặn đường. Có 2 trạng thái hòa giải: hiếu chiến hoặc có thể làm bạn. Chỉ số (HP, AT, DF, EXP, Vàng) và danh sách các lựa chọn ACT được định nghĩa trong `EnemyData` (ScriptableObject). Một số NPC có tính cách riêng (đoàn tàu... chi tiết trạng thái thay đổi theo lượt).
- **Trái tim Đỏ (Soul):** Thực thể do người chơi điều khiển trong pha phòng thủ, di chuyển tự do 4 hướng trong khung chiến đấu. Có các biến thể mở khoá dần ở các khu vực sau: Trái tim Xanh dương (trọng lực), Xanh lá (khiên 4 hướng), Vàng (bắn trả).
- **Đạn (Bullet):** Các chướng ngại vật trong khung chiến đấu. Đạn **trắng** phải né; đạn **xanh lam** chỉ gây sát thương khi Trái tim đang di chuyển.
- **Đống lửa trại (Save Point):** Hồi đầy HP và lưu game.
- **Rương (Chest):** Chứa vật phẩm, trang bị, vàng.
- **Các đối tượng giải đố:** khối đá đẩy được, công tắc sàn, cửa đá / hàng chông, nút Reset, sàn nứt, ô vực, trụ đèn, bệ phù điêu, đuốc.

### 2.1.3. Game Mechanics

#### 2.1.3.1. Di chuyển và Tương tác trên bản đồ (Overworld)

Người chơi di chuyển nhân vật 4 hướng bằng phím mũi tên hoặc WASD. Nhấn **Z** để tương tác (đọc bảng chỉ dẫn, nói chuyện, mở rương, thắp đuốc), **X** để huỷ, **C** mở menu túi đồ / trạng thái, **Esc** tạm dừng. Nhân vật va chạm với Tilemap thông qua `TilemapCollider2D` kết hợp `CompositeCollider2D`, đảm bảo chuyển động mượt mà trên lưới ô. Camera đi theo nhân vật (`CameraFollow`) nhưng bị giới hạn trong biên của từng phòng. Khi chuyển phòng hoặc chuyển scene, màn hình fade đen và input người chơi bị khoá cho đến khi quá trình tải hoàn tất.

#### 2.1.3.2. Cơ chế Chạm trán và Chuyển cảnh chiến đấu

Khi người chơi bước vào vùng kích hoạt (`EncounterTrigger`) hoặc tương tác với NPC chặn đường, trò chơi phát hiệu ứng chạm trán (nháy màn hình) rồi tải scene `Battle`. `BattleContext` (trạng thái tĩnh xuyên scene) lưu lại scene và vị trí người chơi trước khi vào trận, nhờ đó sau khi trận đấu kết thúc, người chơi quay về đúng chỗ cũ trong overworld.

#### 2.1.3.3. Cơ chế Chiến đấu theo lượt (FIGHT / ACT / ITEM / MERCY)

`BattleManager` vận hành theo máy trạng thái: `Intro` → `PlayerMenu` (4 lựa chọn) → `EnemyTurn` (phòng thủ) → `CheckResult` → lặp lại cho đến khi kết thúc. Hệ thống hỗ trợ 1 hoặc 2 kẻ địch cùng lúc (cần cho Level 6).

- **FIGHT (Tấn công):** Mở minigame canh nhịp.
- **ACT (Làm bạn):** Mở menu hành động / câu thoại; mỗi lựa chọn đúng tăng "mercy meter".
- **ITEM (Vật phẩm):** Dùng vật phẩm hồi máu từ túi đồ.
- **MERCY (Tha):** Khả dụng khi mercy đủ; tên NPC đổi màu vàng khi có thể tha.

#### 2.1.3.4. Minigame canh nhịp tấn công

Khi chọn FIGHT, một thanh trượt chạy ngang màn hình xuất hiện. Người chơi nhấn **Z** để dừng thanh; vị trí dừng càng gần tâm thì hệ số sát thương càng cao. Sát thương cuối cùng được tính dựa trên chỉ số AT của người chơi và DF của kẻ địch, kèm hiệu ứng rung màn hình và hiển thị số damage.

#### 2.1.3.5. Cơ chế Phòng thủ - Trái tim Đỏ và né đạn

Sau lượt tấn công của người chơi, NPC luôn phản công. Khung chiến đấu (bullet board) có thể thay đổi kích thước; người chơi điều khiển Trái tim Đỏ di chuyển 4 hướng để né các pattern đạn do `AttackPattern` (ScriptableObject) sinh ra:

- Đạn rơi thẳng từ trên xuống, bay hình sin, bay ngang, vòng tròn co lại, sóng quét ngang / dọc.
- Đạn **trắng**: phải né.
- Đạn **xanh lam**: chỉ gây sát thương khi trái tim **đang di chuyển** (người chơi phải đứng yên để an toàn).
- Trái tim có i-frame ngắn sau khi trúng đạn để tránh mất máu liên tục.
- Pattern kết thúc sau N giây → quay lại lượt người chơi.

#### 2.1.3.6. Cơ chế Làm bạn và Tha (Mercy)

Trong menu ACT, mỗi NPC có danh sách hành động / câu thoại riêng. Lựa chọn đúng (hoặc chuỗi đúng thứ tự, ví dụ Hiệp Sĩ Mù cần "Bước nhẹ nhàng" 3 lượt liên tiếp) sẽ tăng mercy meter. Khi mercy đạt ngưỡng, người chơi có thể chọn MERCY để tha mạng. Một số tình huống phức tạp hơn: ở Level 6, NPC còn lại sẽ hoảng loạn nếu đồng đội bị tiêu diệt (bộ đạn đổi sang "panic"); ở Level 10, chuỗi đúng 6 lượt liên tiếp mới hoá giải được Boss.

#### 2.1.3.7. Điều kiện Thắng/Thua

- **Thắng:** Kẻ địch bị hạ gục (HP = 0) hoặc được tha (mercy đủ). Người chơi nhận EXP + Vàng (nếu tiêu diệt) hoặc chỉ Vàng (nếu làm bạn), kiểm tra lên cấp, rồi trở về overworld.
- **Thua:** Khi HP người chơi về 0 → màn hình Game Over → lựa chọn tiếp tục từ Save Point gần nhất hoặc về menu chính. Với Level 2 (tutorial), game được thiết kế để **không thể thua**: đạn chỉ gây 1 sát thương và tự trượt khi HP dưới 5.

### 2.1.4. Yếu tố cản trở và Thiết kế màn chơi

Hệ thống Level Design sử dụng các yếu tố cản trở (Blockers) để gia tăng độ khó cho màn chơi:

#### 2.1.4.1. Khối đá có thể đẩy (Pushable Block)

Khối đá được đẩy theo ô lưới khi người chơi đi vào (mất khoảng 0,2 giây), không thể đi xuyên tường, khối khác hoặc cửa đóng. Khối có viền sáng để phân biệt với tường cố định. Nếu đẩy khối kẹt vào góc tường, người chơi phải dẫm nút **Reset** ở đầu phòng để khối quay về vị trí ban đầu.

#### 2.1.4.2. Sàn gạch nứt (Cracked Floor)

Người chơi bước lần 1 → sàn nứt; bước lần 2 → sàn sập, người rơi xuống tầng dưới. Việc rơi không gây mất máu mà đưa người chơi về khu vực an toàn bên dưới (có cầu thang quay lại), khuyến khích tâm lý "thử và sai".

#### 2.1.4.3. Ô vực (Pit)

Người chơi không đi qua được ô vực. Người chơi có thể đẩy khối đá xuống vực để lấp thành cầu (Level 7).

#### 2.1.4.4. Vùng tối và Ngọn đuốc (Dark Zone)

Sử dụng Light 2D của URP: trong vùng tối, Global Light giảm độ sáng, chỉ còn vùng sáng quanh người chơi. Người chơi lấy đuốc từ đống lửa trại; đuốc cháy 20 giây (nhấp nháy mạnh 3 giây cuối) buộc phải quay lại đống lửa nếu đi quá xa. Các trụ đèn (Lamp Pillar) được thắp bằng đuốc và lưu trạng thái bằng flag.

#### 2.1.4.5. Cửa phong ấn và Bệ phù điêu (Relic Pedestal)

Bệ phù điêu có 3 hốc; người chơi xoay vòng các mảnh phù điêu đang mang và đặt đúng thứ tự Mặt Trời → Mặt Trăng → Ngôi Sao để phát tín hiệu mở cổng Boss. Các tín hiệu (công tắc, trụ đèn, bệ phù điêu) được nối với cửa / hàng chông qua cơ chế `SignalSource` → danh sách `Targets`, và trạng thái được lưu bằng `flagId` nên giữ nguyên sau khi save/load.

### 2.1.5. Hệ thống RPG (Chỉ số, Trang bị, Túi đồ, Lưu trữ)

**Bảng 2.1. Công thức chỉ số nhân vật**

| Chỉ số | Công thức | Ghi chú |
|---|---|---|
| HP tối đa | HP = 16 + 4 × LV | LV tối đa có 99 HP |
| Tấn công (AT) | AT = 8 + 2 × LV | Cộng thêm từ vũ khí |
| Phòng thủ (DF) | DF = 1 + ⌊(LV − 1) / 4⌋ | Cộng thêm từ giáp |
| Sát thương mỗi đạn | max(1, ATK − DF / 5) | Baseline cân bằng trước playtest |

**Bảng 2.2. Bảng EXP và đường cong cấp độ nhân vật**

| LV | Tổng EXP | EXP cần thêm | HP tối đa |
|---|---|---|---|
| 1 | 0 | 10 | 20 |
| 2 | 10 | 20 | 24 |
| 3 | 30 | 40 | 28 |
| 4 | 70 | 50 | 32 |
| 5 - 8 | 120 - 500 | 80 - 300 | 36 - 48 |
| 9 - 12 | 800 - 2500 | 400 - 1500 | 52 - 64 |
| 13 - 16 | 3500 - 10000 | 1500 - 5000 | 68 - 80 |
| 17 - 20 | 15000 - 99999 | 10000 - 49999 | 84 - 99 |

Trong demo Ruins, tổng EXP tối đa ≈ 5 + 10 + 22 + 35 + 80 = **152** → nhân vật đạt khoảng **LV 4-5** nếu đi nhánh Sát sinh.

- **Inventory:** Túi đồ giới hạn số ô; dùng item trong battle (ITEM) và ngoài overworld (menu C).
- **Equipment:** Vũ khí (Dao Đồ Chơi +3 AT), giáp (Dải Ruy Băng Cũ +2 DF).
- **Item hồi máu:** Kẹo Đá (+10 HP), Bánh Quy Cổ Đại (hồi đầy), Trái Tim Pha Lê Nhỏ (+20 HP).
- **SaveSystem:** Lưu JSON vào `Application.persistentDataPath` tại các đống lửa trại: chỉ số, túi đồ, level hiện tại, các NPC đã xử lý và trạng thái câu đố đã giải.
- **ActionMemory:** Ghi lại hành vi tiêu diệt / làm bạn theo ID NPC. Các encounter ở Ruins có cờ `countsTowardMemory = false`; sau khi qua cổng Level 10 thì bật vĩnh viễn.

### 2.1.6. Art Style

Định hướng nghệ thuật của dự án "Final Gem" được xây dựng nhằm tối ưu hoá trải nghiệm thị giác cho thể loại game RPG giải đố, tập trung vào sự rõ ràng, bắt mắt và mang lại cảm giác hoài niệm cho người chơi. Các yếu tố đồ hoạ và hoạt ảnh được thiết kế với các tiêu chuẩn cụ thể như sau:

- **Tông màu và Bảng màu:** Dải màu tươi sáng, tương phản cao, giới hạn theo phong cách bảng màu 8-bit để người chơi dễ dàng phân biệt các đối tượng trong môi trường dày đặc thông tin.
- **Hình khối và Chất liệu:** Sprite nhân vật và quái vật được thiết kế bo tròn, thân thiện; tileset tàn tích Ruins với đá xám, lá vàng và hoa dại tạo không gian u ám nhưng ấm cúng quanh đống lửa trại.
- **Góc máy:** Camera góc nhìn từ trên xuống (top-down) quen thuộc với RPG 2D, đảm bảo người chơi bao quát được phòng chơi, các vật cản và khu vực giải đố mà không bị che khuất tầm nhìn.
- **Độ phân giải:** Pixel Perfect Camera với 320×240 tham chiếu, PPU 20, Filter Mode Point để giữ độ sắc nét của từng điểm ảnh.
- **Font chữ:** Font pixel KVN-97 hỗ trợ đầy đủ chữ tiếng Việt có dấu, hiển thị qua TextMeshPro.

### 2.1.7. Level Design

Mục tiêu cốt lõi của phần thiết kế màn chơi là xây dựng một lộ trình trải nghiệm có tính gắn kết cao, đảm bảo người chơi luôn cảm thấy bị thử thách nhưng không bị nản lòng. Hệ thống màn chơi được xây dựng dựa trên ba nguyên tắc chính:

- **Học hỏi (Onboarding):** Giới thiệu các cơ chế và vật phẩm mới theo từng màn (L1 - điều khiển, L2 - chiến đấu, L3 - đẩy khối, L4 - ACT, L5 - bóng tối, L6 - 2 địch, L7 - sàn nứt, L8 - đạn xanh, L9 - tổng hợp, L10 - boss).
- **Nhịp độ (Pacing):** Đan xen giữa các màn chơi thử thách (chiến đấu, boss) và các màn chơi "thư giãn" (giải đố khám phá) để duy trì tâm lý thoải mái cho người chơi.
- **Độ khó luỹ tiến (Progression):** Tăng dần độ phức tạp thông qua việc kết hợp nhiều yếu tố môi trường và vật cản, đồng thời mở khoá dần các hệ thống (Lưu game, Hộp đồ, LÀM BẠN).

#### 2.1.7.1. Cấu trúc lộ trình 10 level Ruins

**Bảng 2.3. Bảng theo dõi 10 level khu vực Ruins**

| Level | Tên | Loại | Cơ chế chính | Reward |
|---|---|---|---|---|
| 1 | Cú Ngã Vào Tàn Tích | Giải đố | Di chuyển, tương tác Z, công tắc sàn | Mở lối vào trung tâm Ruins |
| 2 | Hình Nộm Cổ | Chiến đấu (tutorial) | Battle UI, FIGHT/ACT, Trái tim Đỏ | Save Point, 5 Vàng (+5 EXP) |
| 3 | Hành Lang Đá Rời | Giải đố | Đẩy khối, nút Reset | Kẹo Đá (+10 HP) |
| 4 | Wispy | Chiến đấu | ACT theo tính cách NPC, đạn sin | 10 Vàng / 8 Vàng + 10 EXP |
| 5 | Phòng Bóng Tối & Ngọn Đuốc | Giải đố | Tìm đồ, vùng sáng, đuốc 20 giây | Chìa Khoá Cổ, Dao Đồ Chơi (+3 AT) |
| 6 | Golem Nhỏ & Dơi Đá | Chiến đấu | 2 kẻ địch, đạn giao thoa | 18 Vàng / 15 Vàng + 22 EXP |
| 7 | Mê Cung Sàn Sập & Khối Đá Đôi | Giải đố | Sàn nứt, 2 tầng, đẩy 2 khối | Dải Ruy Băng Cũ (+2 DF) |
| 8 | Hiệp Sĩ Mù | Mini-boss | Đạn xanh (đứng yên) | 30 Vàng + Bánh Quy Cổ Đại / +35 EXP |
| 9 | Đại Sảnh Ba Phong Ấn | Giải đố tổng hợp | Tìm đồ + thắp lửa + đẩy đá | Mở cổng boss, Trái Tim Pha Lê Nhỏ |
| 10 | Kẻ Canh Giữ Đống Tro Tàn | Boss | Boss 2 giai đoạn, quyết định đạo đức | 50 Vàng / +80 EXP, mở Snow, bật ghi nhớ |

Thời lượng chơi liền mạch L1 → L10 ước tính khoảng **35-45 phút** cho cả hai nhánh.

#### 2.1.7.2. Thiết kế Đường cong độ khó

Trong khu vực Ruins, độ khó ước tính của các màn dao động từ 1/5 đến 3/5: các màn đầu mang tính làm quen, tăng dần qua các màn giải đố phức hợp và đạt đỉnh ở trận Boss. Trò chơi được thiết kế với **hai nhánh độ khó song song** dựa trên hành vi người chơi:

- **Nhánh Làm bạn:** Độ khó tăng vừa phải, nhân vật giữ nguyên Level (LV 1, 20 HP) nhưng có bạn bè và vật phẩm hồi phục ở cuối game.
- **Nhánh Sát sinh (Tấn công):** Nhân vật tăng HP theo Level nên quái ở giữa game dễ hơn, nhưng các màn đánh trùm sẽ khó hơn ở cuối game.

Đường cong độ khó được thiết kế theo hình răng cưa: sau một màn chơi đặt đỉnh độ khó (Peak), các màn tiếp theo sẽ giảm độ khó để người chơi giải toả áp lực trước khi bước vào chu kỳ thử thách mới.

#### 2.1.7.3. Hệ thống Cân bằng và Quy đổi độ khó

Để đảm bảo tính khách quan trong thiết kế, độ khó của mỗi màn chơi không chỉ dựa trên cảm tính mà được kiểm chứng thông qua playtest và các thông số kỹ thuật:

- **Các yếu tố ảnh hưởng:** Số lượng kẻ địch, số pattern đạn, tốc độ đạn, kích thước khung chiến đấu, số khối đá và diện tích sàn nứt, lượng vật phẩm hồi máu.
- **Phương pháp tính điểm:** Sát thương mỗi đạn = `max(1, ATK − DF/5)`. Ở LV 1 (DF 1-3), boss L10 gây khoảng 5 sát thương mỗi lần trúng (20 HP = 4 lần trúng), kéo dài 6 lượt phòng thủ.
- **Cân bằng:** Vật phẩm hồi máu cho nhánh Làm bạn (Kẹo Đá ở L3, Bánh Quy thưởng tha ở L8, Trái Tim Pha Lê ở L9) cùng các đống lửa trại L2/L5/L9 đảm bảo nhánh LV 1 vẫn có thể vượt qua boss.

## 2.2. Phân tích và thiết kế hệ thống

### 2.2.1. Biểu đồ tuần tự 1: Chạy Game

```
Player          Boot/MainMenu      GameManager        SceneLoader        SaveSystem
  |                    |                  |                  |                 |
  |  Mở ứng dụng       |                  |                  |                 |
  |------------------->|                  |                  |                 |
  |  Hiển thị menu     |                  |                  |                 |
  |<-------------------|                  |                  |                 |
  |  Chọn "Tiếp tục"   |                  |                  |                 |
  |------------------->|  LoadGame()      |                  |                 |
  |                    |----------------->|  Đọc save0.json  |                 |
  |                    |                  |----------------------------->|
  |                    |                  |  LoadScene(Ruins_Lxx)          |
  |                    |                  |----------------->|                 |
  |                    |                  |                  |  Tải scene      |
  |                    |                  |<-----------------|                 |
  |  Điều khiển nhân vật ở vị trí Save Point  |                  |                 |
  |<-----------------------------------------------------------------------|
```

*Hình 2.2. Biểu đồ tuần tự 1: Chạy Game*

### 2.2.2. Biểu đồ tuần tự 2: Trình tự chiến đấu và kết thúc trận

```
Player        BattleManager      FightMinigame / ActMenu      SoulController      EnemyData
  |                |                    |                        |                  |
  |  Chọn FIGHT   |                    |                        |                  |
  |--------------->|  Mở minigame       |                        |                  |
  |                |------------------->|                        |                  |
  |  Nhấn Z        |                    |  Tính hệ số sát thương |                  |
  |----------------|------------------->|                        |                  |
  |                |  Áp dụng AT/DF     |                        |                  |
  |                |-----------------------------------------------------→     |
  |                |  EnemyTurn         |                        |                  |
  |                |-------------------------------------------->|  Sinh pattern    |
  |  Né đạn        |                    |                        |                  |
  |------------------------------------------------------------>|                  |
  |                |  CheckResult (HP địch = 0 / mercy đủ)      |                  |
  |                |-----------------------------------------------------→     |
  |  Nhận EXP/Vàng |                    |                        |                  |
  |<---------------|  LoadScene(Overworld về BattleContext)     |                  |
```

*Hình 2.3. Biểu đồ tuần tự 2: Trình tự chiến đấu và kết thúc trận đánh*

### Tiểu kết chương II

Chương II đã trình bày chi tiết bản thiết kế tổng quan (GDD) của dự án "Final Gem", từ việc xác định thể loại RPG theo lượt kết hợp giải đố đến việc xây dựng vòng lặp cốt lõi (Core Loop) của trò chơi. Hệ thống các thực thể chính như nhân vật, NPC, Trái tim Đỏ, đạn và các đối tượng giải đố cùng các cơ chế vận hành đặc thù (chiến đấu theo lượt, canh nhịp, né đạn, làm bạn / tha mạng) đã được định nghĩa và phân tích rõ ràng. Bên cạnh đó, chương cũng đi sâu vào các yếu tố cản trở, hệ thống chỉ số - trang bị - lưu trữ, định hướng nghệ thuật pixel art và thiết kế đường cong độ khó nhằm đảm bảo tính chiến thuật cũng như tối ưu hoá trải nghiệm thị giác cho người chơi.

Dựa trên nền tảng kịch bản thiết kế GDD, kiến trúc hệ thống phần mềm đã được mô hình hoá trực quan thông qua các biểu đồ tuần tự. Các biểu đồ này đã làm rõ luồng dữ liệu và trình tự tương tác giữa các thành phần quản lý (GameManager, BattleManager, SceneLoader, SaveSystem...) từ giai đoạn khởi chạy ứng dụng đến quá trình xử lý logic đầu vào trong một trận đấu cụ thể. Những phân tích và thiết kế kiến trúc chặt chẽ này đóng vai trò là kim chỉ nam, tạo tiền đề vững chắc cho quá trình lập trình và hiện thực hoá dự án sẽ được trình bày chi tiết trong Chương III.

<!-- break -->

# CHƯƠNG III: XÂY DỰNG DỰ ÁN FINAL GEM

## 3.1. Quá trình chuẩn bị và môi trường phát triển

### 3.1.1. Công cụ và nền tảng sử dụng

Để xây dựng dự án game Final Gem, em sử dụng các công cụ và môi trường phát triển như sau:

- **Unity 6000.3.11f1:** Engine phát triển game đa nền tảng, được lựa chọn làm môi trường chính để xây dựng, kiểm thử và đóng gói sản phẩm, sử dụng URP 2D Renderer.
- **Visual Studio / Visual Studio Code:** Sử dụng để lập trình C#, viết và quản lý các script điều khiển, hỗ trợ hoàn thiện mã nhanh chóng nhờ tích hợp IntelliSense và các công cụ debug.
- **Aseprite / công cụ vẽ pixel:** Sử dụng để thiết kế, chỉnh sửa các tài nguyên hình ảnh pixel art cho game.
- **Git/GitHub:** Công cụ quản lý phiên bản, theo dõi tiến trình phát triển dự án.

### 3.1.2. Các thư viện sử dụng trong dự án

Dự án tận dụng nhiều gói tiêu chuẩn của Unity cũng như các thư viện ngoài để hiện thực hoá tính năng game, xử lý đồ hoạ, âm thanh và hỗ trợ kiểm thử. Một số nhóm thư viện tiêu biểu gồm:

**Bảng 3.1. Các gói thư viện sử dụng trong dự án**

| Gói / Thư viện | Mục đích sử dụng |
|---|---|
| Input System | Xử lý nhập liệu bàn phím với 2 action map riêng: `Overworld` (Move, Interact, Cancel, Menu) và `Battle` (Move, Confirm, Cancel) |
| Tilemap + Tilemap Extras | Dựng bản đồ phòng chơi bằng lưới ô, Rule Tile tự nối góc, tile va chạm |
| 2D Sprite + Aseprite Importer | Import và cắt sprite pixel art, quản lý animation |
| TextMeshPro | Hiển thị văn bản trong hộp thoại, menu, HUD với font pixel KVN-97 hỗ trợ tiếng Việt |
| Timeline | Điều phối các đoạn cutscene / hiệu ứng ngắn |
| Unity Test Framework | Viết và chạy EditMode test cho công thức chỉ số và bảng EXP |
| URP 2D (2D Renderer, Light 2D) | Rendering 2D và hệ thống ánh sáng cho vùng tối / đuốc |
| AudioSource / AudioMixer | Phát nhạc nền và hiệu ứng âm thanh |
| Pixel Perfect Camera | Giữ độ sắc nét pixel ở độ phân giải tham chiếu 320×240, PPU 20 |

Ngoài ra, dự án còn sử dụng các thành phần nền tảng khác của Unity như UGUI cho giao diện, Event System, Sprite Atlas và các module vật lý 2D (`Rigidbody2D`, `BoxCollider2D`, `CompositeCollider2D`).

### 3.1.3. Cấu trúc thư mục dự án

Dự án được tổ chức theo cấu trúc thư mục tiêu chuẩn của Unity, đảm bảo việc tìm kiếm, quản lý tài nguyên và mở rộng dự án thuận tiện:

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
├── Scenes/          Boot, MainMenu, Ruins_L01 … Ruins_L10, Battle, Puzzle_Test, Demo_End
├── Prefabs/
├── Art/             Sprites, Tilesets, Animations
├── font/            Font pixel KVN-97
└── Resources/Audio/ Music, SFX
```

*Hình 3.1. Cấu trúc thư mục dự án Final Gem*

Cấu trúc trên tách biệt rõ ràng giữa mã nguồn (Scripts), dữ liệu (Data), tài nguyên đồ hoạ (Art), âm thanh (Audio) và các scene, giúp dự án dễ bảo trì và mở rộng. Toàn bộ mã nguồn runtime gồm **75 script C#**, được tổ chức trong assembly `FinalGem.Runtime.asmdef`; phần kiểm thử nằm trong assembly `FinalGem.Tests.EditMode.asmdef` riêng biệt.

## 3.2. Xây dựng giao diện

Giao diện người dùng của game được thiết kế nhằm đảm bảo tính trực quan, dễ thao tác và phù hợp với trải nghiệm RPG giải đố cho nhiều đối tượng người chơi. Hệ thống UI được xây dựng trên nền UGUI với theme chung trong `UIFactory` (màu sắc, cỡ chữ 9 / 12 / 18 / 36, thanh bar, nền mờ), cùng hai thành phần tái sử dụng: `MenuList` (danh sách lựa chọn + con trỏ trái tim) và `ConfirmBox` (hộp hỏi Có/Không).

Các màn hình giao diện chính bao gồm:

- **Boot / Main Menu:** Tiếp tục (hiển thị tên file save, LV, giờ chơi, địa điểm; xám nếu chưa có), Trò chơi mới (có save thì hỏi trước rồi xoá save), Cài đặt, Thoát. Có intro ngắn (Z / X để bỏ qua), tiêu đề nhấp nhô.
- **HUD Overworld:** Thanh máu, số vàng, gợi ý phím tương tác.
- **Dialogue Box:** Hộp thoại kiểu typewriter, Z để sang trang, X để hiện hết chữ, mũi tên ▼ nhấp nhô khi chờ.
- **Battle UI:** Thanh HP người chơi, khung text mô tả trạng thái NPC, 4 nút FIGHT / ACT / ITEM / MERCY, khung chiến đấu (bullet board) co giãn.
- **Menu ACT:** Danh sách câu thoại / hành động làm bạn với NPC.
- **Menu C (Túi đồ / Trạng thái):** Danh sách vật phẩm, trang bị, chỉ số nhân vật (LV, HP, AT, DF, EXP, Vàng).
- **Pause (Esc):** Tiếp tục / Cài đặt / Về menu chính; dừng thời gian (`timeScale = 0`).
- **Settings:** Âm lượng nhạc / hiệu ứng (bước 10%), toàn màn hình, VSync (lưu `PlayerPrefs`).
- **Game Over:** Trái tim nứt → vỡ → chữ GAME OVER hiện dần → Tiếp tục (về đống lửa gần nhất) hoặc Về menu chính.
- **Demo End:** Màn hình "Hết demo" sau khi vượt Boss L10.

Các hiệu ứng UI được xử lý qua `UIPanelAnim` (Fade / Pop / GrowY / trượt / Drop, chạy bằng unscaled time, toạ độ làm tròn theo pixel) và `CursorGlide` (trái tim lướt giữa các lựa chọn), góp phần tạo cảm giác mượt mà, sống động cho giao diện.

> Hình 3.2. Giao diện Boot / Main Menu - *[chèn ảnh chụp màn hình]*
>
> Hình 3.3. Giao diện Overworld (khu vực Ruins) - *[chèn ảnh chụp màn hình]*
>
> Hình 3.4. Giao diện chiến đấu theo lượt (Battle UI) - *[chèn ảnh chụp màn hình]*

## 3.3. Thiết kế và quy chuẩn Đồ hoạ Pixel 2D

Đặc thù của dòng game RPG giải đố 2D đòi hỏi hệ thống đồ hoạ không chỉ bắt mắt mà còn phải tối ưu để đảm bảo tốc độ khung hình (FPS) ổn định. Với dự án "Final Gem", toàn bộ tài nguyên đồ hoạ được quy chuẩn theo phong cách pixel art 8-bit, nhiệm vụ trọng tâm trong khâu thiết kế là tiếp nhận, quy chuẩn hoá cấu trúc, thiết lập sprite và tối ưu hoá hiển thị để đưa vào môi trường Unity.

### 3.3.1. Cấu trúc các Sprite cốt lõi

Hệ thống hình ảnh được tinh chỉnh theo hướng pixel art độ phân giải thấp, sử dụng các đường nét bo tròn nhằm tạo cảm giác thân thiện và giảm tải cho quá trình render:

- **Nhân vật chính:** Sprite 4 hướng (lên / xuống / trái / phải), 12 frame di chuyển được cắt từ bảng sprite `Player.png`, điều khiển bởi `PlayerSpriteAnimator`.
- **Quái vật / NPC:** 6 kẻ địch chính (Hình Nộm Cổ, Wispy, Golem Nhỏ, Dơi Đá, Hiệp Sĩ Mù, Kẻ Canh Giữ Đống Tro Tàn) có animation idle (`Anim_*` + `SpriteLoopAnimator`), được sinh bằng script tự động `Tools/ArtGen/npc_art.ps1`.
- **Tileset Ruins:** Bộ tile nền sàn, đường đi, tường, lá, hoa... dùng Rule Tile tự nối góc bo tròn.
- **Vật thể môi trường:** Đống lửa trại, rương, khối đá, cửa đá, hàng chông, phù điêu, công tắc, trụ đèn.
- **UI / hiệu ứng:** Trái tim Đỏ, đạn trắng / xanh, thanh máu, hạt lửa pixel (`FireParticles`).

> Hình 3.9. Sprite nhân vật và các quái vật chính - *[chèn ảnh]*

### 3.3.2. Thiết lập Pixel Perfect, Sprite và Tilemap

- **Pixel Perfect Camera:** Độ phân giải tham chiếu 320×240, PPU 20 (1 tile = 20 px = 1 unit → màn hình hiển thị 16×12 tile).
- **Filter Mode:** Point cho toàn bộ sprite để giữ điểm ảnh sắc nét.
- **Tilemap:** Sử dụng Rule Tile cho sàn / đường / tường; tile va chạm riêng (`T_Collision`) trên Tilemap Collision.
- **Sorting Layers:**

**Bảng 3.3. Quy chuẩn Sorting Layer**

| Sorting Layer | Order | Nội dung |
|---|---|---|
| Ground | 0 - 5 | Nền sàn, đường đi, chi tiết sàn, vật thể phẳng (công tắc, chông đã hạ) |
| Objects | -10 - 0 | Tường, vật thể có chiều cao (cột, cửa, biển báo, quái) |
| Player | 0 | Nhân vật chính |
| Above | 0 - 100 | Vật thể che lên người chơi, Tilemap va chạm |
| UI | 0 | Giao diện người dùng |

Renderer2D được bật sắp xếp theo trục Y (Y-sorting), nhờ đó nhân vật đi phía sau vật thể sẽ bị che đúng - với điều kiện Player và vật thể cùng sorting layer `Objects`, cùng order 0.

### 3.3.3. Tối ưu hoá hiển thị

Các sprite được gom vào Sprite Atlas để giảm draw call; animation idle chạy vòng lặp nhẹ; không sử dụng đổ bóng thời gian thực mà dựa vào ánh sáng 2D và màu sắc để tạo độ sâu. Tilemap được chia lớp hợp lý (Ground / Walls / Above / Collision) để vừa đảm bảo hiệu ứng che khuất, vừa giữ số lượng tile hiển thị ở mức hợp lý cho thiết bị PC cấu hình thấp. Mục tiêu là đảm bảo game vận hành mượt mà ở độ phân giải pixel art gốc trên mọi màn hình.

> Hình 3.10. Tileset Ruins và Tile Palette - *[chèn ảnh]*

## 3.4. Xây dựng hệ thống và xử lý logic Gameplay

### 3.4.1. Tổ chức các thành phần chính của hệ thống

Để đảm bảo game vận hành một cách mạch lạc và có thể mở rộng, các thành phần hệ thống được chia rõ ràng về chức năng:

**Bảng 3.2. Các hệ thống chính trong kiến trúc dự án**

| Hệ thống | Trách nhiệm |
|---|---|
| `GameState` / `BattleContext` | Trạng thái xuyên scene (static): `PlayerStats`, kết quả từng encounter, điểm hồi sinh; lưu scene + vị trí người chơi để quay về đúng chỗ sau trận đấu |
| `PlayerStats` | LV, EXP, HP, AT, DF, Vàng; công thức chỉ số theo GDD |
| `Inventory` / `Equipment` | Vật phẩm hồi máu, vũ khí (AT), giáp (DF) |
| `ActionMemory` | Đếm số NPC đã tiêu diệt / làm bạn, bật/tắt theo cờ `countsTowardMemory` |
| `SaveSystem` | Lưu / đọc JSON tại `Application.persistentDataPath` ở các đống lửa trại |
| ScriptableObject | `EnemyData` (HP, AT, DF, EXP, Vàng, danh sách ACT, pattern), `ItemData`, `AttackPattern`, `DialogueData`, `ActOption` |
| `BattleManager` | State machine: `Intro → PlayerMenu → (Fight / Act / Item / Mercy) → EnemyTurn (Defense) → CheckResult → …` |
| `FightMinigame` | Thanh trượt canh nhịp, tính hệ số sát thương |
| `ActMenu` | Chọn hành động / câu thoại, tăng mercy meter |
| `SoulController` | Trái tim Đỏ di chuyển 4 hướng trong khung, i-frame khi trúng đạn |
| `AttackPattern` / `AttackRunner` | Pattern đạn data-driven (nhiều Wave): rơi thẳng, sin, ngang, vòng tròn co, sóng quét |
| `AudioManager` | Nhạc nền lặp, chuyển mượt khi đổi scene, phát SFX theo sự kiện |
| UI (UIFactory, MenuList, ConfirmBox, DialogueBox, BattleUI) | Hiển thị giao diện, hộp thoại, menu, HUD |

### 3.4.2. Xử lý luồng gameplay cơ bản

**Bước 1 - Khởi động game:** Người chơi mở ứng dụng từ scene `Boot`. Nếu có file save, game chuyển tới Save Point đã lưu; nếu không, hiển thị Main Menu và bắt đầu Trò chơi mới. `GameManager` điều phối `SceneLoader` tải scene `Ruins_L01`.

**Bước 2 - Khám phá và tương tác:** Trong overworld, `PlayerController` xử lý di chuyển; các thao tác Z / X / C / Esc được ghi nhận bởi lớp input wrapper và truyền đến các đối tượng tương ứng (`Interactable`, `DialogueRunner`, menu...). Khi gặp NPC chặn đường hoặc vùng chạm trán, `BattleContext` được thiết lập và scene `Battle` được tải.

**Bước 3 - Chiến đấu:** `BattleManager` chạy state machine. Người chơi chọn FIGHT / ACT / ITEM / MERCY; hệ thống xử lý kết quả tương ứng (`FightMinigame`, `ActMenu`, `Inventory`, kiểm tra mercy). Sau đó NPC phản công: `SoulController` cùng các `AttackPattern` do `EnemyData` chỉ định diễn ra trong khung chiến đấu.

**Bước 4 - Kiểm tra kết quả:** Sau mỗi lượt, `BattleManager` đánh giá lại trạng thái: nếu HP kẻ địch = 0 hoặc đã được tha → thắng; nếu HP người chơi = 0 → thua. `EncounterAftermath` có thể trao thưởng hoặc hiển thị lời thoại tạm biệt / trăn trối của Boss.

**Bước 5 - Quay về hoặc chơi lại:** Thắng → cộng EXP / Vàng (nếu tiêu diệt), kiểm tra lên cấp, quay về overworld đúng vị trí đã lưu trong `BattleContext`. Thua → màn hình Game Over → tải lại Save Point gần nhất hoặc về menu chính. Tại các đống lửa trại, người chơi có thể lưu tiến trình.

## 3.5. Xây dựng hệ thống Cơ chế giải đố

Mỗi cơ chế giải đố là một prefab độc lập, có thể kết nối với nhau qua sự kiện (`UnityEvent` hoặc interface `IActivatable`). Code nằm ở `Scripts/Puzzle/`, prefab ở `Prefabs/Puzzle/`. Nguồn tín hiệu (`SignalSource`: công tắc, trụ đèn, bệ phù điêu) kéo các đối tượng nhận (`ISignalReceiver`: cửa, hàng chông) vào danh sách **Targets**. Trạng thái được lưu bằng *flag* (`flagId`) nên giữ nguyên sau khi save/load.

- **FloorSwitch:** Công tắc sàn chế độ **Hold** (giữ khi người / khối đá đứng lên, tuỳ chọn chỉ khối đá) hoặc **Once** (bấm một lần, lưu flag).
- **Door / SpikeGate:** Mở khi đủ **tất cả** hoặc **bất kỳ** tín hiệu, hoặc bằng chìa khoá (Z khi có item); có thể khoá mở vĩnh viễn bằng flag.
- **PushableBlock:** Đẩy theo ô lưới, không đi xuyên tường / khối khác / cửa đóng; viền sáng để phân biệt với tường.
- **ResetButton:** Nút dẫm ở đầu phòng đưa các khối về vị trí ban đầu.
- **CrackedFloor:** Bước lần 1 nứt, lần 2 sập → rơi xuống tầng dưới (SpawnPoint trong cùng scene hoặc scene khác, không mất máu).
- **Pit:** Ô vực, người không qua được; đẩy khối đá xuống để lấp thành cầu.
- **PlayerTorch + DarkZone:** Light 2D của URP; đuốc cháy 20 giây (nhấp nháy mạnh 3 giây cuối).
- **LampPillar:** Trụ đèn thắp bằng đuốc, lưu flag; Z vào trụ đã sáng để thắp lại đuốc.
- **RelicPedestal:** 3 hốc xoay vòng các mảnh phù điêu đang mang; đúng thứ tự Mặt Trời → Mặt Trăng → Ngôi Sao thì phát tín hiệu.

Bộ cơ chế này được kiểm thử trong scene `Puzzle_Test` với 5 phòng xếp dọc, mỗi phòng thử một nhóm cơ chế khác nhau, trước khi được tái sử dụng để dựng 10 level Ruins.

## 3.6. Thiết kế âm thanh

### 3.6.1. Định hướng và phong cách âm thanh

Âm thanh của Final Gem được thiết kế đồng bộ với phong cách đồ hoạ pixel 8-bit: âm sắc tổng hợp dạng chip (chiptune), giai điệu ngắn gọn và lặp lại, tiết chế để không lấn át trải nghiệm suy luận của người chơi. Âm thanh đảm nhận ba vai trò chính: (1) **phản hồi (feedback)** tức thì cho mọi thao tác của người chơi, (2) **dẫn dắt cảm xúc** theo diễn biến cốt truyện, và (3) **tăng nhận diện** cho thế giới tàn tích Ruins. Một quyết định thiết kế có chủ đích là không thêm tiếng bước chân nhân vật (giống Undertale) nhằm giữ lại không gian yên tĩnh đặc trưng của khu tàn tích và làm nổi bật các hiệu ứng quan trọng.

### 3.6.2. Thiết kế nhạc nền (BGM)

Nhạc nền được chia theo bối cảnh và luôn phát lặp (loop) liền mạch để tránh khoảng lặng:

- **Nhạc khu vực Ruins:** không khí u ám nhưng ấm cúng, gắn với overworld; khi người chơi vào battle rồi quay ra, nhạc Ruins tiếp tục đúng vị trí đã phát thay vì phát lại từ đầu.
- **Nhạc chiến đấu:** được chọn theo `EnemyData.battleMusic` của kẻ địch - nhạc trận thường cho creep, nhạc riêng cho Mini-boss (Hiệp Sĩ Mù) và nhạc Boss căng thẳng cho trận cuối L10.
- **Chuyển nhạc:** `AudioManager` thực hiện chuyển nhạc mượt khi đổi scene, không cắt đột ngột.

| Bối cảnh | Loại nhạc | Vai trò thiết kế |
|---|---|---|
| Overworld Ruins | Nhạc nền khu vực | Tạo không khí khám phá, lặp liền mạch |
| Battle thường (creep) | Nhạc chiến đấu cơ bản | Tăng nhịp độ, báo hiệu nguy hiểm |
| Mini-boss (L8) | Nhạc Mini-boss | Khác biệt hoá trận đấu quan trọng |
| Boss (L10) | Nhạc Boss | Cao trào cảm xúc cho trận quyết định |

### 3.6.3. Thiết kế hiệu ứng âm thanh (SFX)

Hiệu ứng âm thanh (SFX) được gắn theo sự kiện, đảm bảo người chơi nhận được phản hồi ngay cả khi thay đổi hành động:

**Bảng 3.4. Danh mục hiệu ứng âm thanh theo sự kiện**

| Nhóm sự kiện | Hiệu ứng âm thanh | Mục đích thiết kế |
|---|---|---|
| Hội thoại & UI | Chữ chạy (typewriter), di chuyển con trỏ menu, xác nhận, huỷ | Phản hồi thao tác, tạo nhịp đọc |
| Khám phá | Chạm trán, nhặt đồ, đẩy đá, sàn nứt / sập, thắp đèn, cửa mở, công tắc, phù điêu | Báo hiệu tương tác thành công |
| Chiến đấu | Đánh trúng / trượt, trúng đạn, tan biến, tha, hồi máu, lên cấp | Truyền tải kết quả và cảm xúc |
| Hệ thống | Lưu game, vỡ tim (Game Over) | Xác nhận trạng thái quan trọng |

### 3.6.4. Triển khai kỹ thuật và quản lý âm lượng

`AudioManager` được gắn trên object `[Systems]`, sử dụng các `AudioSource` riêng cho nhạc nền (phát lặp) và hiệu ứng (phát một lần), đồng thời cung cấp hàm phát âm thanh theo tên cho các hệ thống khác gọi khi có sự kiện. Âm lượng được quản lý qua **AudioMixer** `GameMixer` (đặt tại `Resources/Audio/GameMixer.mixer`) với cấu trúc group **Master → Music / SFX**; hai tham số `MusicVolume` và `SfxVolume` được phơi ra (exposed) để điều khiển từ code. Mỗi `AudioSource` được gán vào đúng group tương ứng, nhờ đó việc chỉnh âm lượng được xử lý tập trung ở mixer thay vì rải rác trên từng nguồn phát.

Giá trị thanh trượt (0..1) được quy đổi sang decibel theo công thức `20 × log10(volume)` (mức 0 ứng với -80 dB), nhờ đó cảm giác âm lượng người nghe thu được tăng giảm gần tuyến tính theo thanh trượt - một nửa thanh trượt nghe như một nửa âm lượng. Trong lúc chuyển nhạc có hiệu ứng fade, hệ số fade chỉ áp lên `AudioSource` còn âm lượng gốc do mixer quản lý, tránh việc hai cơ chế nhân đôi mất kiểm soát. Nếu mixer hoặc group không được tìm thấy, `AudioManager` tự động dự phòng bằng cách chỉnh âm lượng trực tiếp trên `AudioSource` và ghi cảnh báo ra Console.

Âm lượng nhạc nền và hiệu ứng được chỉnh riêng trong màn hình Settings theo bước 10% và lưu vào `PlayerPrefs`, nên giữ nguyên giữa các lần chơi.

Tài nguyên âm thanh được nạp theo tên file từ `Resources/Audio/Music` và `Resources/Audio/SFX`. Ở giai đoạn demo, âm thanh 8-bit tạm được sinh tự động bằng menu **Tools ▸ Final Gem ▸ Generate Placeholder Audio** - công cụ chỉ tạo các file còn thiếu và không ghi đè file đã có. Khi muốn thay bằng âm thanh thật, chỉ cần đặt file cùng tên (wav / ogg / mp3, nhạc nên được cắt lặp liền mạch) vào thư mục tương ứng và xoá file `.wav` tạm cùng tên.

## 3.7. Hệ thống lưu trữ

`SaveSystem` tuần tự hoá trạng thái game thành JSON và ghi vào `Application.persistentDataPath` (trên Windows: `%USERPROFILE%/AppData/LocalLow/<company>/<product>/save0.json`). Dữ liệu được lưu gồm: chỉ số nhân vật, túi đồ, trang bị, level hiện tại, các NPC đã xử lý, cờ trạng thái các câu đố / rương đã mở. Người chơi lưu game tại các đống lửa trại (`SavePoint` - đồng thời hồi đầy HP). Khi khởi động, scene `Boot` kiểm tra sự tồn tại của file save để quyết định tiếp tục hay bắt đầu mới; khi thua, Game Over cũng tải lại save gần nhất. Trong Unity Editor có thêm menu **Delete Save File** để chơi lại từ đầu.

## 3.8. Kiểm thử và đóng gói sản phẩm

Dự án được kiểm thử theo nhiều lớp:

- **EditMode Test:** 71 test cho công thức `PlayerStats` và bảng EXP, chạy qua Unity Test Runner hoặc CLI `-runTests -testPlatform EditMode`.
- **Playtest thủ công:** Từng phase được playtest trước khi sang phase tiếp theo; toàn bộ 10 level được chơi liền mạch theo cả hai nhánh Làm bạn và Sát sinh.
- **Kiểm tra lỗi thường gặp:** kẹt khối đá, rơi khỏi map, save/load tại mọi đống lửa, L2 không thể thua, độ rõ của gợi ý (bản đồ L7, câu chữ xanh L8).
- **Đóng gói:** Menu **Tools ▸ Final Gem ▸ Build Windows x64** (hoặc `-executeMethod BuildScript.BuildFromCommandLine`) tạo bản build Mono x64 tại `Builds/Windows/v1.0.0/Final Gem.exe`, có tên game, icon và version. Script chặn build nếu Build Settings thiếu hoặc sai thứ tự 15 scene.

**Bảng 3.5. Tổng hợp kết quả kiểm thử và đóng gói**

| Hạng mục | Kết quả |
|---|---|
| EditMode test (PlayerStats, EXP) | 71/71 pass |
| Playtest L1 → L10 (2 nhánh) | Hoàn thành, có màn "Hết demo" |
| Playtest hệ thống giải đố (`Puzzle_Test`) | Hoàn thành 5 phòng |
| Build Windows x64 | Đã build thử thành công, còn build cuối từ project thật |
| Kiểm thử trên máy khác | Chưa thực hiện (Phase 7) |

Ngoài ra, dự án cung cấp các công cụ hỗ trợ phát triển chỉ chạy trong Editor: overlay F1, hồi đầy HP (H), bất tử (G), chơi lại màn (R), đánh dấu encounter đã tha (M), thêm item test (I), battle debug (B) và phím số nhảy tới Ruins L01…L10.

## 3.9. Demo sản phẩm

Sản phẩm demo hiện tại gồm trải nghiệm liền mạch từ Level 1 đến Level 10 của khu vực Ruins:

- **Giao diện Boot / Main Menu:** *[chèn ảnh chụp màn hình]*
- **Overworld Level 1 - Cú Ngã Vào Tàn Tích:** *[chèn ảnh chụp màn hình]*
- **Trận đấu Level 2 - Hình Nộm Cổ (tutorial):** *[chèn ảnh chụp màn hình]*
- **Giải đố Level 5 - Phòng Bóng Tối & Ngọn Đuốc:** *[chèn ảnh chụp màn hình]*
- **Trận Boss Level 10 - Kẻ Canh Giữ Đống Tro Tàn:** *[chèn ảnh chụp màn hình]*
- **Màn hình kết thúc Demo_End:** *[chèn ảnh chụp màn hình]*

### Tiểu kết chương III

Chương III đã trình bày toàn bộ quá trình xây dựng dự án game Final Gem từ việc chuẩn bị môi trường phát triển, thiết kế giao diện người dùng cho đến hiện thực hoá hệ thống và các chức năng gameplay cốt lõi trên nền tảng Unity. Qua các phân tích và hướng dẫn chi tiết, game đã được phát triển đúng theo kế hoạch, hoàn thiện các chức năng chính, đảm bảo giao diện trực quan, trải nghiệm người dùng tốt và hệ thống hoạt động ổn định. Những kết quả đạt được trong chương này là căn cứ quan trọng để tổng kết, đánh giá và rút ra bài học, định hướng phát triển cho dự án ở Chương IV - Kết luận.

<!-- break -->

# CHƯƠNG IV: KẾT LUẬN

## 4.1. Tóm tắt thành tựu

Trong quá trình thực hiện đề tài "Nghiên cứu thể loại game nhập vai theo lượt kết hợp giải đố và phát triển trò chơi Final Gem", em đã đạt được nhiều kết quả nổi bật:

- Hoàn thành việc thiết kế và xây dựng một trò chơi RPG theo lượt kết hợp giải đố hoàn chỉnh trên nền tảng Unity bằng ngôn ngữ lập trình C#: khu vực Ruins với 10 level (5 giải đố, 4 trận đấu / mini-boss, 1 boss) chơi liền mạch trong khoảng 35-45 phút.
- Xây dựng hệ thống gameplay hoàn chỉnh: khám phá overworld, hội thoại, chiến đấu theo lượt (FIGHT / ACT / ITEM / MERCY), minigame canh nhịp, phòng thủ né đạn với Trái tim Đỏ, đạn trắng / xanh lam, hệ thống làm bạn - tha mạng.
- Xây dựng hệ thống RPG và dữ liệu: chỉ số nhân vật, lên cấp theo bảng EXP, túi đồ, trang bị, vật phẩm hồi máu, hệ thống lưu game JSON tại đống lửa trại và hệ thống ghi nhớ hành động (ActionMemory).
- Phát triển bộ cơ chế giải đố tái sử dụng: công tắc, cửa, khối đá, nút reset, sàn nứt, vực, đuốc - vùng tối, trụ đèn, bệ phù điêu; kết nối qua tín hiệu và lưu trạng thái bằng flag.
- Phát triển giao diện người dùng trực quan, dễ sử dụng: Main Menu, Pause, Settings, hộp thoại, battle UI, menu túi đồ, màn hình Game Over và Demo End.
- Thiết kế và triển khai hệ thống âm thanh 8-bit đồng bộ với phong cách pixel art: nhạc nền theo bối cảnh (Ruins, battle, mini-boss, boss), hiệu ứng âm thanh phản hồi theo sự kiện và màn hình điều chỉnh âm lượng lưu cấu hình.
- Ứng dụng các kiến thức về thiết kế phần mềm, lập trình hướng đối tượng, quản lý tài nguyên, kiến trúc data-driven với ScriptableObject và xử lý tương tác người dùng trong môi trường Unity.
- Đảm bảo chất lượng mã nguồn với 71 EditMode test pass và sản phẩm game hoạt động ổn định, dễ mở rộng và thuận tiện cho việc nâng cấp các tính năng mới.

## 4.2. Bài học rút ra

Quá trình phát triển dự án đã giúp em tích luỹ được nhiều bài học thực tế, trong đó có:

- Nâng cao kỹ năng tự quản lý công việc, phân rã dự án thành các phase nhỏ và phối hợp nhịp nhàng để đảm bảo tiến độ.
- Rèn luyện khả năng tự học, tự nghiên cứu tài liệu về Unity, C#, URP 2D và quy trình phát triển game.
- Hiểu rõ hơn về vai trò của thiết kế hệ thống, tổ chức code theo hướng module hoá, tách runtime / test assembly và tối ưu hiệu suất hoạt động của game.
- Hình thành tư duy phản biện, chủ động giải quyết các vấn đề và lỗi phát sinh trong quá trình triển khai; biết dùng playtest để kiểm chứng thiết kế thay vì chỉ dựa vào cảm tính.

## 4.3. Hạn chế của dự án

Mặc dù đã đạt được những kết quả nhất định, dự án vẫn còn một số hạn chế:

- Tài nguyên đồ hoạ và âm thanh chủ yếu là placeholder / tạm; tileset tham khảo mượn từ Undertale chỉ dùng cho mục đích học tập, chưa thể phát hành công khai.
- Phạm vi demo mới gồm khu vực Ruins (10/50 level); các khu vực Snow, Waterfall, Magma Core và The Citadel chưa được xây dựng.
- Hệ thống chỉ có một biến thể Trái tim Đỏ; các Trái tim Xanh dương, Xanh lá, Vàng mới ở mức ý tưởng trong GDD.
- Chưa hoàn tất cân bằng cuối (Phase 7): damage đạn, HP kẻ địch và số lượng item hồi máu vẫn cần playtest để đảm bảo nhánh Làm bạn (LV 1, 20 HP) qua được boss L10.
- Font pixel tiếng Việt đang dùng SDF nên hiển thị tốt ở mọi cỡ nhưng chưa sắc nét tuyệt đối ở mọi kích thước.
- Chưa kiểm thử trên máy khác ngoài môi trường phát triển.

## 4.4. Hướng phát triển trong tương lai

Trong tương lai, em định hướng sẽ phát triển và hoàn thiện hơn dự án với các nội dung như:

- Mở rộng câu chuyện và thế giới với các khu vực tiếp theo: Snow (câu đố trượt băng, Trái tim Xanh dương, cửa hàng), Waterfall (bản đồ tàng hình, Trái tim Xanh lá), Magma Core (băng chuyền, laser, Trái tim Vàng, Fast Travel), The Citadel (khung chiến đấu biến dạng, boss tương tác file thật trên Windows, Phán Quyết Cuối Cùng, 2 kết cục).
- Nâng cấp giao diện, âm thanh, hiệu ứng hình ảnh và thay thế toàn bộ art / audio tạm bằng tài nguyên tự vẽ.
- Hoàn thiện hệ thống hai nhánh độ khó dựa trên ActionMemory (lời thoại, nhạc, sức mạnh kẻ địch thay đổi theo lựa chọn của người chơi).
- Cân bằng lại toàn bộ trải nghiệm, bổ sung thêm level và các dạng thử thách hấp dẫn hơn.
- Hỗ trợ đa nền tảng (bao gồm thiết bị di động), tối ưu hiệu năng cho thiết bị cấu hình yếu.
- Nghiên cứu ứng dụng các công nghệ mới như AI để hỗ trợ tạo màn chơi hoặc kiểm thử tự động.

## 4.5. Lời kết

Qua quá trình thực hiện đề tài "Nghiên cứu thể loại game nhập vai theo lượt kết hợp giải đố và phát triển trò chơi Final Gem", em đã tích luỹ được nhiều kiến thức và kỹ năng thực tiễn quý báu - từ tư duy thiết kế hệ thống, lập trình game, quản lý tiến độ cá nhân cho tới vượt qua thử thách trong quá trình làm việc. Dự án không chỉ là sản phẩm học thuật mà còn là động lực để em tiếp cận sâu hơn với lĩnh vực phát triển phần mềm và game trong tương lai. Em xin cảm ơn sự chỉ dẫn, hỗ trợ tận tình từ quý thầy cô, bạn bè và gia đình đã tạo điều kiện để dự án được hoàn thành đúng tiến độ và mục tiêu đề ra.

<!-- break -->

## TÀI LIỆU THAM KHẢO

[1] Microsoft, "C# documentation," 2024. [Online]. Available: https://learn.microsoft.com/en-us/dotnet/csharp/

[2] Unity Technologies, "Unity User Manual (Unity 6)," 2024. [Online]. Available: https://docs.unity3d.com/6000.0/Documentation/Manual/index.html

[3] J. Schell, *The Art of Game Design: A Book of Lenses*, CRC Press, 2019.

[4] T. Fox, *Undertale*, Toby Fox, 2015.

[5] J. G. Bond, *Introduction to Game Design, Prototyping, and Development: From Concept to Playable Game with Unity and C#*, Addison-Wesley Professional, 2014.

[6] Unity Technologies, "Universal RP - 2D Renderer & Pixel Perfect Camera documentation," 2024. [Online]. Available: https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@latest

[7] K. Salen và E. Zimmerman, *Rules of Play: Game Design Fundamentals*, MIT Press, 2003.
