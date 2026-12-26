# Lượt luyện đọc và tiến độ đọc — Domain và DB

Module lưu bài đọc đã phát, đáp án từng câu và tiến độ theo LearningProfile/đoạn đọc. Hướng dẫn API và kết quả kiểm thử tích hợp mới nhất nằm trong [reading-practice-api.md](reading-practice-api.md). Entity dùng private constructor, setter được kiểm soát và factory/method theo convention của ListeningPractice. Phạm vi đợt triển khai này gồm Domain, EF Core mapping, migration và kiểm thử.

API lưu phiên, tiếp tục bài, lịch sử, cập nhật tiến độ và ghép Today được mô tả trong [reading-practice-api.md](reading-practice-api.md). API tự kiểm tra danh mục hiện tại được mô tả trong [reading-api.md](reading-api.md), nguồn nội dung nằm trong [reading-model.md](reading-model.md).

## Hành vi người học được model hỗ trợ

- Bắt đầu một lượt với 1–100 câu thuộc cùng một đoạn đọc và revision nguồn.
- Lưu đoạn văn/bản dịch, câu hỏi/lựa chọn, đáp án đúng và giải thích của bộ đã phát.
- Trả lời từng câu, tiếp tục lượt đang làm, hoàn thành hoặc bỏ dở.
- Xem lại nội dung và kết quả sau khi nguồn được sửa, ẩn hoặc bản dịch nguồn bị xóa.
- Tổng hợp số lượt hoàn thành, tổng câu đã làm và câu đúng theo profile/đoạn đọc.
- Gọi lại cùng đáp án hoặc ghi nhận lại cùng lượt hoàn thành có tính idempotent.

Giới hạn 1–100 câu khớp khả năng hiện tại của danh mục đọc và hỗ trợ bài ngắn ngoài bộ seed. Factory nhận tập câu đã chọn cho lượt đó. Số lượt hoàn thành phản ánh lượt luyện trên tập câu được phát. Đánh giá mức độ thành thạo cần chính sách học tập riêng.

## Quy ước chung

| Field | DB | Quy tắc |
| --- | --- | --- |
| `Id` | bigint PK | Caller cấp từ `IIdGenerator`/Snowflake, giá trị dương, ValueGeneratedNever |
| `Version` | bigint, default1 | EF concurrency token, tăng checked sau thay đổi |
| `CreatedAt` | timestamptz, default now() | Domain chuyển UTC khi tạo |
| `UpdatedAt` | timestamptz | UTC, bằng hoặc sau CreatedAt/lần cập nhật trước |

Ngôn ngữ/locale là language tag tối đa 35 ký tự theo dữ liệu nguồn đã normalize. Tên enum lưu string varchar32 và có CHECK. Các mảng options được sao chép khi tạo snapshot và trả ra qua defensive copy/read-only view.

## ReadingPracticeSession → reading_practice_sessions

Aggregate root sở hữu các item. Nội dung đoạn văn được lưu một lần ở root.

| Field riêng | Kiểu | Chức năng |
| --- | --- | --- |
| `RequestId` | Guid | Receipt tạo lượt, unique trong profile |
| `LearningProfileId` | long | Profile sở hữu lượt |
| `ReadingPassageId` | long | Đoạn đọc nguồn |
| `LanguageId`, `TargetLanguage` | long, string35 | Scope ngôn ngữ đích có FK ghép |
| `ExplanationLanguage` | string35 | Locale yêu cầu tại lúc phát bài |
| `PassageVersion` | long | Revision đoạn gốc được phát |
| `PassageCode` | string64 | Mã đoạn tại lúc phát |
| `NativeTitle`, `Title` | string200 | Tiêu đề gốc và tiêu đề theo bản dịch thực tế, fallback về gốc |
| `Body` | string12000 | Đoạn văn bằng ngôn ngữ đích |
| `TranslatedBody` | string12000? | Bản dịch đoạn văn đã phát |
| `Notes` | string2000? | Ghi chú bản dịch |
| `TranslationLocale` | string35? | Locale thực tế của bản dịch đoạn văn |
| `TranslationVersion` | long? | Revision bản dịch đoạn văn |
| `QuestionCount` | int | Số item được phát, 1–100 |
| `Status` | ReadingPracticeSessionStatus | InProgress, Completed, Abandoned |
| `EndedAt` | DateTimeOffset? | Mốc hoàn thành/bỏ dở |
| `ProgressRecordedAt` | DateTimeOffset? | Receipt xác nhận lượt đã được cộng tiến độ |

