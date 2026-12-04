# Thời gian và lịch

Bản hiện tại đã bổ sung thêm bốn chủ đề đời sống, bài luyện ngữ pháp và audio.
Xem [seed-completion.md](seed-completion.md) cho tổng số hiện tại và lệnh BE đầy đủ.

Chủ đề `calendar` và `clock-time` có sẵn cho `ja` và `de`, kế tiếp `numbers`.
Nội dung dùng lại LearningTopics, Vocabulary và Pronunciation hiện có trong bốn layer.
Đợt này bổ sung seed và migration. Không phát sinh bảng, controller, repository hoặc endpoint mới.

## Nội dung được cung cấp

| Chủ đề | Mỗi ngôn ngữ | Phạm vi |
| --- | --- | --- |
| `calendar` | 69 mục, 6 quy tắc | 7 thứ, 12 tháng, ngày 1–31, 7 từ/cụm ngày tương đối, 6 năm, 3 ngày đầy đủ, 3 câu hỏi |
| `clock-time` | 98 mục, 6 quy tắc | Giờ 0–23, phút 0–59, 8 giờ ghép, 4 mẫu hỏi/khoảng giờ, 2 từ chỉ buổi trong ngày |

Các tập thứ/tháng/ngày/giờ/phút có đủ giá trị trong phạm vi trên. Năm, ngày và giờ ghép
là ví dụ đại diện. Nội dung này phục vụ học cách đọc, không phải bộ chuyển đổi ngày giờ
tùy ý hoặc bộ kiểm tra tính hợp lệ của ngày. Bảng ngày 1–31 không có nghĩa tháng nào cũng có 31 ngày.

Nội dung Nhật giải thích cách đọc theo ngữ cảnh, gồm 四月（しがつ）, 四日（よっか）,
四時（よじ）, 十四日（じゅうよっか）, 二十日（はつか）, 二十四日（にじゅうよっか）,
năm kết thúc bằng 4, và biến âm với 分. Các dạng phút với じっぷん, よんふん và はちふん
được khai báo rõ trong alternativeReadings của mục tương ứng.

Nội dung Đức bao gồm số thứ tự của ngày, cách đọc năm, am/im/um, ein Uhr và eins ở phần phút,
hệ 24 giờ, nach/vor và halb. Các mục ngày Đức dùng khung `Heute ist der …`, nên đáp án
có `der erste`, `der zweite`… . Quy tắc giải thích đuôi khác khi dùng `am ersten Mai`.
`halb drei` là 02:30 hoặc 14:30 theo ngữ cảnh; mục 14:30 dùng ngữ cảnh chiều.
Các cách nói vùng miền khác chưa được liệt kê làm đáp án.

## Nguồn và biên tập

Giải thích Việt/Anh được viết riêng cho ứng dụng, đối chiếu các tài liệu sau.

