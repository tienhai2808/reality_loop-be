# Luyện nghe theo chủ đề — Domain và DB

Bổ sung model cho bài **nghe audio rồi chọn từ/số tương ứng**, theo ngôn ngữ của LearningProfile. Tài liệu này mô tả Domain, enums, EF mapping, constraints và migration. Giữ nguyên bốn layer. API đã được nối vào model này; xem [hướng dẫn tích hợp FE](listening-practice-api.md). Không thay đổi code FE trong bước backend.

Dùng lại Language, LearningTopic, LearningTopicItem và VocabularyEntry; không tạo ngân hàng câu hỏi hay seed nội dung trùng. Một session thuộc đúng một profile và một chủ đề. Model dùng chung cho Nhật, Đức và các ngôn ngữ được thêm sau, không rẽ nhánh theo mã ngôn ngữ.

## Model và field

### ListeningPracticeSession → listening_practice_sessions

| Field | Kiểu | Ý nghĩa |
| --- | --- | --- |
| Id | long | Snowflake do caller cấp bằng IIdGenerator hiện có |
| RequestId | Guid | Key phát lượt, khác zero; unique trong profile, chuẩn bị cho retry ở API |
| LearningProfileId | long | Profile sở hữu lượt luyện |
| LearningTopicId | long | Chủ đề, ví dụ số/ngày tháng/giờ/giá tiền |
| LanguageId | long | ID danh mục ngôn ngữ |
| TargetLanguage | string(35) | Tag từ profile, ràng buộc với Language.Code |
| ExplanationLanguage | string(35) | Snapshot locale profile để dùng khi xây API/feedback |
| TopicVersion | long | Revision chủ đề lúc phát đề |
| QuestionCount | int | 5–10 câu; thống nhất với các module luyện tập hiện có |
| Status | enum/string(32) | InProgress, Completed, Abandoned |
| EndedAt | DateTimeOffset? | Thời điểm hoàn thành/bỏ dở |
| ProgressRecordedAt | DateTimeOffset? | Receipt đã cộng thống kê của chính lượt này |
| Version | long | Bắt đầu1, optimistic concurrency token; tăng có kiểm tra overflow |
| CreatedAt, UpdatedAt | DateTimeOffset | UTC; DB timestamptz, không được cập nhật lùi thời gian |
| Items | collection | Navigation private backing field; chỉ root được thay đổi đáp án |

`AnsweredCount`, `CorrectCount` được tính từ collection đã load đủ; không lưu thêm cột đếm dễ lệch với các item.

### ListeningPracticeSessionItem → listening_practice_session_items

| Field | Kiểu | Ý nghĩa |
| --- | --- | --- |
| Id | long | Snowflake của câu trong lượt, khác ID nguồn |
| SessionId | long | Root sở hữu snapshot |
| LearningTopicId, LanguageId | long | Scope để DB kiểm tra FK ghép xuyên suốt |
| LearningTopicItemId, VocabularyEntryId | long | Nguồn nội dung, không dùng dữ liệu live để chấm lại |
| TopicItemVersion, VocabularyVersion | long | Revision item/từ lúc phát đề; VocabularyVersion bao gồm thay đổi audio |
| Position | int | Vị trí từ0, unique trong session |
| AudioUrl | string(1024), bắt buộc | Snapshot URL HTTPS của VocabularyEntry |
| DisplayText | string(200) | Dạng viết chính xác cần chọn, ví dụ `1`, `Montag`, một giờ hoặc giá tiền |
| Term | string(200) | Snapshot từ/cụm từ gốc để hiển thị feedback sau khi trả lời |
| Reading | string(200)? | Cách đọc/transcription nếu nguồn có; không bắt buộc để luyện nghe |
| Options | varchar(200)[] | 2–4 dạng viết, không trùng sau normalize và không phân biệt hoa thường |
| CorrectOptionIndex | int | Index0 của lựa chọn khớp DisplayText |
| SelectedOptionIndex | int? | Lựa chọn đã chốt; null trước khi trả lời |
| AnsweredAt | DateTimeOffset? | Thời điểm chốt đáp án |
| Version | long | 1 khi chưa trả lời, 2 khi đã trả lời |
| CreatedAt, UpdatedAt | DateTimeOffset | UTC/timestamptz |