`Items` là collection private backing field. `AnsweredCount` và `CorrectCount` được tính từ items. Các thao tác tính kết quả/trả lời yêu cầu load đủ `QuestionCount` item.

### Tạo lượt

`Create(id, requestId, profile, passage, language, translation, questions, now)` kiểm tra các invariant sau.

- ID dương, RequestId khác Guid.Empty, count hợp lệ, root/item IDs khác nhau.
- Profile.TargetLanguage, Language.Code và Passage.LanguageId khớp. Ngôn ngữ đang bật, đoạn đã xuất bản.
- Tất cả input câu hỏi có cùng passage/language/PassageVersion, source question duy nhất.
- Bản dịch đoạn văn được cung cấp phải thuộc đúng đoạn và revision. Locale của bản dịch đoạn/câu phải là ExplanationLanguage hoặc `en`.
- Thời điểm tạo bằng hoặc sau mốc cập nhật của profile, language và mọi nguồn được snapshot.

Bản dịch đoạn văn là tùy chọn để hỗ trợ đọc đoạn gốc khi chưa có bản dịch phù hợp. Khi có bản dịch, root giữ đồng bộ title/body/notes/locale/version. Mỗi câu luyện yêu cầu bản dịch hiện hành để có giải thích theo contract danh mục hiện tại. Bước chọn bản dịch ưu tiên locale yêu cầu rồi `en` do Application thực hiện khi tích hợp.

### Trả lời và trạng thái

`Answer(itemId, selectedOptionIndex, now)` kiểm tra item thuộc root, index theo số lựa chọn thực tế và timestamp hợp lệ. Cùng đáp án đã ghi là no-op. Đổi đáp án đã chốt bị từ chối. Lượt InProgress nhận đáp án mới, câu cuối tự chuyển Completed và gán EndedAt. Root/item version tăng checked trước khi gán state.

`Abandon(now)` giữ các câu đã trả lời, chuyển sang Abandoned và gán EndedAt. Gọi lại là no-op. Completed giữ trạng thái terminal.

## ReadingPracticeQuestion

Đây là input bất biến được validate cho aggregate. Factory nhận `ReadingPassage`, `ReadingQuestion`, `ReadingQuestionTranslation` và Snowflake ID dành cho session item.

Factory kiểm tra nguồn cùng scope, đã xuất bản, `question.PassageVersion == passage.Version`, `translation.QuestionVersion == question.Version`, và số options bản dịch bằng nguồn. Input giữ các revision, locale, localized prompt/options/explanation, đáp án canonical và mốc source UpdatedAt lớn nhất để root kiểm tra thời gian.

## ReadingPracticeSessionItem → reading_practice_session_items

| Field riêng | Kiểu | Chức năng |
| --- | --- | --- |
| `SessionId`, `ReadingPassageId` | long | FK ghép tới root cùng đoạn |
| `ReadingQuestionId` | long | Câu nguồn, FK ghép với passage |
| `QuestionVersion` | long | Revision câu nguồn |
| `TranslationVersion` | long | Revision bản dịch câu |
| `TranslationLocale` | string35 | Locale thực tế của câu đã hiển thị |
| `Position` | int | Vị trí 0-based trong lượt |
| `QuestionCode` | string64 | Mã câu nguồn tại lúc phát |
| `Prompt` | string1000 | Câu hỏi đã hiển thị |
| `Options` | varchar250[] | 2–4 lựa chọn đúng thứ tự đã hiển thị |
| `Explanation` | string4000 | Giải thích đã phát hành cùng câu |
| `CorrectOptionIndex` | int | Đáp án chuẩn 0-based |
| `SelectedOptionIndex` | int? | Lựa chọn đã chốt |
| `AnsweredAt` | DateTimeOffset? | Mốc chốt lựa chọn |

Root điều khiển việc tạo/trả lời child qua internal methods. `IsCorrect` tính từ hai index. Child chỉ thay đổi đáp án/timestamp/version một lần. Các field snapshot giữ nguyên. Options phân biệt chữ hoa/thường như nguồn Reading, phù hợp các lựa chọn mà cách viết mang ý nghĩa trong tiếng Đức.

## ReadingPassageProgress → reading_passage_progress

