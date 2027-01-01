# Lộ trình nhập môn Nhật và Đức

Migration `20261231032221_SeedIntroductoryCurriculum` bổ sung nội dung vào cấu trúc curriculum hiện có. Dữ liệu được biên soạn trong `src/Infrastructure/Persistence/Seeding/Curriculum/courses.json`, đóng gói vào assembly Infrastructure và kiểm tra bằng factory Domain khi tạo EF model. Không tải nội dung hoặc gọi AI lúc chạy migration.

## Phạm vi

| Nội dung | Nhật (`ja`) | Đức (`de`) | Tổng |
| --- | ---: | ---: | ---: |
| Khóa học, code `intro` | 1 | 1 | 2 |
| Nhóm bài | 8 | 8 | 16 |
| Bài học | 25 | 24 | 49 |
| Hoạt động | 166 | 171 | 337 |
| Bản dịch course/unit/lesson | 68 | 66 | 134 |

Mỗi course, unit và lesson có tiêu đề cùng mô tả/mục tiêu bản ngữ, Việt và Anh. 134 bản dịch gồm 4 course translation, 32 unit translation và 98 lesson translation. Tất cả có version 1, dấu thời gian UTC cố định `2026-12-20T00:00:00Z`, published ngay khi migration thành công.

| Thứ tự | Unit code | Nội dung | Bài Nhật | Bài Đức |
| ---: | --- | --- | ---: | ---: |
| 1 | `script-and-sounds` | Chữ viết và âm thanh | 4 | 3 |
| 2 | `introductions` | Chào hỏi và giới thiệu | 3 | 3 |
| 3 | `numbers-and-contact` | Số đếm và thông tin cá nhân | 3 | 3 |
| 4 | `time-and-routine` | Thời gian và sinh hoạt | 3 | 3 |
| 5 | `family-and-home` | Gia đình và nhà ở | 3 | 3 |
| 6 | `food-and-shopping` | Ăn uống và mua sắm | 3 | 3 |
| 7 | `travel` | Đi lại và chuyến đi | 3 | 3 |
| 8 | `work-and-review` | Công việc và ôn tập | 3 | 3 |

Khóa Nhật có Hiragana, Katakana, biến âm và nhịp âm. Khóa Đức có bảng chữ hoa/thường, nguyên âm/umlaut, phụ âm và trọng âm. Phần tập viết trong lộ trình chọn chữ đại diện để bắt đầu; danh mục bảng chữ và mẫu viết đầy đủ vẫn truy cập qua API tương ứng.

Mỗi ngôn ngữ dùng cả 12 loại hoạt động hiện hỗ trợ. Cả 7 chủ đề (`numbers`, `age`, `phone-numbers`, `calendar`, `clock-time`, `counting`, `money-and-prices`) đều có học, luyện nhận biết và nghe. Cả 10 bài đọc được gắn vào tình huống tương ứng, mỗi bài có đọc và luyện hiểu. Ngữ pháp, chủ đề và đọc hiểu đều có hoạt động học đứng trước hoạt động luyện cùng nguồn trong bài.

Đây là lộ trình nhập môn của bộ nội dung hiện tại; không gắn nhãn CEFR, không cam kết đủ một kỳ thi. Thứ tự là hướng dẫn học, chưa khóa bài theo prerequisite. Việc hoàn thành lesson, tiếp tục bài đang học và tiến độ curriculum cá nhân có trong [learning-lessons-api.md](learning-lessons-api.md). Các module luyện riêng đã có vẫn lưu kết quả theo API của chúng.

## Chạy BE

Tại root `backend`, dùng cấu hình DB và R2/user-secrets hiện có:

```bash
# Áp dụng các migration chưa chạy, gồm nội dung lộ trình.
dotnet ef database update --project src/Infrastructure --startup-project src/Api -- --environment Development

# Cần khi audio chưa được upload/gắn URL. Dùng initializer đã có.
dotnet run --project src/Api --launch-profile http -- --initialize-foundation-audio

# Khởi động API bình thường.
dotnet run --project src/Api --launch-profile http
```

Migration chỉ chèn bảy bảng curriculum, không sửa nội dung nguồn, audio URL, tài khoản, profile hoặc tiến độ. Chạy database update lần nữa không chèn trùng hay tăng version. Không có runtime seeder chạy lại trên mỗi request/startup. Nếu một DB đã tự biên soạn course `intro` ở cùng ngôn ngữ nhưng dùng ID khác, migration sẽ báo unique conflict và rollback transaction; cần backup rồi đối chiếu nội dung trước khi áp dụng, không tự ghi đè.

Các hoạt động nghe xuất hiện ngay, nhưng `isAvailable` phụ thuộc pool câu có audio URL. DB mới chỉ chạy migration trả `InsufficientQuestions` cho nghe. Sau khi audio initializer hoàn tất, API tự đọc trạng thái mới. Tập viết cần template published phù hợp; grammar/reading cần câu hỏi và bản dịch hiện hành. FE phải dùng trạng thái do BE trả, không suy đoán từ việc activity tồn tại. Xem [khởi tạo audio](foundation-audio-seeding.md).

