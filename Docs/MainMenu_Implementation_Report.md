# Willowhaven Main Menu — Báo cáo bàn giao

## Phạm vi

Main Menu được triển khai trực tiếp trong dự án Greenfall-Valley bằng Unity Editor 6000.6.11f1, URP 2D, Input System và TextMeshPro. Unity Skills được dùng để đọc trạng thái dự án, tạo AudioMixer, refresh tài nguyên và kiểm tra compilation, Console và Build Settings. Trình dựng Editor tạo hai scene và prefab từ tài nguyên trong dự án.

- [MainMenu.unity](../Assets/_Game/Scenes/MainMenu.unity) là scene khởi động ở chỉ số 0 trong Build Settings.
- [MenuJourneyPreview.unity](../Assets/_Game/Scenes/MenuJourneyPreview.unity) kiểm chứng luồng tải bất đồng bộ, lưu sau khi khởi tạo và quay lại menu.
- [WoodenMenuButton.prefab](../Assets/_Game/Prefabs/MainMenu/WoodenMenuButton.prefab) được dùng cho bốn nút gỗ ở màn hình chính.
- [SampleScene.unity](../Assets/Scenes/SampleScene.unity) giữ nguyên nội dung và vẫn có mặt trong Build Settings.
- Build Profile Windows đang dùng danh sách riêng. Hai scene của menu được khai báo theo thứ tự MainMenu rồi MenuJourneyPreview để khởi động và tải hành trình thử đúng luồng.

## Chức năng

- Menu chính có logo, năm nút, bảng lượt chơi gần nhất, phiên bản lấy từ Application.version và phím tắt âm thanh. Bảng lấy dữ liệu từ bản lưu hợp lệ. Khi thư mục lưu trống, bảng hiển thị lời mời bắt đầu hành trình.
- Chơi mới chuẩn hóa khoảng trắng và dấu Unicode, kiểm tra giới hạn 24 và 32 ký tự, tạo ID độc lập và khóa thao tác trong khi tải. Mỗi hành trình mới chỉ được ghi sau khi scene kiểm thử khởi tạo.
- Tiếp tục và Tải game đọc lại bản lưu trước khi tải. Danh sách cuộn được, sắp theo thời điểm lưu và đánh dấu các bản hỏng hoặc không tương thích. Modal xóa giữ đúng ID đã chọn và yêu cầu xác nhận. Khi có tệp xem trước hợp lệ, danh sách và bảng lượt chơi hiển thị ảnh theo đúng tỷ lệ.
- Cài đặt tiếng Việt và English có năm kênh âm lượng nghe thử trong menu, chế độ hiển thị, độ phân giải, VSync, giới hạn FPS, Reduced Motion và chất lượng môi trường. Cài đặt được lưu khi áp dụng. Thay đổi hiển thị có cửa sổ xác nhận 15 giây và hoàn nguyên khi hết thời gian.
- Các màn hình và modal quản lý focus theo trạng thái. Hỗ trợ chuột, Tab, phím mũi tên, Enter và Escape. Modal chặn nhập liệu phía sau và trả focus về nút trước đó khi đóng.
- Bản lưu và cài đặt nằm dưới thư mục Willowhaven trong Application.persistentDataPath. Các tệp JSON dùng ghi tạm rồi đổi tên hoặc thay thế trong cùng thư mục. Bản lưu được xác thực theo ID và phiên bản. Thời gian chơi của sân kiểm thử được cập nhật khi quay lại menu.

## Hình ảnh, chuyển động và âm thanh

| Nhóm | Tài nguyên |
| --- | --- |
| Backgrounds | 7 PNG cho bầu trời, mặt trời, núi, rừng xa, thung lũng, đất nông trại và ảnh cottage dùng trong scene kiểm thử |
| Environment | 16 PNG cho liễu và tán lá, nhà, ruộng, hàng rào, chuồng gà, bến, cửa hang, pha lê, đá, bờ hồ, cỏ và hoa |
| Water | 4 PNG cho nước nền, mặt nước có vùng alpha, thác và vòng gợn. Vệt phản chiếu, giọt nước và bọt được dựng bằng các sprite VFX |
| Characters | 7 PNG cho người câu, thân và đuôi thú cưng, phao, gà, bướm và lá rơi. Cần và dây câu được dựng bằng RectTransform |
| UI và Icons | 22 PNG giao diện và 14 icon pixel, gồm logo, banner, bộ trạng thái nút, khung giấy, modal, thẻ lưu và điều khiển |
| VFX | 10 PNG cho sao, mây, màn màu hoàng hôn, đốm sáng, lửa đèn, khói, đom đóm và hạt nước |
| Audio | 13 WAV gồm nhạc Willow at Dusk, 5 loop thiên nhiên và 7 âm hiệu. AudioMixer có Master, Music, Ambient, SFX và UI |