- [Irodori Starter, bài 9 của Japan Foundation](https://www.irodori.jpf.go.jp/assets/data/starter/pdf/X_L09.pdf) về giờ và sinh hoạt.
- [Danh mục bài Irodori Starter](https://www.irodori.jpf.go.jp/starter/pdf.html), bài 12 về ngày tháng.
- [Danh sách từ Irodori Starter](https://www.irodori.jpf.go.jp/assets/data/wordlist_X.pdf) về cách đọc và các biến thể.
- [Tokyo University of Foreign Studies, phút và 半](https://www.coelang.tufs.ac.jp/modules/ja/gmod/contents/explanation/019.html).
- [Goethe A1 Wortliste, trang 6–7](https://www.goethe.de/pro/relaunch/prf/es/A1_SD1_Wortliste_02.pdf) về ngày, năm, giờ, thứ và tháng.

Đây là nội dung đã đối chiếu nguồn, chưa có vòng thẩm định độc lập của giáo viên.
Audio của nguồn cũ được giữ nguyên. Các mục từ/cụm từ này hiện đã có mapping audio tổng hợp offline.
Migration không tải file hoặc gọi R2; chạy initializer để upload và gắn URL.
FE chỉ hiển thị nút phát khi audioUrl có giá trị.

## Seed, ID và dữ liệu cũ

Các tổng dưới đây mô tả riêng trạng thái sau migration Thời gian và lịch;
tổng hiện tại sau đợt hoàn thiện được ghi trong seed-completion.md.

- Thêm 4 topic, 8 topic translation, 334 item, 24 rule link.
- Tái sử dụng 52 vocabulary entry. Thêm 282 entry, 282 sense, 564 sense translation.
- Thêm 24 pronunciation rule và 48 rule translation, gồm 6 nhóm cho mỗi topic/ngôn ngữ.
- Toàn catalog hiện có 770 entry, 772 sense, 1544 sense translation và 60 pronunciation rule.
- Nhật có 400 entry, 402 sense, 804 sense translation. Đức có 370 entry, 370 sense, 740 sense translation.
- Mỗi ngôn ngữ có 3 topic, 225 item, 18 topic rule link và 30 pronunciation rule.

Factory Domain kiểm tra ngôn ngữ của topic/source khi tạo liên kết; repository tiếp tục lọc
language và trạng thái xuất bản của nguồn. Các ràng buộc FK/unique/length/version/timestamp
của LearningTopics vẫn áp dụng. Migration chỉ InsertData, không sửa nguồn đã phát hành,
audio đã nhập hoặc tiến độ người học.

Seed dùng generator Snowflake 1023, với allocation riêng cho từng topic. Key được ghi tường minh
và không được đổi khi sắp xếp nội dung. Các khoảng trống của SortOrder là chủ ý để giữ ID ổn định.

| Allocation | Base ID | Offset millisecond |
| --- | --- | --- |
| Nhật, calendar | 1563703640101744640 | +8 |
| Đức, calendar | 1563703640105938944 | +9 |
| Nhật, clock-time | 1563703640110133248 | +10 |
| Đức, clock-time | 1563703640114327552 | +11 |

Mỗi allocation dùng topic +0, translations +1/+2, items +100+key, rule links +400+key,
entry +1000+key, sense +1200+key, sense translations +1400/+1600+key,
rules +2000+key và rule translations +2100+2×key/+2101+2×key.
Timestamp cố định `2026-12-02T00:00:00Z`, version bắt đầu 1.

## Ghép API phía FE

Contract đầy đủ nằm trong [learning-topics-api.md](learning-topics-api.md).
Prefix là `/api/v1/languages/{languageCode}/learning-topics`, yêu cầu Bearer JWT.

1. Gọi GET `?locale=vi`, render topic theo `sortOrder` từ response. Code lần lượt là
   `numbers`, `calendar`, `clock-time`; tránh giới hạn danh sách topic ở phía FE.
2. Khi mở chủ đề, gọi GET `/{topicCode}?locale=vi` để hiển thị giới thiệu và các quy tắc.
3. Gọi GET `/{topicCode}/items?pageSize=100`. Nếu `nextCursor` có giá trị, tiếp tục tải
   bằng `after` được URL-encode. Render `displayText`, `term`, `reading` và các biến thể.
4. POST `/{topicCode}/practice` với `{ "questionCount": 10 }`. FE giữ câu hỏi, options,
   itemId, version, vocabularyVersion và lựa chọn người dùng.
5. POST `/{topicCode}/practice/check` với 5–10 đáp án. Hiển thị expectedAnswer,
   alternativeReadings và tổng kết quả từ server. Khi 409, tải lại bài vì nội dung đã đổi.

Các đường dẫn áp dụng chung cho cả `ja` và `de`, ví dụ
`/api/v1/languages/de/learning-topics/calendar/items?pageSize=100`.
Title/introduction/rules dùng locale request, fallback en. DisplayText của seed là nhãn
song ngữ Việt/Anh hoặc giá trị số/ISO; nó không đổi theo locale. Giữ nguyên dữ liệu này khi
render, không phân tích chuỗi để suy luận ID hay đáp án. ID luôn được giữ dạng string.

API phát bài và chấm bài là bài tự kiểm tra, trả kết quả trực tiếp. Chưa có session/history
hoặc tiến độ cá nhân của LearningTopics. Không dùng kết quả này để cấp thưởng hoặc xác nhận
hoàn thành bắt buộc. Các API không ghi DB, không cần transaction ghi hay round-trip tới AI.
Các request có dữ liệu cần một query nội dung; danh sách rỗng có thể cần query tồn tại thứ hai.
Giữ auth, rate limit, no-store, giới hạn body 8 KiB và ProblemDetails của API hiện có.

## Migration và triển khai

Migration `20261202121556_AddTimeAndCalendarLearningTopics` nằm sau
`20261202113624_AddNumberLearningTopics`.

### Chạy BE trên máy development

Mở terminal tại thư mục `backend`, nơi có `RealityLoop.slnx`. Nếu API trước đó đã chạy được
và đã có user-secrets, giữ cấu hình đó. Dừng tiến trình API đang chạy rồi thực hiện hai lệnh sau.

```bash
dotnet ef database update --project src/Infrastructure --startup-project src/Api -- --environment Development
dotnet run --project src/Api --launch-profile http
```

Lệnh đầu build project và áp dụng tất cả migration còn thiếu vào DB được cấu hình trong
`ConnectionStrings:Database`. Tham số `--environment Development` giúp startup project nạp
user-secrets development. Lệnh này thêm cả dữ liệu Numbers, calendar và clock-time nếu các
migration tương ứng chưa được chạy. Không cần chạy lệnh seed riêng. Chạy lại khi đã cập nhật
đủ sẽ không chèn thêm bản sao dữ liệu seed.

Lệnh thứ hai khởi động API ở `http://localhost:5285`. Chạy API thông thường không tự cập nhật DB.
Nếu đang chạy qua Docker hoặc service, restart bản build/deployment của API sau khi migration thành công.

Nếu là lần đầu cài môi trường, cần .NET SDK 10, PostgreSQL đang chạy, restore và công cụ EF 10.

```bash
dotnet restore RealityLoop.slnx
dotnet tool install --global dotnet-ef --version 10.0.12
```

Chỉ chạy `tool install` nếu máy chưa có dotnet-ef. Kiểm tra công cụ bằng `dotnet ef --version`.
Nếu chưa cấu hình DB, đặt connection string thật một lần, thay các giá trị mẫu.

```bash
dotnet user-secrets set 'ConnectionStrings:Database' 'Host=localhost;Port=5432;Database=reality_loop;Username=admin;Password=YOUR_PASSWORD' --project src/Api
```

Các cấu hình OAuth/JWT, khóa mã hóa AI và R2 hiện có vẫn cần hợp lệ để API khởi động.
Hướng dẫn cấu hình ban đầu nằm tại [README, Cấu hình và chạy](../README.md#cấu-hình-và-chạy).
Hai chủ đề mới không yêu cầu thêm appsettings, secret, AI provider hoặc thao tác upload audio.

### Xác nhận đã triển khai

Đăng nhập để có access token, rồi gọi discovery, ví dụ bằng curl.

```bash
curl 'http://localhost:5285/api/v1/languages/ja/learning-topics?locale=vi' \
  -H 'Authorization: Bearer YOUR_ACCESS_TOKEN'
curl 'http://localhost:5285/api/v1/languages/de/learning-topics?locale=vi' \
  -H 'Authorization: Bearer YOUR_ACCESS_TOKEN'
```

Bộ seed trả ba topic `numbers`, `calendar`, `clock-time` cho mỗi ngôn ngữ. Trả 401 nghĩa là
cần access token còn hiệu lực. Dùng DB client có sẵn để kiểm tra lịch sử migration và số lượng seed.

```sql
SELECT "MigrationId"
FROM "__ef_migrations_history"
WHERE "MigrationId" IN (
    '20261202113624_AddNumberLearningTopics',
    '20261202121556_AddTimeAndCalendarLearningTopics'
)
ORDER BY "MigrationId";

SELECT l.code AS language, t.code AS topic, count(i.id) AS item_count
FROM learning_topics t
JOIN languages l ON l.id = t.language_id
LEFT JOIN learning_topic_items i ON i.learning_topic_id = t.id
WHERE l.code IN ('ja', 'de')
GROUP BY l.code, t.code
ORDER BY l.code, t.code;
```

Kết quả seed mong đợi cho mỗi ngôn ngữ là numbers 58, calendar 69, clock-time 98.
Nếu log migration báo lỗi kết nối hoặc mật khẩu DB, kiểm tra `ConnectionStrings:Database`
và PostgreSQL trước. Nếu API lỗi validation khi khởi động, đọc tên option trong log và cập nhật
secret tương ứng theo README. Không cần xóa DB hoặc tạo lại dữ liệu.

### Transaction và trạng thái thực tế

Migration đã được thiết kế để chạy trong transaction EF mặc định. Down xóa liên kết chủ đề
trước nguồn được thêm. Nếu vocabulary sense mới đã được tiến độ người học tham chiếu,
FK RESTRICT chặn Down và transaction phục hồi các thay đổi của migration này.
Rollback qua nhiều migration có thể đã commit các migration Down trước khi một bước cũ bị chặn.

Chưa chạy migration vào DB ứng dụng. Cấu hình connection string trong repository là giá trị mẫu.
Frontend ở workspace riêng chưa được thay đổi trong đợt backend này. Cần ghép theo luồng trên,
kiểm tra bằng tài khoản thật và bổ sung audio sau khi có bản ghi được phép sử dụng.

## Kiểm thử

Runner `tests/LearningTopics.Tests` kiểm tra module Numbers cũ cùng calendar/clock-time mới.
DB test phải trống, biệt lập và có tên `learning_topics_tests`.

```bash
dotnet build RealityLoop.slnx --no-restore -m:1 -p:UseSharedCompilation=false
LEARNING_TOPICS_TEST_DATABASE='Host=localhost;Database=learning_topics_tests;Username=postgres;Password=TEST_ONLY' \
  dotnet tests/LearningTopics.Tests/bin/Debug/net10.0/LearningTopics.Tests.dll
```

Các kiểm tra mới xác minh phạm vi nội dung, cách đọc ngoại lệ, nâng cấp giữ nguyên dữ liệu cũ,
Snowflake không trùng, Up/Down/reapply, rollback bị chặn khi có tiến độ người học, phân trang,
locale fallback, toàn bộ cách đọc chính qua HTTP, biến thể, nguồn ẩn, cross-topic 404,
revision 409 và query budget.

Kết quả ngày 2026-12-02 trên PostgreSQL 17 biệt lập.

- LearningTopics.Tests vượt qua 1274 kiểm tra Domain/EF/PostgreSQL/HTTP.
- Vocabulary.Tests vượt qua 382 kiểm tra hồi quy.
- Grammar.Tests vượt qua 8487 kiểm tra catalog và HTTP Nhật/Đức.
- Build toàn solution thành công, 0 lỗi. Còn 4 cảnh báo NU1900 do môi trường không truy cập
  được metadata kiểm tra lỗ hổng từ NuGet. Lần build này không biên dịch lại mã OAuth đang có.
- Migration có 1570 dòng InsertData, không có UpdateData hoặc thay đổi schema.
- Migration Up/Down và reapply đã chạy trên DB test; DB ứng dụng chưa được cập nhật.
