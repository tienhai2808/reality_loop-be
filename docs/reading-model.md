# Danh mục đọc hiểu — Domain, DB và seed

Danh mục lưu đoạn văn bằng ngôn ngữ đang học, câu hỏi trắc nghiệm và bản dịch Việt/Anh. Bốn entity nằm trong `Domain/Reading`, mapping và seed thuộc `Infrastructure/Persistence`. Các factory nhận ID từ cơ chế Snowflake hiện có.

Hướng dẫn endpoint, chấm đáp án và ghép FE nằm trong [reading-api.md](reading-api.md).

## Nội dung khởi tạo

Seed gồm 20 đoạn đọc, chia đều 10 đoạn cho Nhật và Đức. Mỗi đoạn có 5 câu hỏi, tổng cộng 100 câu. Mỗi đoạn và câu hỏi có bản dịch `vi` và `en`, tạo 40 passage translation và 200 question translation. Tổng cộng 360 dòng nội dung.

| Nhóm | Mã đoạn ở mỗi ngôn ngữ | Đoạn/ngôn ngữ |
| --- | --- | ---: |
| Giới thiệu bản thân/gia đình | introductions-student, introductions-family | 2 |
| Sinh hoạt và lịch cá nhân | routine-weekday, routine-sunday | 2 |
| Mua sắm và gọi món | shopping-fruit, shopping-cafe | 2 |
| Đi học và đi chơi bằng phương tiện công cộng | travel-bus-to-school, travel-train-day-trip | 2 |
| Công việc và làm thêm | work-flower-shop, work-cafe-shift | 2 |

Các đoạn được biên soạn cho tình huống học tập giả định. Nội dung Nhật và Đức cùng diễn đạt các tình huống đó, với câu hỏi và lựa chọn bằng ngôn ngữ tương ứng. Bản dịch Việt/Anh bao gồm toàn bộ đoạn văn, câu hỏi, lựa chọn và giải thích đáp án. Giá tiền, lịch trình và nhân vật thuộc tình huống học tập.

Mỗi câu có 4 lựa chọn trong seed. Vị trí đáp án được phân bố xác định trên cả bốn index. File nguồn giữ một đoạn trích `evidence` cho mỗi câu để đối chiếu trực tiếp với body. Loader kiểm tra đoạn trích có trong nội dung nguồn. Người biên soạn chịu trách nhiệm về nghĩa của câu hỏi, lựa chọn và bản dịch.

## Các field chung

| Field | DB | Quy ước |
| --- | --- | --- |
| Id | bigint, PK | Caller cấp Snowflake, giá trị dương, ValueGeneratedNever |
| Version | bigint, default1 | EF concurrency token, tăng checked sau mỗi Update |
| CreatedAt | timestamptz, required | Chuyển UTC khi tạo, giữ mốc tạo ban đầu |
| UpdatedAt | timestamptz, required | Chuyển UTC, bằng hoặc sau CreatedAt và lần cập nhật trước |

Constructor và setter được kiểm soát trong Domain. Chuỗi được trim và normalize NFC qua `FoundationContentValidation`. Ngôn ngữ/locale dùng `LanguageTag.Normalize`, tối đa35 ký tự, lowercase và phân tách bằng dấu gạch ngang như `vi`, `en-us`, `zh-hant`.

## ReadingPassage → reading_passages

| Field riêng | DB | Ý nghĩa |
| --- | --- | --- |
| LanguageId | bigint, required FK languages(id) | Ngôn ngữ đích của toàn bộ đoạn đọc |
| Code | varchar(64), required | Mã ổn định, unique trong language |
| Title | varchar(200), required | Tiêu đề bằng ngôn ngữ đích |
| Body | varchar(12000), required | Văn bản Unicode thuần, giữ xuống dòng giữa các đoạn |
| IsPublished | boolean, default false | Trạng thái hiển thị nội dung |
| SortOrder | integer, default0 | Thứ tự trong danh sách ngôn ngữ |

`Create(...)` kiểm tra ID/language dương, code hợp lệ, title/body có nội dung và sort order ≥0. Code bắt đầu bằng chữ ASCII, chỉ gồm chữ, số và dấu gạch ngang, được lowercase khi tạo.

`Update(title, body, isPublished, sortOrder, now)` kiểm tra toàn bộ đầu vào trước khi đổi dữ liệu, tăng Version và UpdatedAt. LanguageId, Code và CreatedAt giữ định danh đã tạo.

## ReadingPassageTranslation → reading_passage_translations

| Field riêng | DB | Ý nghĩa |
| --- | --- | --- |
| ReadingPassageId | bigint, required FK reading_passages(id) | Đoạn gốc |
| PassageVersion | bigint, required, >0 | Revision của đoạn đã dùng khi biên dịch |
| Locale | varchar(35), required | Locale giải thích, unique trong passage |
| Title | varchar(200), required | Tiêu đề bản dịch |
| Body | varchar(12000), required | Bản dịch đầy đủ đoạn văn |
| Notes | varchar(2000), nullable | Ghi chú từ/ngữ pháp hỗ trợ đọc |