Cảnh nền được chia thành các sprite đã cắt theo vị trí. Logo, nút, chữ và bảng bản lưu là các đối tượng riêng. Sprite sử dụng Point, PPU 100, Clamp, không mipmap. Nút và khung thay đổi kích thước dùng 9-slice. Tiêu đề và nhãn tiếng Việt là TextMeshPro.

Bộ nút được vẽ lại trên lưới pixel với 13 sprite và 9 icon. Nút Chơi mới dùng xanh rêu và viền đồng. Các nút phụ dùng gỗ sẫm, còn nút Xóa giữ màu nâu đỏ qua các trạng thái. Nhãn và icon của năm nút điều hướng căn trái. Mã nguồn nằm trong [build_buttons.py](../Tools/MainMenu/build_buttons.py).

Thiết kế tham khảo hình dáng icon dễ đọc, tông gỗ trầm và cách phân biệt trạng thái bằng đường viền. [Fields of Mistria](https://www.fieldsofmistria.com/presskit), [Roots of Pacha](https://www.neoseeker.com/roots-of-pacha/walkthrough/First_to_Farm-Rite_of_Passage), [Kenney Pixel UI Pack](https://kenney.nl/assets/pixel-ui-pack).

Shader Pixel Current chỉ lấy mẫu lệch bên trong mặt nước và thác. Đèn lồng có Light2D và lớp glow. Một bộ điều khiển cập nhật tán lá, cỏ, mây, sao, khói, nhân vật, thú cưng và hạt đã cấp phát trước. Reduced Motion tắt chuyển động nước, một số hiệu ứng trang trí và chuyển động logo. Các tùy chọn chất lượng thay đổi số lượng hạt hoạt động. Khung 1920 × 1080 giữ tỷ lệ 16:9 và thêm viền tối cho màn hình tỷ lệ khác.

Ba hình nguồn gốc được tạo bằng ImageGen tích hợp. Ảnh tham chiếu được dùng để định hướng bố cục và không khí. Script Tools/MainMenu/build_art.py tách lớp và tạo thêm các sprite giao diện và VFX. Script Tools/MainMenu/build_audio.py tổng hợp loop và hiệu ứng âm thanh riêng cho menu.

- Be Vietnam Pro Medium và Alegreya được dùng dưới giấy phép SIL Open Font License 1.1. Bản giấy phép nằm cùng thư mục Fonts. [Be Vietnam Pro OFL](https://raw.githubusercontent.com/google/fonts/main/ofl/bevietnampro/OFL.txt), [Alegreya OFL](https://raw.githubusercontent.com/google/fonts/main/ofl/alegreya/OFL.txt).
- Shader SDF và dữ liệu ngắt dòng là tài nguyên TextMeshPro có sẵn trong gói uGUI của Unity Editor.
- Nhạc và Foley tổng hợp đang phục vụ bản menu hiện tại. Âm sắc nhạc cụ và chất liệu môi trường là phần có thể thay bằng thu âm nếu dự án có bản phối hoặc Foley riêng.

## Mã và cấu hình

| Thành phần | Trách nhiệm |
| --- | --- |
| MainMenuController, MenuNavigation, MenuSceneView | Trạng thái menu, modal, điều hướng, tải và khôi phục focus |
| MenuWidgets, MenuButtonMotion, MenuHint, MenuViewport, MenuText | Điều khiển uGUI, hiệu ứng nút, tooltip, khung 16:9 và bản dịch |
| SaveBrowser, SaveGameService, AtomicFile | Thẻ lưu, dữ liệu bản lưu, xác thực và ghi an toàn |
| SettingsScreenController, GameSettingsService, DefaultMenuSettings | Xem trước âm lượng, xác nhận thay đổi hiển thị, lưu và đọc cài đặt |
| SceneLoadingService, JourneyPreviewArrival | Nạp scene bất đồng bộ, hoàn tác luồng khi nạp lỗi và cập nhật lượt chơi thử |
| MenuAmbience, MenuAudio, AmbientAudioConfig | Chuyển động môi trường, hiệu ứng, loop và các kênh mixer |
| MenuTheme, MainMenuAnimationConfig | Cấu hình sprite, màu, font và thông số chuyển động |
| MainMenuAuthoring, MenuAmbienceAuthoring, MenuLayoutAuthoring, MenuAssetsAuthoring | Tạo scene, prefab, material, font atlas và cấu hình import |
| MenuVerification, MenuPlayModeTests | Chạy lại Play Mode QA và ghi kết quả và ảnh vào Temp/WillowhavenQA |

Mở scene từ **Tools → Willowhaven → Open Main Menu**. Chạy bộ kiểm thử bằng **Tools → Willowhaven → Run Main Menu Verification** trong Edit Mode. Kiểm thử dùng thư mục dữ liệu tạm riêng. Lệnh **Build Main Menu Scenes** ghi lại hai scene do trình dựng quản lý từ cấu hình và tài nguyên hiện có.

## Kiểm thử

Lượt xác minh sau khi thay bộ nút ngày 11/12/2026 đạt **4/4 nhóm Play Mode**. Các nhóm kiểm tra khởi động, hình ảnh và chuyển động, vòng đời bản lưu, cài đặt và bàn phím, cùng bố cục ở năm độ phân giải. Tệp kết quả NUnit được trình chạy ghi vào `Temp/WillowhavenQA/PlayModeResults.xml`.

**Pass** là đã kiểm tra đạt. **Fail** là đã kiểm tra và còn lỗi. **Not Tested** là chưa chạy trường hợp liên quan. **Blocked** là chưa thể xác minh vì thiếu điều kiện cần thiết.

| Mã | Trạng thái | Bằng chứng |
| --- | --- | --- |
| AC-001 | Pass | Mở scene ở Build Settings index 0 trong Play Mode. MainMenu hiển thị sau fade-in. |
| AC-002 | Pass | Kiểm tra bố cục Game View. Logo phía trên, nhóm nút trái và bảng lượt chơi bên phải. |
| AC-003 | Pass | TextMeshPro kiểm tra glyph của toàn bộ nhãn giao diện ở hai ngôn ngữ. Dấu tiếng Việt hiển thị trong ảnh Game View. |
| AC-004 | Pass | Thời gian shader mặt nước thay đổi và vùng nước hiển thị đúng trên Game View. |
| AC-005 | Pass | Time của shader thác và vị trí hạt bọt thay đổi trong Play Mode. |
| AC-006 | Pass | Xác minh cành liễu thay đổi góc khi chạy. |
| AC-007 | Pass | Hạt khói thay đổi vị trí trong vùng tọa độ sát miệng ống khói. |
| AC-008 | Pass | Đèn lồng hiển thị glow và cường độ Light2D thay đổi qua các frame. |
| AC-009 | Pass | Nhân vật hiện trên bến, phao thay đổi vị trí và gợn chạy ở vùng nước trong Game View. |
| AC-010 | Pass | Xác minh đom đóm di chuyển và hệ thống hạt có giới hạn số lượng. |
| AC-011 | Pass | Kiểm tra normal, hover, pressed, selected và disabled trên nút thật. Nút Chơi mới và nút Xóa đổi đúng sprite theo từng trạng thái. |
| AC-012 | Pass | Tạo hành trình có tên tiếng Việt và xác minh JSON sau khi scene kiểm thử vào thành công. |
| AC-013 | Pass | Chặn tên trống, tên vượt 24 ký tự và kiểm tra giới hạn 32 ký tự của tên thế giới. |
| AC-014 | Pass | Tạo hai hành trình trùng tên hiển thị với hai ID và hai bản lưu. |
| AC-015 | Pass | Tiếp tục chọn bản mới nhất. Thời gian chơi tăng ở đúng ID. |
| AC-016 | Pass | Tiếp tục bị khóa khi không có bản lưu hợp lệ và có tooltip tương ứng. |
| AC-017 | Pass | Thẻ lưu đọc tên và trạng thái từ tệp của các lượt kiểm thử. |
| AC-018 | Pass | Hộp thoại xóa hiển thị đúng tên và giữ dữ liệu đến lúc xác nhận. |
| AC-019 | Pass | Hủy xóa giữ nguyên dữ liệu và trả focus về nút xóa. |
| AC-020 | Pass | JSON lỗi hiện thẻ hỏng, khóa nút Chơi và giữ được các thẻ hợp lệ khác. |
| AC-021 | Pass | Kéo slider nhạc và đọc lại đúng giá trị dB trên AudioMixer. Các loop có trạng thái phát. |
| AC-022 | Pass | Nạp lại scene và xác minh ngôn ngữ, âm lượng và Reduced Motion được khôi phục từ đĩa. |
| AC-023 | Pass | Xác minh các nút phía sau modal xác nhận bị chặn. |
| AC-024 | Pass | Gọi sự kiện nút hai lần trong cùng frame và nhận đúng một bản lưu. |
| AC-025 | Pass | Gửi Tab, Down Arrow và Enter qua Input System để mở Cài đặt. |
| AC-026 | Pass | Bật Reduced Motion, xác minh nước dừng, đom đóm và lá rơi được tắt, rồi kiểm tra sau khi nạp lại. |
| AC-027 | Pass | Game View chạy ở 1280 × 720, 1920 × 1080, 2560 × 1440, 3440 × 1440 và 1920 × 1200. Kiểm tra biên của logo, bảng lưu và nút, chữ trên menu, focus, nhãn Cài đặt và biên slider. |
| AC-028 | Pass | Escape mở xác nhận thoát. Quay lại khôi phục menu chính. |
| AC-029 | Pass | Unity Skills xác nhận compilation sau lượt đồng bộ cuối đã thành công và domain mới đã nạp. 0 lỗi biên dịch. |
| AC-030 | Pass | 4/4 nhóm Play Mode đạt. Kiểm tra nhật ký trong các luồng bản lưu, cài đặt và Console hiện tại, 0 lỗi hoặc exception. |

### Console và hiệu năng

Unity Skills ghi nhận **0 lỗi hoặc exception** trong Unity Console ở lần kiểm tra cuối. Lượt kiểm thử trước đó phát hiện vấn đề nhập tài nguyên TextMeshPro, trạng thái nút và tràn thanh âm lượng. Các vấn đề này đã được sửa và kiểm tra lại. Một lượt biên dịch gặp áp lực bộ nhớ của máy khi còn tiến trình import chờ. Quá trình biên dịch và kiểm thử đã chạy thành công sau khi giải phóng một worker import nhàn rỗi của dự án.

Đo 120 frame khi menu đứng yên trong Game View 1920 × 1080 của Editor. Trung vị **16,8 ms**, P95 **17,9 ms**, cao nhất **25,6 ms**. Đây là số liệu Editor trên máy đang dùng. Mức cấp phát managed theo frame chưa được đo riêng bằng Unity Profiler.

### Phần phụ thuộc và giới hạn kiểm thử

- **Blocked** đối với world seed, sinh thế giới hoàn chỉnh, ngày trong game, khu vực gameplay và ảnh xem trước do gameplay tự chụp. Dự án hiện dùng scene kiểm thử để xác minh vòng đời bản lưu. Metadata để trống các trường chưa có nguồn.
- **Not Tested** đối với việc chuyển chế độ màn hình và lệnh Application.Quit trong Windows Player standalone. Play Mode kiểm tra luồng xác nhận thay đổi hiển thị, hoàn nguyên sau 15 giây và xác nhận thoát.
- **Not Tested** đối với tiêu chí 60 FPS trên cấu hình đích. Số liệu bên trên phản ánh một lượt đo Unity Editor nếu đã thu được.

### Game View

- [Main Menu 1920 × 1080](MainMenu_Evidence/MainMenu-1920x1080.png)
- [Chơi mới 1920 × 1080](MainMenu_Evidence/NewGame-1920x1080.png)
- [Cài đặt 1920 × 1080](MainMenu_Evidence/Settings-1920x1080.png)
- [Main Menu ultrawide 3440 × 1440](MainMenu_Evidence/MainMenu-3440x1440.png)

<details>
<summary>Prompt đã dùng cho ba hình nguồn ImageGen</summary>

#### Cảnh nền nhiều lớp

Nền kín toàn khung.

```text
Use case: stylized-concept. Create the original painted PIXEL ART landscape plate for a cinematic Unity game menu, exactly wide 16:9 edge-to-edge (target 1920x1080 or 1536x864). The attached Willowhaven concept is only composition and mood guidance. Draw a new coherent, hand-pixeled scene in your own style with chunky crisp pixel clusters, tiny geometric color steps instead of photographic gradient detail, sophisticated lighting, dark contours selectively, authentic 2D pixel game splash art. This file is 100% environmental ART only. No printed or engraved words, typography, logos, UI frames, buttons or cards anywhere.
Composition described as normalized positions top-left origin: the upper third is spacious purple-indigo sunset sky and bands of distant mauve blue mountains and fir ridges, small warm round sun centered around x=0.78 y=0.21 and a light peach cloud band, a river valley receding into them. An elegant old willow frames far left and just the first 15% of the top edge; the broad area below it where the separate navigation will go at x .06–.27, y .44–.80 is relatively dark, quiet and green with stepped shadow shapes. The illuminated well-detailed timber cottage with terracotta roof and visible small chimney is centered approximately x .48 y .54, chimney at around x .44 y .40 (no smoke, animated separately); crop rows and wheat, stone path, lanterns, flowers, fences and a chicken coop occupy the central hill x .36–.69. The bottom quarter is a deep clean blue gently rippled pond, with a very small bare wooden dock around x .40 to .55 y .81–.94, no person/pet/bobber/no fishing pole (separate sprites). On the right simple slightly shadowed hillside around x .76 y .46 where UI will go; below, a slender bright waterfall at x .72, y .66–.82 feeds the pond, and a mine entrance with a few cobalt/cyan crystals low far right x .90 y .78. Reed clusters, lilies and flowering bank, lanterns along the shore, all lit warmly by the cottage and cool blue in shade. Preserve readability through thoughtful negative space behind the left and right overlays, landscape continues under these areas. The result should be richly pixel-detailed without speckling, with a strong visual focus on the cottage and pond, atmospheric aerial perspective, warm nostalgic cozy fantasy, no thick vignette, landscape wide with the entire visual field filled.
```

#### Logo

Bật nền trong suốt.

```text
Use case: logo-brand. Create ONE game-ready isolated decorative title logo sprite with real alpha transparency. Wide horizontal approximately 3:1 visual silhouette in a larger transparent canvas, centered and fully visible with room around the edges. The only lettering is exactly "WILLOWHAVEN" spelled W I L L O W H A V E N, one line, creamy warm ivory sculpted bold old-style serif with large solid readable letterforms, pixel-art warm shadows. Set into an irregular low wide walnut signboard with inset gold engraved trim, dark espresso outline and end grain. Elegant ivy and willow leaves wrap the ends, a wheat spray and small blue fish accent the lower trim, one amber hanging lantern is centered UP ABOVE the title rising from the top edge, and a small pickaxe and cyan crystal sit across the opposite top corners. Rustic pixel-art fantasy game title screen look, premium intentional pixel clusters, warmth, layered stepped bevel, sharply rendered pixels, hand-drawn contours and ornate shape with excellent legibility across a smaller screen. Lettering is the visual focal point. No background landscape, no framing square, no other letters, subtitle, labels, clouds, plate below, watermark or floor shadow. Object color palette deep wood #442A20, toasted brown #895431, highlights #F7C65D, gold cream #FFF0CF, leaf olive and muted pine, and tiny cyan gemstone. Separate file with transparent margins, no faded outer glow, no halos.
```

#### Sprite người câu cá và thú cưng

Bật nền trong suốt.

```text
Use case: stylized-concept. Draw one production character sprite sheet with transparent background. Exactly two fully separated distinct large sprites placed side by side, no overlap, each at same baseline, generous transparent gap and margins on every edge. Left cell: solo cute adult pixel art farmer SEATED seen rear and slightly from the left, facing diagonally RIGHT toward a pond, tan straw hat with burgundy band, indigo overalls, cream sleeves, brown daypack, small left hand and right hand together extending forward slightly (empty hand, no fishing rod at all), both feet visible, poised to catch fish. Right cell: a smaller seated orange and cream foxlike Corgi with pointy ears, facing right, tail sweeping left, same slightly rear three-quarter view. Cozy indie fantasy pixel art with handsome limited palette, dark contours, deliberate 1–3 pixel clusters, golden dusk rim light on edges, no soft shading blur. Keep limbs neat. They will be drawn tiny in a cinematic hand-pixeled outdoor portrait. No platform, scenery, ground, shadows outside the characters, grid, labels, borders, UI, lettering or watercolor; just the two clearly separated sprites.
```

</details>