| Field riêng | Kiểu | Chức năng |
| --- | --- | --- |
| `LearningProfileId`, `ReadingPassageId` | long | Một row cho mỗi profile/đoạn |
| `LanguageId`, `TargetLanguage` | long, string35 | Scope ngôn ngữ được FK bảo vệ |
| `CompletedSessionCount` | long | Số lượt Completed đã ghi nhận |
| `AnsweredQuestionCount` | long | Tổng câu của các lượt đã ghi nhận |
| `CorrectAnswerCount` | long | Tổng câu đúng của các lượt đó |
| `LastPracticedAt` | DateTimeOffset? | EndedAt mới nhất của các lượt đã ghi nhận |

`Create(...)` tạo counter0, LastPracticedAt null và Version1. `IncorrectAnswerCount` là giá trị suy ra. API tạo row rỗng cùng lúc phát lượt đầu tiên.

`RecordCompletedSession(session, now)` đối chiếu profile/passage/language, yêu cầu Completed và load đủ câu, tính checked mọi counter/version rồi đánh dấu receipt trên root và cập nhật summary. Session đã có ProgressRecordedAt trả false và giữ nguyên state. Ghi nhận muộn giữ LastPracticedAt lớn nhất theo EndedAt. Overflow hoặc validation thất bại giữ nguyên cả hai aggregate trong bộ nhớ.

## Ràng buộc DB và index

### Scope và ownership

- Root và progress dùng FK `(learning_profile_id, target_language)` tới learning_profiles `(id, target_language)`, ON DELETE CASCADE.
- FK `(language_id, target_language)` tới languages `(id, code)`, RESTRICT.
- FK `(reading_passage_id, language_id)` tới reading_passages `(id, language_id)`, RESTRICT.
- Root có alternate key `(id, reading_passage_id)`. Item tham chiếu qua `(session_id, reading_passage_id)`, CASCADE.
- Item dùng FK `(reading_question_id, reading_passage_id)` tới reading_questions `(id, reading_passage_id)`, RESTRICT.
- Migration bổ sung hai alternate key cần thiết ở reading_passages và reading_questions. Các khóa ghép profile/language đã có từ module trước.

Các quan hệ trên chặn câu hỏi khác đoạn và nội dung khác ngôn ngữ của profile. Xác thực user sở hữu profile là trách nhiệm Application/API khi tích hợp. Xóa user/profile sẽ cascade dữ liệu cá nhân thuộc profile đó. Xóa catalog đã được tham chiếu bị RESTRICT. Biên tập có thể ẩn/cập nhật nội dung và thay/xóa bản dịch trong khi snapshot lịch sử vẫn đầy đủ.

### CHECK và unique

- ID/FK/version nguồn dương, timestamps hợp lệ, code/text/locale có nội dung và định dạng phù hợp.
- Root enum CHECK với ba tên trạng thái, count1–100, RequestId khác empty.
- Root translation state đồng bộ các field nullable, locale thực tế thuộc locale yêu cầu hoặc `en`.
- InProgress có EndedAt/receipt null. Abandoned có EndedAt=UpdatedAt, receipt null. Completed có EndedAt và receipt tùy thời điểm ghi summary, với thứ tự timestamp chặt chẽ.
- Item options là array1D, lower bound1, 2–4 phần tử khác nhau, có nội dung và khác null. Correct index nằm trong array.
- Item chưa trả lời có index/AnsweredAt null, Version1 và UpdatedAt=CreatedAt. Item đã trả lời có index hợp lệ, Version2 và AnsweredAt=UpdatedAt≥CreatedAt.
- Progress counter không âm, correct≤answered. Answered nằm giữa completed×1 và completed×100, dùng numeric trong CHECK để tránh overflow bigint.
- Progress0 lượt có LastPracticedAt null. Khi có lượt, LastPracticedAt bắt buộc và ≤UpdatedAt.
- Root unique `(learning_profile_id, request_id)`.
- Item unique `(session_id, position)` và `(session_id, reading_passage_id, reading_question_id)`.
- Progress unique `(learning_profile_id, target_language, reading_passage_id)`.

History có index `(profile, targetLanguage, id DESC)` và `(profile, targetLanguage, passage, id DESC)`. Các FK catalog có index ghép riêng. Index unique item đồng thời bao phủ prefix FK root. Index ghép hiện có bao phủ truy vấn theo profile/session.