`Create(id, passage, locale, title, body, notes, now)` lấy PassageVersion từ passage. Notes trống được chuẩn hóa thành null.

`Update(passage, title, body, notes, now)` xác nhận ID passage, thời gian và nội dung, sau đó ghi nhận revision nguồn mới. Locale và ReadingPassageId là định danh cố định.

## ReadingQuestion → reading_questions

| Field riêng | DB | Ý nghĩa |
| --- | --- | --- |
| ReadingPassageId | bigint, required FK reading_passages(id) | Đoạn chứa thông tin để trả lời |
| PassageVersion | bigint, required, >0 | Revision passage đã dùng để viết câu hỏi |
| Code | varchar(64), required | Mã câu hỏi ổn định, unique trong passage |
| Prompt | varchar(1000), required | Câu hỏi bằng ngôn ngữ đích |
| Options | varchar(250)[], required | 2–4 lựa chọn theo thứ tự ổn định |
| CorrectOptionIndex | integer, required | Index0 của đáp án đúng trong Options |
| IsPublished | boolean, default false | Trạng thái hiển thị câu hỏi |
| SortOrder | integer, default0 | Thứ tự câu hỏi trong passage |

Options được kiểm tra kích thước, phần tử có nội dung, giới hạn250 ký tự và tính duy nhất sau NFC/trim. Phân biệt hoa thường theo convention bài ngữ pháp vì dạng viết tiếng Đức có thể phụ thuộc chữ hoa/chữ thường. Getter trả defensive copy.

`Create(...)` nhận passage và chụp PassageVersion, kiểm tra correct index thực sự nằm trong options và thời gian bằng hoặc sau passage. Prompt là câu hỏi văn bản thông thường.

`Update(passage, prompt, options, correctOptionIndex, isPublished, sortOrder, now)` xác minh parent, validate mọi field trước khi mutate và chụp revision passage hiện tại. Việc sửa prompt, lựa chọn hay đáp án làm tăng Question.Version.

## ReadingQuestionTranslation → reading_question_translations

| Field riêng | DB | Ý nghĩa |
| --- | --- | --- |
| ReadingQuestionId | bigint, required FK reading_questions(id) | Câu hỏi gốc |
| QuestionVersion | bigint, required, >0 | Revision câu hỏi đã được dịch |
| Locale | varchar(35), required | Locale, unique trong question |
| Prompt | varchar(1000), required | Câu hỏi dịch |
| Options | varchar(250)[], required | Bản dịch từng lựa chọn, cùng ánh xạ index với nguồn |
| Explanation | varchar(4000), required | Giải thích đáp án theo nội dung bài |

`Create(...)` và `Update(question, ...)` kiểm tra số lựa chọn bằng câu hỏi gốc, normalize/copy arrays và chụp QuestionVersion. Mỗi vị trí trong mảng bản dịch tương ứng cùng vị trí trong mảng gốc. Đáp án được xác định bằng CorrectOptionIndex của ReadingQuestion.

Khi phát bài có xáo lựa chọn, áp dụng cùng permutation cho các lựa chọn và ánh xạ CorrectOptionIndex. Người dịch giữ nghĩa từng lựa chọn đúng vị trí trong dữ liệu nguồn.

## Revision và tính nhất quán nội dung

Ví dụ passage revision1 có câu hỏi và bản dịch cùng chụp revision1. Sau khi passage tăng lên2, các row phụ thuộc giữ revision nguồn đã ghi nhận để người biên tập có thể đồng bộ nội dung.

Quy trình cập nhật phù hợp gồm sửa passage, cập nhật passage translation/câu hỏi theo passage mới, rồi cập nhật các question translation theo câu hỏi mới. Mỗi lần gọi Update tăng Version của entity đó. Publish và sort order cũng tham gia version theo quy ước Update hiện có.

Khi đọc nội dung hiện hành hoặc phát bài, query cần chọn các row tương thích bằng các điều kiện sau.

```text
question.PassageVersion == passage.Version
passageTranslation.PassageVersion == passage.Version
questionTranslation.QuestionVersion == question.Version
questionTranslation.Options.Length == question.Options.Length
```

Các source version là marker nội dung đã biên soạn/dịch. FK ràng buộc ID parent, còn Domain kiểm tra nguồn và arity lúc Create/Update. Các điều kiện revision trong query cho phép người học nhận bộ nội dung đã đồng bộ. Nếu có writer sửa nội dung đồng thời với lúc phát bài, bước ghi snapshot sau này cần kiểm tra lại revision nguồn trong transaction theo các module practice hiện có.