`IsCorrect` là giá trị suy ra từ hai index, không thêm cột DB. Array được trả ra bằng defensive copy.

**Khác bài luyện đọc:** đáp án nghe là dạng viết `DisplayText`, không phải `Reading` hay các `AcceptedAnswers` của bài đọc. Vì vậy không thêm ExpectedAnswer/AcceptedAnswers trùng dữ liệu vào snapshot nghe. Question factory normalize lựa chọn trim/NFC và yêu cầu đúng một lựa chọn khớp DisplayText.

URL bắt buộc đi qua validator audio hiện có: HTTPS tuyệt đối, không userinfo, fragment, whitespace, control character hoặc backslash. URL rỗng/null không tạo được câu nghe. Reading null vẫn hợp lệ. Domain không gọi HTTP để xác minh file tồn tại. API lọc nguồn có AudioUrl và lựa chọn nghe không mơ hồ theo metadata, không HEAD/fetch remote trong mỗi request.

### ListeningTopicProgress → listening_topic_progress

| Field | Kiểu | Ý nghĩa |
| --- | --- | --- |
| Id | long | Snowflake |
| LearningProfileId, LearningTopicId, LanguageId | long | Scope sở hữu và chủ đề/ngôn ngữ |
| TargetLanguage | string(35) | Tag ngôn ngữ, FK ghép với profile và language |
| CompletedSessionCount | long | Số lượt Completed đã ghi nhận |
| AnsweredQuestionCount | long | Tổng câu của các lượt Completed |
| CorrectAnswerCount | long | Tổng câu đúng của các lượt đó |
| LastPracticedAt | DateTimeOffset? | EndedAt mới nhất trong các lượt đã ghi nhận |
| Version | long | Bắt đầu1, concurrency token |
| CreatedAt, UpdatedAt | DateTimeOffset | UTC/timestamptz |

`IncorrectAnswerCount = AnsweredQuestionCount − CorrectAnswerCount`, không thêm cột DB.

Chưa có row nghĩa chưa bắt đầu. Luồng phát bài tạo summary rỗng ở lần bắt đầu đầu tiên trong cùng transaction với session. Row này có count0, LastPracticedAt null. Chỉ lượt Completed được cộng; câu trả lời của lượt đang làm/bỏ dở chỉ nằm trong lịch sử.

Không tự đổi `LearningTopicProgress` của luyện đọc, VocabularyLearningProgress hoặc GrammarPointProgress. Không gán nhãn thành thạo/hoàn thành nội dung từ accuracy của một lượt.

## Hành vi Domain

- Entity dùng private constructor/setters, factory/method kiểm soát thay đổi.
- `ListeningPracticeQuestion.Create(...)` là input bất biến có validate, **không phải bảng DB thứ tư**. Lấy audio/text/revisions từ nguồn có cùng scope, topic/word publish và language enabled.
- `ListeningPracticeSession.Create(...)`: nhận RequestId và danh sách question; kiểm tra profile-language-topic, 5–10 câu, nguồn không trùng, root/item IDs khác nhau, topic revision thống nhất và thời gian không trước nguồn.
- `Answer(itemId, selectedIndex, now)`: chỉ root thay đổi child; kiểm tra load đủ item và index thực tế. Đáp án giống đã chốt là no-op; thay đáp án khác bị từ chối. Câu cuối chuyển Completed/EndedAt. Lượt terminal không nhận đáp án mới.
- `Abandon(now)`: giữ nguyên câu đã làm, chuyển Abandoned/EndedAt; gọi lại là no-op; Completed không được bỏ dở.
- `ListeningTopicProgress.RecordCompletedSession(session, now)`: chỉ nhận Completed thuộc cùng profile/topic/language; tăng counters và đánh dấu receipt trên session. Đã có receipt thì no-op, kể cả retry lượt cũ sau nhiều lượt mới. LastPracticedAt không lùi khi ghi nhận muộn.
- Timestamps không lùi; các phép tăng version/counter dùng checked và kiểm tra trước khi thay đổi aggregate. Câu cuối thường tăng root một lần khi chốt đáp án, thêm một lần khi ghi receipt. Caller phải dùng version trả về, không tự tính +1.

