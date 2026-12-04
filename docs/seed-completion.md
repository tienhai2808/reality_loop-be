# Bộ dữ liệu học nền tảng

Đợt `20261203035634_CompleteFoundationalLearningContent` hoàn thiện các phần thiếu đã rà
trong module hiện có. Giữ bốn layer, dùng các model/API đã có, thêm dữ liệu và mở rộng
khởi tạo audio. Không thêm bảng hoặc endpoint mới.

## Dữ liệu hiện tại

| Nội dung | Nhật | Đức | Tổng |
| --- | --- | --- | --- |
| Điểm ngữ pháp | 50 | 50 | 100 |
| Câu luyện ngữ pháp | 500 | 500 | 1000 |
| Bản dịch câu luyện | 1000 | 1000 | 2000 |
| Chủ đề cơ bản | 7 | 7 | 14 |
| Mục tra cứu chủ đề | 502 | 498 | 1000 |
| Quy tắc phát âm/cách đọc | 54 | 54 | 108 |
| Vocabulary entry | 667 | 633 | 1300 |
| Vocabulary sense | 669 | 633 | 1302 |
| Bản dịch nghĩa từ | 1338 | 1266 | 2604 |
| Cách đọc bảng chữ có audio | 208 | 60 | 268 |
| Ví dụ phát âm có audio | 60 | 60 | 120 |
| Vocabulary entry có mapping audio | 667 | 633 | 1300 |

Mỗi điểm ngữ pháp có đúng 10 câu, đủ hướng dẫn/giải thích Việt và Anh. Bổ sung 300 câu Nhật
và 400 câu Đức cho toàn bộ 70 điểm trước đó chưa có bài. Câu giữ một chỗ trống, bốn lựa chọn
và một đáp án theo yêu cầu của đề. Hướng dẫn và gợi ý làm rõ dạng động từ, cách, ngôi, thời
hoặc ý nghĩa cần chọn. Ngữ cảnh mới có nhiều động từ, chủ ngữ và tình huống thay vì chỉ đổi tên người.
Các câu đã phát hành giữ nguyên ID, prompt, lựa chọn và bản dịch.

Entry gồm từ đơn, số, ngày, giờ và cụm câu. Tổng 1300 entry không có nghĩa là 1300 từ đơn
khác nhau thuộc mọi chủ đề giao tiếp. Phạm vi là bộ nền tảng đã chọn của ứng dụng.

## Các chủ đề cơ bản

Mỗi chủ đề có sáu quy tắc cùng giới thiệu Việt/Anh. Discovery trả code theo thứ tự dưới đây.

| Code | Nhật | Đức | Phạm vi |
| --- | --- | --- | --- |
| `numbers` | 58 | 58 | Số nền tảng, ví dụ ghép số và ngoại lệ |
| `calendar` | 69 | 69 | 7 thứ, 12 tháng, ngày 1–31, năm và mẫu hỏi |
| `clock-time` | 98 | 98 | Giờ 0–23, phút 0–59, ví dụ ghép giờ |
| `money-and-prices` | 36 | 32 | Giá JPY/EUR, tiền lẻ và mẫu hỏi/thanh toán |
| `age` | 104 | 104 | Đủ tuổi 0–100 và mẫu hỏi/sinh nhật |
| `phone-numbers` | 31 | 31 | 10 chữ số, chuỗi ngắt nhóm và mẫu hỏi/xác nhận |
| `counting` | 106 | 106 | 10 nhóm đếm, đủ 1–10 cho từng nhóm, 6 mẫu hỏi/đáp |

Nhóm đếm Nhật gồm vật chung với つ, người 人, vật dài 本, vật mỏng 枚, vật nhỏ 個,
con vật nhỏ 匹, máy/xe 台, sách 冊, cốc/chén 杯 và số lần 回. Có các dạng ひとり/ふたり,
よにん, いっぽん/さんぼん, いっぴき/さんびき, いっぱい/さんばい và biến âm ở 6/8/10.
十 trong nhóm vật chung dùng とお, có vocabulary source riêng với số đếm 十（じゅう）.
Việc tái sử dụng source đối chiếu cả term và reading để không làm mất cách đọc theo ngữ cảnh.

Nhóm Đức gồm đơn vị Stück, người, táo, sách, cốc thủy tinh, chai, tách, xe, con vật và tờ giấy.
Giữ ein/eine và số nhiều như Äpfel/Bücher/Gläser; Stück và Blatt Papier dùng nghĩa đơn vị đếm.
Tuổi một là ein Jahr alt; tuổi 20 Nhật dùng はたち với biến thể được liệt kê.