Locale dùng dữ liệu profile và fallback theo contract API của bước tích hợp. Body canonical thuộc ngôn ngữ học, các body bản dịch phục vụ hỗ trợ giải nghĩa. Tác vụ hiện tại cung cấp danh mục nội dung làm nguồn cho lượt luyện và tiến độ ở giai đoạn tiếp theo.

## Constraints và index

Cả bốn bảng có CHECK ID/FK/version/source version dương, UpdatedAt ≥ CreatedAt và text required chứa ký tự có nội dung. Các bảng có Code được kiểm tra định dạng ASCII. Các translation có CHECK language tag normalized.

| Bảng | Unique/index | Quan hệ |
| --- | --- | --- |
| reading_passages | unique(language_id, code), index(language_id, sort_order, id) | Language → passage CASCADE |
| reading_passage_translations | unique(reading_passage_id, locale) | Passage → translation CASCADE |
| reading_questions | unique(reading_passage_id, code), index(reading_passage_id, sort_order, id) | Passage → question CASCADE |
| reading_question_translations | unique(reading_question_id, locale) | Question → translation CASCADE |

Các index ghép đã bao phủ prefix tra parent. Chúng hỗ trợ danh sách ngôn ngữ/passage theo keyset `(sortOrder, id)` và lookup bản dịch theo locale.

Hai cột Options có CHECK mảng1D, lower bound1, 2–4 phần tử, phần tử required và distinct. ReadingQuestion có CHECK correct index trong `[0, cardinality(options))`. PostgreSQL lưu array1-based, còn field index dùng0-based theo conventions DTO/domain của các bài luyện.

## Seed và Snowflake

Các file chính nằm trong thư mục `src/Infrastructure/Persistence/Seeding/Reading`.

- `passages.json` chứa đoạn văn, câu hỏi, đáp án, evidence và bản dịch để biên tập.
- `ReadingSeedDefinition.cs` mô tả schema dữ liệu nguồn.
- `ReadingSeedData.cs` đọc embedded resource, kiểm tra key/code/locale/evidence và tạo entity qua Domain factory.

JSON được đóng gói trong assembly Infrastructure nên cả EF design time và bản publish dùng cùng dữ liệu. Các mapping đăng ký HasData cho bốn tập row. Ngày seed cố định `2026-12-18T00:00:00Z`.

Allocation dùng generator1023, millisecond +22 cho Nhật và +23 cho Đức tính từ seed Nhật ban đầu. Mỗi ngôn ngữ dành offset1–20 cho passages, 100–139 cho passage locales, 400–599 cho questions và 1000–1399 cho question locales. Key trong file nguồn xác định ID, còn Code là natural key trong phạm vi language/passage.

Model nhận LanguageId bằng FK generic. Test tích hợp đã tạo thêm ngôn ngữ `es` cùng toàn bộ subtree đọc hiểu để xác minh quan hệ và cascade ngoài hai ngôn ngữ seed.

Khi biên tập seed đã phát hành, giữ ID/key/code ổn định và tạo migration mới cập nhật đồng bộ nội dung, version nguồn và các bản dịch liên quan. Dữ liệu của bản phát hành này khởi tạo ở Version1.

## Migration và lệnh backend

Migration `20261218134315_AddReadingCatalog` tạo bốn bảng, constraints, index và chèn360 dòng seed. Up đã được kiểm tra bằng fingerprint trên toàn bộ các bảng tồn tại trước đó. Down xóa bốn bảng danh mục đọc hiểu vừa thêm, bao gồm dữ liệu trong các bảng đó.

Tại root backend, dùng .NET10 và cấu hình connection string hiện có.

```bash
dotnet restore RealityLoop.slnx
dotnet ef database update --project src/Infrastructure --startup-project src/Api -- --environment Development
```

EF áp dụng seed cùng migration. Code Domain/Infrastructure và migration trong tác vụ này được xác minh trên PostgreSQL kiểm thử riêng.

## Kiểm thử

```bash
# Domain, mapping, seed và snapshot
dotnet run --project tests/Reading.Tests

# Integration trên DB trống và riêng có tên reading_tests
READING_TEST_DATABASE='Host=localhost;Port=55444;Database=reading_tests;Username=reading_test;Password=<test-password>' \
  dotnet run --project tests/Reading.Tests
```

Bộ kiểm tra bao gồm text/Unicode/locale, giới hạn field, defensive arrays, correct index, translated option arity, source revision, timestamp/overflow, atomic update, optimistic concurrency, Snowflake collision, seed evidence, FK/unique/CHECK, cascade và Up/Down/reapply.

Kết quả xác minh ngày 2026-12-18 trên PostgreSQL17 riêng gồm 720 kiểm tra Domain/model/seed/PostgreSQL. Sau khi bổ sung API, Reading.Tests chạy tổng cộng 1413 kiểm tra và SeedCompletion.Tests chạy 2492 kiểm tra hồi quy, đều qua. Build toàn solution thành công với 0 lỗi. Các warning NU1900 xuất hiện khi môi trường kiểm thử truy cập metadata audit NuGet.