Snapshot giữ nguyên URL, text, thứ tự lựa chọn và đáp án dù nguồn thay đổi/ẩn sau đó. Snapshot URL không phải bản sao bytes audio: storage cần giữ object còn truy cập được và dùng object key ổn định/immutable. Không tự xóa hay tải lại file qua Domain/migration.

## Ràng buộc DB và index

- Ba bảng có PK bigint do caller cấp, CHECK ID/FK/version dương và UpdatedAt ≥ CreatedAt.
- Enum lưu tên string và CHECK danh sách `InProgress`, `Completed`, `Abandoned`.
- Session unique `(learning_profile_id, request_id)`; không thêm index đơn profile dư thừa.
- FK `(learning_profile_id, target_language)` → learning_profiles `(id, target_language)`, ON DELETE CASCADE.
- FK `(language_id, target_language)` → languages `(id, code)`, RESTRICT.
- FK `(learning_topic_id, language_id)` → learning_topics `(id, language_id)`, RESTRICT.
- Session alternate key `(id, learning_topic_id, language_id)`; item dùng FK ghép vào key đó, CASCADE. Không gắn câu của một topic/ngôn ngữ vào root khác scope.
- Item FK `(learning_topic_item_id, learning_topic_id, vocabulary_entry_id)` → learning_topic_items và `(vocabulary_entry_id, language_id)` → vocabulary_entries, RESTRICT. Chặn cả nguồn catalog link bị gắn nhầm từ ngoại ngữ.
- Item unique `(session_id, position)` và `(session_id, learning_topic_id, language_id, learning_topic_item_id)`; không lặp nguồn trong cùng lượt. Các FK nguồn có index ghép riêng.
- Options CHECK array1D/lower bound1, 2–4 phần tử, không null/blank/trùng; correct index hợp lệ và lựa chọn ở index đó khớp DisplayText. CHECK audio HTTPS theo convention hiện có, NOT NULL và varchar1024.
- Child chưa trả lời: index/AnsweredAt null, Version1, UpdatedAt=CreatedAt; đã trả lời: index hợp lệ, Version2, AnsweredAt=UpdatedAt ≥ CreatedAt.
- Root InProgress không có EndedAt/receipt; Abandoned có EndedAt=UpdatedAt và không có receipt; Completed có EndedAt và nếu ghi receipt thì ProgressRecordedAt=UpdatedAt ≥ EndedAt.
- Progress unique `(learning_profile_id, target_language, learning_topic_id)`. Các counter không âm, correct ≤ answered; answered nằm giữa completed×5 và completed×10. Phép nhân trong CHECK dùng numeric để không overflow bigint.
- Summary0 lượt có LastPracticedAt null; summary có lượt phải có LastPracticedAt ≤ UpdatedAt.
- Index history `(profile, targetLanguage, id DESC)` và `(profile, targetLanguage, topic, id DESC)` để phục vụ keyset pagination.

Dùng lại năm principal alternate key đã có từ migration LearningTopicPractice; migration nghe không sửa các key/bảng nội dung đó. DB không có trigger chấm bài hay cộng summary. Invariant xuyên nhiều row (đủ toàn bộ câu, receipt và counter) cần aggregate + transaction của caller.

## Protocol Application/API

API hiện thực protocol này, dùng nguyên schema:

1. Xác minh owner bằng profile.UserId; tạo question từ nguồn có audio và publish, chọn distractor không gây mơ hồ. Không tin điểm/correct index từ FE.
2. Tra RequestId, đối chiếu topic/count khi retry; xử lý unique race bằng cách lấy snapshot đã commit. Chống tạo trùng ở DB đã có key, nhưng đối chiếu payload là trách nhiệm API.
3. Phát root + batch items + tạo summary rỗng nếu chưa có trong một transaction. Kiểm tra lại source revisions/publication/owner/locale/audio trước khi ghi; dùng conditional INSERT và shared locks như LearningTopicPractice.
4. Trả lời dùng root version CAS và child CAS cùng transaction. Không cập nhật snapshot từ dữ liệu live; load đủ Items trước khi gọi Domain.
5. Câu cuối: khóa/reload summary của đúng scope, gọi RecordCompletedSession; lưu final answer, Completed, receipt và summary trong một transaction. Hai lượt hoàn thành cùng summary không được làm mất increment.
6. Concurrency conflict rollback toàn bộ, reload trước retry; không tách summary và receipt thành hai lần commit. Bỏ dở chỉ đổi root thì một conditional UPDATE đủ atomic.
7. Response câu chưa trả lời chỉ lộ audio và options, không đưa DisplayText/Term/Reading/correct index trước khi chốt. URL/tên file public không được coi là cơ chế chống gian lận cho kỳ thi.

Ngoài test Domain/EF tracking, suite đã thêm test HTTP, source/audio guard, eligibility, query budget, rate limit, retry, concurrency và rollback ở repository. Xem contract và kết quả trong [tài liệu API](listening-practice-api.md).

## Migration và lệnh chạy backend

Migration: `20261208025557_AddListeningPracticeAndProgress`.

Up chỉ tạo ba bảng, constraints và index; không seed lượt/tiến độ giả, không sửa seed và không upload R2. Down khóa ba bảng trong cùng transaction trước khi kiểm tra; nếu có dữ liệu cá nhân thì từ chối rollback. Khi trống, chỉ xóa ba bảng nghe, giữ nguyên module luyện đọc và catalog.

Từ root backend, với .NET10, PostgreSQL và connection string đã cấu hình bằng user-secrets:

```bash
dotnet restore RealityLoop.slnx
dotnet ef database update --project src/Infrastructure --startup-project src/Api -- --environment Development
dotnet run --project src/Api --launch-profile http
```

Startup thường không tự migrate. Lần triển khai này chỉ chạy migration trên DB kiểm thử riêng; chưa cập nhật DB ứng dụng.

Module nghe tái sử dụng audio đã gắn vào vocabulary. Nếu DB chưa chạy bước init audio, update migration **không tự tạo AudioUrl**. Thực hiện initializer đã có khi cần:

```bash
dotnet run --project src/Api --no-launch-profile -- --environment Development --initialize-foundation-audio
```

Lệnh initializer cần cấu hình R2 hợp lệ; nó có thể migrate/upload/gắn URL như [hướng dẫn audio](foundation-audio-seeding.md). Không cần bundle mới cho module nghe. Test dùng URL giả trong DB biệt lập để kiểm tra snapshot/constraints, không gọi hay upload R2.

## Kiểm thử

```bash
# Domain + EF model, không cần DB:
dotnet run --project tests/ListeningPractice.Tests

# Full integration: DB phải trống, riêng biệt và đúng tên listening_practice_tests.
LISTENING_PRACTICE_TEST_DATABASE='Host=localhost;Port=55438;Database=listening_practice_tests;Username=listening_test;Password=<test-password>' \
  dotnet run --project tests/ListeningPractice.Tests
```

Runner chặn DB có tên khác hoặc đã có bảng. Bao gồm: URL bắt buộc, written choice khác reading alias, Unicode/NFC, snapshot audio/revision, partial navigation, version/counter overflow, retry/receipt, ghi nhận muộn, FK scope, SQL invalid state, unique request/progress, cạnh tranh root/summary và rollback receipt, cascade owner, Up/Down/reapply. Dùng nguồn seed thực ở cả bảy chủ đề của Nhật/Đức, sau khi gắn URL giả trong test.

Kết quả xác minh ngày 2026-12-08 trên PostgreSQL17 biệt lập:

- ListeningPractice.Tests: 602 kiểm tra Domain/EF/PostgreSQL/HTTP qua, gồm source/audio guard, query budget, retry, race và rollback thật.
- LearningTopicPractice.Tests: 455 kiểm tra hồi quy Domain/EF/PostgreSQL/API qua.
- Build toàn solution thành công, 0 lỗi; còn NU1900 do không truy cập metadata audit NuGet trong môi trường kiểm thử.
- DB ứng dụng và R2 chưa bị thay đổi bởi tác vụ này.