Giá tiền, chuỗi điện thoại và lượng từ là tập ví dụ nhập môn, không phải mọi giá trị có thể có.
Số điện thoại dài là chuỗi luyện tập, không dùng làm số liên hệ thật. Không thêm dữ liệu riêng
của người dùng hoặc tạo tiến độ/lịch sử giả. Các nhóm số có quy tắc giải thích cách ghép thêm.

## Audio và nguồn

Có **1491 MP3**, gồm **101 bản ghi người thật đã có** và **1390 file tổng hợp offline**.
Nhật có 803 file, Đức có 688 file. Tổng khoảng 20,33 MiB. Toàn bộ 268 reading bảng chữ,
120 pronunciation example và 1300 vocabulary entry có đúng một mapping audio.
Một file có thể phục vụ nhiều ID khi nội dung nói khớp. Audio của từ không được ghép từ các
file tên chữ cái. Các biến thể đáp án vẫn được liệt kê; mapping audio là cách đọc chính của nguồn.

- Giữ nguyên bytes, tác giả, giấy phép và ID mapping của 101 bản ghi Wikimedia hiện có.
- Nhật dùng Open JTalk, NAIST dictionary và voice NIT ATR503 M001. Voice theo CC BY 3.0.
  Ghi đầy đủ credit HTS Working Group, Nagoya Institute of Technology và Tokyo Institute of Technology.
- Đức dùng eSpeak NG `de`, tốc độ 145 từ/phút. Engine theo GPL 3.0-or-later; các file tổng hợp
  mới của RealityLoop được cung cấp theo CC0. Không đóng gói binary engine vào API.
- File tổng hợp có `sourceKind: synthetic`, `spokenText`, `engine`, tác giả, license/source URL,
  kích thước và SHA-256 trong manifest. ID3 chứa nhãn synthetic, credit và license để metadata
  vẫn đi cùng khi tải MP3. R2 object metadata cũng ghi `source-kind`, nguồn và giấy phép.
- Các manifest ở `Seeding/Japanese/Audio/manifest.json` và `Seeding/German/Audio/manifest.json`.
  File giấy phép nguồn voice/engine nằm cùng thư mục. FE phân phối audio cần giữ/hiển thị
  attribution và liên kết nguồn theo giấy phép. Không mô tả toàn bộ bundle là bản ghi người thật.