## Protocol lưu dữ liệu khi nối Application/API

Các invariant xuyên nhiều row được bảo vệ bởi aggregate cùng transaction/CAS của caller. Migration sử dụng FK/CHECK/unique theo convention hiện tại.

1. Xác minh owner từ JWT/profile.UserId. Đọc catalog đúng target language, chọn bản dịch hiện hành và tạo input qua factory.
2. Tra RequestId trong profile để xử lý retry. Đối chiếu payload tạo lượt với snapshot đã commit trước khi trả kết quả retry.
3. Tạo root, batch items và progress rỗng nếu cần trong một transaction. Kiểm tra lại publication, source revisions, locale và ownership trước khi commit, theo source guard/locking của các repository luyện hiện tại.
4. Khi trả lời, load đủ items và dùng expected root version. Save root/item với optimistic concurrency trong cùng transaction.
5. Với câu cuối, khóa/reload summary cùng scope rồi lưu câu cuối, trạng thái Completed, receipt và summary trong cùng transaction. Các lượt hoàn thành đồng thời phải giữ được mọi increment.
6. Concurrency conflict rollback toàn bộ, reload trước retry. Bỏ dở chỉ thay root có thể dùng một conditional UPDATE atomic.
7. Khi đọc response, chiếu riêng dữ liệu của câu chưa trả lời và feedback của câu đã chốt. Snapshot chứa đáp án/giải thích cho bước chấm và lịch sử.

Scope FK bảo vệ quan hệ nguồn. Các scalar source version là snapshot để source tiếp tục được biên tập. Việc đối chiếu revision đang sống tại lúc phát và số row con đầy đủ thuộc protocol tạo lượt.

## Migration và lệnh BE

Migration `20261220030238_AddReadingPracticeAndProgress` tạo ba bảng, index/constraints và hai alternate key catalog. Dữ liệu cá nhân bắt đầu được tạo khi người học sử dụng luồng lưu phiên ở bước API.

Down khóa ba bảng trong cùng transaction và kiểm tra dữ liệu. Khi có session/item/progress, rollback migration bị từ chối để bảo vệ lịch sử. Khi trống, Down xóa ba bảng và hai alternate key vừa thêm.

Từ root backend, dùng cấu hình connection string hiện tại trong user-secrets.

```bash
dotnet restore RealityLoop.slnx
dotnet build RealityLoop.slnx --no-restore
dotnet ef database update --project src/Infrastructure --startup-project src/Api -- --environment Development
```

Migration trong tác vụ này được chạy trên PostgreSQL kiểm thử riêng. DB ứng dụng cần áp dụng bằng lệnh trên trong môi trường triển khai.

## Kiểm thử

```bash
# Domain, EF model và snapshot
dotnet run --project tests/ReadingPractice.Tests

# Thêm integration trên PostgreSQL riêng, DB phải trống và có tên chính xác reading_practice_tests
READING_PRACTICE_TEST_DATABASE='Host=localhost;Port=55447;Database=reading_practice_tests;Username=postgres;Password=YOUR_TEST_PASSWORD' \
  dotnet run --project tests/ReadingPractice.Tests
```

Runner kiểm tra snapshot, source revision/locale, 1–100 câu, defensive arrays, retry, timestamp, partial navigation, overflow/atomic mutation, enum mapping, FK/unique/CHECK, owner cascade, concurrency root/summary, transaction rollback và Up/Down/reapply. Fingerprint trước/sau migration đối chiếu toàn bộ dữ liệu các bảng tồn tại trước đó, gồm user/profile và catalog/audio.

## Kết quả xác minh

Ngày 2026-12-20, trên PostgreSQL17 cô lập.

- ReadingPractice.Tests qua 199 kiểm tra Domain/model/PostgreSQL.
- Reading.Tests qua 1413 kiểm tra hồi quy Domain/model/seed/PostgreSQL/HTTP.
- ListeningPractice.Tests qua 602 kiểm tra hồi quy Domain/model/PostgreSQL/HTTP.
- Build toàn solution thành công với 0 lỗi. Build báo NU1903 cho dependency Microsoft.Bcl.Cryptography10.0.2 và NU1900 khi truy cập metadata audit NuGet.
- Các kiểm thử migration và thao tác dữ liệu được thực hiện trên database riêng do suite tạo dữ liệu thử nghiệm.