## FE kết nối

Dùng API curriculum hiện có, bearer access token và `locale=vi`:

```http
GET /api/v1/languages/ja/learning-courses?locale=vi
GET /api/v1/languages/ja/learning-courses/intro/units?locale=vi
GET /api/v1/languages/ja/learning-courses/intro/units/script-and-sounds/lessons?locale=vi
GET /api/v1/languages/ja/learning-courses/intro/units/script-and-sounds/lessons/hiragana-basics/activities?locale=vi
```

Với Đức, dùng `de`, cùng course code `intro`; bài đầu ở unit `script-and-sounds` là `alphabet-basics`. Đọc code/ID và thứ tự từ response, đi tiếp bằng `nextCursor`; danh sách activity mặc định 20 phần tử, tối đa 100. Không hardcode tiêu đề, số bài hay danh sách chữ phía FE.

Khi mở một activity, dùng `kind`, `bindings`, `source.code`, `source.relatedCode`, `source.templateId` và readiness để điều hướng đến API/module sẵn có. Không cần endpoint riêng cho seed. Giữ ID dạng string khi truyền qua JavaScript. Chi tiết response và dispatcher cho đủ 12 loại nằm trong [curriculum-api.md](curriculum-api.md).

## ID và bảo toàn dữ liệu

Dùng Snowflake generator dành riêng 1023, hai millisecond +24/+25 sau allocation Nhật gốc. Base Nhật `1563703640168853504`, Đức `1563703640173047808`. Khóa ổn định, không phụ thuộc thứ tự mảng JSON:

- Course: base + 1; dịch course: +10..11.
- Unit key 1..20: +100+key; dịch unit: +200+(key−1)×2+localeOffset.
- Lesson key 1..60, duy nhất trong course: +400+key; dịch lesson: +500+(key−1)×2+localeOffset.
- Activity key 1..40, duy nhất trong lesson: +1000+(lessonKey−1)×40+(activityKey−1).

Không đổi key/code của nội dung đã phát hành để đổi thứ tự. Mọi sửa đổi seed tiếp theo phải tạo migration riêng, cập nhật version/bản dịch nhất quán. Loader kiểm tra key/code, allocation, locale bắt buộc và liên kết nguồn theo ngôn ngữ, nghĩa từ hoặc cặp bảng chữ/ký tự; factory Domain kiểm tra invariant.

Down khóa bảy bảng trong cùng transaction rồi so sánh toàn bộ hàng seed với snapshot cố định của migration. Từ chối nếu seed bị sửa, mất, chuyển liên kết hoặc có unit/lesson/activity/bản dịch mới dưới khóa seed. Khi nguyên vẹn, chỉ xóa hai course seed và cascade phần con; course tự biên soạn độc lập vẫn còn. Snapshot rollback không tham chiếu helper seed có thể thay đổi sau này. Migration cấu trúc trước đó vẫn có guard riêng trước khi xóa bảng.

## Kiểm thử

```bash
# Domain + EF model/seed, không cần DB.
dotnet run --project tests/Curriculum.Tests

# PostgreSQL/Kestrel thật trên DB riêng ban đầu rỗng, đúng tên curriculum_tests.
CURRICULUM_TEST_DATABASE="Host=localhost;Port=55450;Database=curriculum_tests;Username=curriculum;Password=curriculum-test-only" dotnet run --project tests/Curriculum.Tests
```

Bộ test xác nhận đủ lesson/activity/locale, Snowflake không trùng mọi seed cũ, thứ tự học trước luyện, migration chỉ insert curriculum, conflict rollback nguyên tử, chạy lại không trùng, bảo toàn mọi bảng nguồn/cá nhân, GET toàn bộ lộ trình qua phân trang Việt/Anh, readiness khi thiếu/có audio và rollback có bảo vệ. Kiểm tra migration cấu trúc và API contract cũ chạy riêng với fixture schema-only để giữ các ca catalog rỗng, phân trang và publication.

Kết quả xác minh sau khi bổ sung seed, trên PostgreSQL 17 cô lập:

- Curriculum.Tests: 2663 kiểm tra Domain/model/seed/PostgreSQL/API thành công.
- Reading.Tests: 1414 kiểm tra hồi quy thành công, gồm chặn xóa passage đang được curriculum tham chiếu và cascade khi gỡ các module tham chiếu sau đó.
- ReadingPractice.Tests: 500 kiểm tra hồi quy thành công.
- Build toàn solution: 0 lỗi, 17 warning NU1903 từ dependency Microsoft.Bcl.Cryptography 10.0.2 hiện có ở các project.

Chỉ áp dụng migration và giả lập URL audio trên database test riêng; chưa cập nhật DB ứng dụng hoặc upload lên R2 của môi trường triển khai. Chạy các lệnh BE ở trên để áp dụng vào môi trường của bạn.