Tham khảo [Open JTalk](https://open-jtalk.sourceforge.net/),
[giấy phép voice NIT ATR503 M001](https://sources.debian.org/src/hts-voice-nitech-jp-atr503-m001/1.05-1/README/),
[eSpeak NG](https://github.com/espeak-ng/espeak-ng) và [điều khoản output của GPL](https://espeak.sourceforge.net/license.html).
Nội dung ngôn ngữ đối chiếu [TUFS](https://www.coelang.tufs.ac.jp/mt/ja/gmod/),
[Irodori](https://www.irodori.jpf.go.jp/starter/pdf.html),
[bảng lượng từ của dự án JYL](https://www.kodomo-kotoba.info/pdf/Goi_Reference_data09.pdf),
[IDS grammis](https://grammis.ids-mannheim.de/) và các nguồn đã ghi trong tài liệu Nhật/Đức.
Kiểm thử kỹ thuật không thay thế vòng giáo viên nghe và thẩm định độc lập.

## Lệnh BE cần chạy

Mở terminal ở root `backend`. Giữ user-secrets DB và R2 đang dùng nếu đã cấu hình đúng.

```bash
# 1. Cập nhật DB và thêm toàn bộ nội dung mới.
dotnet ef database update --project src/Infrastructure --startup-project src/Api -- --environment Development

# 2. Upload/xác minh audio trên R2 và gắn URL vào DB. Chạy xong sẽ thoát.
dotnet run --project src/Api --launch-profile http -- --initialize-foundation-audio

# 3. Chạy API.
dotnet run --project src/Api --launch-profile http
```

Migration chỉ thêm dữ liệu DB. Chạy migration một mình không upload file hoặc gắn URL audio.
Chế độ initialize cũng gọi MigrateAsync nên có thể chạy trực tiếp bước 2 nếu muốn cập nhật cả
DB lẫn audio bằng một lệnh. Khởi động API thông thường không tự chạy các bước này.

Nếu thiếu `dotnet-ef`, cài một lần bằng `dotnet tool install --global dotnet-ef --version 10.0.12`.
Máy mới cần .NET SDK 10 và `dotnet restore RealityLoop.slnx`.

R2 cần ServiceUrl, BucketName, AccessKeyId, SecretAccessKey và public bucket root. Public URL
khác endpoint S3. Không cần custom domain. Với lựa chọn r2.dev hiện tại, mở bucket trong
Cloudflare → Settings → Public Development URL → Enable, copy URL hiển thị rồi đặt một lần.

```bash
dotnet user-secrets set 'FoundationAudioSeed:PublicBaseUrl' 'https://pub-YOUR_BUCKET_ID.r2.dev' --project src/Api
```

Không suy ra URL này từ ServiceUrl. Xem [cấu hình audio/R2](foundation-audio-seeding.md) để cấu hình
credentials và public access. Chế độ khởi tạo chỉ cần DB/R2/public URL, không cần khóa AI hoặc OAuth.
Các file được đóng gói trong assembly Infrastructure nên server không cần cài TTS, Python hay FFmpeg.

Sau khởi tạo thành công, kiểm tra trên DB ứng dụng bằng DB client.

```sql
SELECT "MigrationId" FROM "__ef_migrations_history"
WHERE "MigrationId" = '20261203035634_CompleteFoundationalLearningContent';

SELECT 'writing_readings' AS target, count(*) AS total,
       count(audio_url) AS with_audio FROM writing_system_item_readings
UNION ALL
SELECT 'pronunciation_examples', count(*), count(audio_url) FROM pronunciation_examples
UNION ALL
SELECT 'vocabulary_entries', count(*), count(audio_url) FROM vocabulary_entries;
```

Với bộ seed chưa có nội dung ngoài, total/with_audio lần lượt là 268/268, 120/120, 1300/1300.
URL tùy chỉnh đã có được giữ nguyên và vẫn tính là có audio.

Đợt này đã áp dụng migration và khởi tạo audio trên DB/S3 giả lập phục vụ kiểm thử.
**Chưa chạy migration hoặc upload vào DB/bucket thật của bạn.**

## Toàn vẹn dữ liệu và hiệu năng

Migration chỉ INSERT 4986 dòng. Các schema, FK, unique/CHECK và index hiện tại được tái sử dụng.
IDs dùng Snowflake generator 1023. Exercise mới dùng millisecond +12/+13, question offset
0–299/0–399 và translation +1000+2×key/+1001+2×key. Tám topic dùng millisecond +14 đến +21;
base cụ thể nằm trong `scripts/seed-content/everyday-topics.json` và file C# được sinh từ đó.
Topic allocation dùng +0, translations +1/+2, item +100+key, link +500+key, entry +1000+key,
sense +1400+key, nghĩa vi/en +1800/+2200+key, rule +3000+key,
bản dịch rule +3100+2×key hoặc +3101+2×key.
Key được ghi tường minh, không suy ra lại từ vị trí trong mảng. Timestamp là `2026-12-03T00:00:00Z`.

Up/Down chạy trong transaction EF. Nếu câu hỏi mới đã thuộc một lượt luyện hoặc từ mới đã được
người học theo dõi, FK RESTRICT chặn Down và phục hồi các thay đổi của migration này. Các migration
đã Down thành công trước đó trong một rollback nhiều bước có thể đã commit.

Audio initializer kiểm tra toàn bộ manifest, checksum, target và ngôn ngữ trước khi upload.
Upload tối đa bốn file đồng thời, key theo nội dung, If-None-Match bảo vệ object đã tồn tại.
Upload hoàn tất mới mở transaction DB, lấy advisory lock và khóa reading/example/word theo ID.
Kiểm tra term/reading/code vẫn khớp seed, giữ URL tùy chỉnh và không tăng version khi URL đã đúng.
Cập nhật theo batch JSON, tối đa ba câu UPDATE cho ba loại target; không UPDATE từng dòng.
Nếu nguồn bị sửa, thiếu target, lỗi upload hoặc lỗi concurrency, không ghi URL một phần.
Network R2 được thực hiện trước khi lấy DB locks. Luồng này chỉ chạy lúc triển khai, không ở request học.

## API và FE

Dùng lại [LearningTopics API](learning-topics-api.md) và [GrammarPractice API](grammar-practice-api.md).

- Discovery theo `ja`/`de` trả bảy topic. Dùng code response thay vì giới hạn ba topic ở FE.
- Lấy detail/rules, tải hết items bằng cursor, phát/chấm bài bằng năm endpoint đang có.
- Sau init audio, item trả audioUrl từ VocabularyEntry đã được gắn. Reading bảng chữ và
  ví dụ phát âm trả URL qua contract của module tương ứng. Không tự ghép URL phía FE.
- Grammar options cho mỗi profile Nhật/Đức trả 50 điểm, 500 câu đủ điều kiện theo seed.
  Chọn điểm bất kỳ đều tạo được bài 5–10 câu. API vẫn không lộ đáp án trước khi trả lời.
- Giữ ID dạng string, dùng version từ response. Khi 409 sau cập nhật nội dung/audio, tải lại
  nguồn hoặc phát bài mới theo contract hiện có.
- LearningTopics vẫn là bài tự kiểm tra trực tiếp, chưa có tiến độ/lịch sử riêng. Không thêm
  Mission, frontend hoặc tích hợp AI trong đợt dữ liệu này.

## Bảo trì và kiểm thử

Nguồn biên tập có key cố định nằm trong `scripts/seed-content/grammar-completion.json` và
`scripts/seed-content/everyday-topics.json`. Hai script generate tương ứng sinh C# theo convention seed.
Không đổi key/base đã phát hành khi chỉnh nội dung; sửa dữ liệu phát hành cần version/migration thích hợp.

`tools/ExportSeedCatalog` xuất seed model EF ra JSON, không kết nối DB. Pipeline tạo audio dùng
`scripts/generate-seed-audio.py`, helper ID3 và `scripts/audio-tools.Dockerfile` với phiên bản engine
được ghi rõ. File MP3 và manifest đã đóng gói, không chạy pipeline này khi deploy thông thường.
Muốn bảo trì audio, export model, chạy generator trong container công cụ, rà nội dung/giấy phép,
giữ các bản ghi người thật và kiểm tra hash/mapping trước khi phát hành lại bundle.

```bash
dotnet run --project tools/ExportSeedCatalog -- /tmp/seed-catalog.json
docker build -f scripts/audio-tools.Dockerfile -t realityloop-audio-tools .
docker run --rm --user "$(id -u):$(id -g)" \
  -v "$PWD:/work" -v /tmp/seed-catalog.json:/audio/seed-catalog.json:ro \
  realityloop-audio-tools python3 scripts/generate-seed-audio.py /audio/seed-catalog.json --workers 2
```

Suite mới `SeedCompletion.Tests` kiểm tra toàn bộ graph, mapping/hash MP3, độ phủ, dữ liệu cũ,
FK bảo vệ lịch sử/tiến độ, Up/Down/reapply và phát bài qua HTTP cho đủ 100 điểm ngữ pháp cùng
tám chủ đề mới. DB test phải trống và tên `seed_completion_tests`.

```bash
dotnet build RealityLoop.slnx --no-restore -m:1 -p:UseSharedCompilation=false
SEED_COMPLETION_TEST_DATABASE='Host=localhost;Database=seed_completion_tests;Username=postgres;Password=TEST_ONLY' \
  dotnet tests/SeedCompletion.Tests/bin/Debug/net10.0/SeedCompletion.Tests.dll
```

Kết quả ngày 2026-12-03 trên PostgreSQL 17 biệt lập, với bundle cuối đã gắn ID3 credit.

| Suite | Kiểm tra vượt qua |
| --- | --- |
| SeedCompletion | 2492 |
| Grammar, catalog Nhật/Đức và publish audio S3 giả lập | 8760 |
| GrammarPractice | 962 |
| LearningTopics | 1274 |
| Vocabulary | 382 |
| GrammarProgress | 384 |

Build toàn solution thành công, không có lỗi; còn hai cảnh báo NU1900 do môi trường không
truy cập được metadata kiểm tra lỗ hổng NuGet. Python generators qua kiểm tra cú pháp; sinh lại
seed từ nguồn có key cố định cho cùng kết quả. Toàn bộ MP3 qua kiểm tra header/size/SHA-256 và mapping;
thêm ID3 giữ nguyên MPEG audio frames. Kiểm thử audio gồm URL tùy chỉnh, idempotency, lỗi upload và
nguồn bị sửa trong khi cả ba loại target đang có URL cần cập nhật, bảo đảm không publish một phần.
