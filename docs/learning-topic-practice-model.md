# LearningTopics practice và tiến độ — model, DB

Tài liệu này mô tả Domain, mapping EF Core, constraints và migration cho ba bảng.
Bốn layer giữ nguyên. API lưu lượt luyện và tiến độ đã được triển khai; xem [hướng dẫn tích hợp FE](learning-topic-practice-api.md).
Các API tự kiểm tra LearningTopics stateless hiện có vẫn giữ contract cũ và không ghi vào ba bảng này.

## Phạm vi và hành vi

Mỗi lượt luyện thuộc một LearningProfile và một chủ đề của đúng ngôn ngữ đích.
Một lượt có 5–10 câu chọn cách đọc; mỗi câu có 2–4 lựa chọn và đúng một lựa chọn hợp lệ.
Model hỗ trợ khởi tạo, trả lời từng câu, hoàn thành và bỏ dở. Các trạng thái là
`InProgress`, `Completed`, `Abandoned`, lưu tên enum bằng varchar(32).

Lượt luyện lưu snapshot nội dung chấm bài. Đổi term/reading, ẩn nguồn hoặc bổ sung audio sau đó
không thay đổi câu đã phát và đáp án đã chốt. Câu hỏi mới yêu cầu nguồn đã xuất bản và language đang bật.
Factory kiểm tra topic, item, vocabulary và language cùng phạm vi; session kiểm tra profile,
topic edition, ID riêng biệt và thời gian không đi trước nguồn.

`RequestId` là Guid khác rỗng, unique trong profile, chống tạo lượt trùng tại API.
Gửi lại cùng lựa chọn đã chốt là no-op. Đổi sang lựa chọn khác bị từ chối. Câu mới không thể
được trả lời sau khi lượt đã kết thúc. Hoàn thành khi toàn bộ câu có đáp án; lượt Completed không thể bỏ dở.

Tiến độ tổng hợp các lượt **Completed**. Lượt bỏ dở vẫn giữ câu đã làm trong lịch sử nhưng chưa cộng
vào các bộ đếm hoàn thành. Không tự kết luận người học đã thành thạo chủ đề từ một bài đúng hết.
Không có row progress biểu thị chưa bắt đầu; row ban đầu có bộ đếm bằng 0 và LastPracticedAt null.
Tạo progress ở lần bắt đầu học/luyện đầu tiên, cùng transaction với việc phát lượt.

## Domain và field

Entity dùng constructor private, factory/method kiểm soát thay đổi và ID long do Snowflake caller cấp.
Version bắt đầu 1, tăng checked, là concurrency token. Timestamp chuyển về UTC trước khi persist.
Các mốc cập nhật không được lùi. ID và các tham chiếu sở hữu không có public setter.

### LearningTopicPracticeSession

Nằm trong `Domain/LearningTopicPractice`.

| Field | Kiểu | Ý nghĩa |
| --- | --- | --- |
| Id | long | Snowflake PK |
| RequestId | Guid | Receipt của request tạo lượt, unique theo profile |
| LearningProfileId | long | Profile sở hữu lượt |
| LearningTopicId | long | Chủ đề của lượt |
| LanguageId | long | Catalog language, hỗ trợ FK ownership |
| TargetLanguage | string(35) | Mã ngôn ngữ nối profile với language bằng FK ghép |
| ExplanationLanguage | string(35) | Snapshot ngôn ngữ giải thích từ profile khi tạo |
| TopicVersion | long | Phiên bản topic tại lúc phát bài |
| QuestionCount | int | Số câu cố định 5–10 |
| Status | enum/string(32) | InProgress/Completed/Abandoned |
| EndedAt | DateTimeOffset? | Thời điểm hoàn thành hoặc bỏ dở |
| ProgressRecordedAt | DateTimeOffset? | Receipt cho biết lượt đã được cộng tiến độ |
| Version | long | Concurrency token |
| CreatedAt, UpdatedAt | DateTimeOffset | Audit timestamps |
| Items | readonly collection | Các câu thuộc aggregate |

`AnsweredCount` và `CorrectCount` là getter tính từ Items, không tạo cột. Dùng getter hoặc trả lời
cần load đủ navigation Items; collection thiếu bị từ chối để không hoàn thành hoặc tính điểm sai.

### LearningTopicPracticeSessionItem

| Field | Kiểu | Ý nghĩa |
| --- | --- | --- |
| Id | long | Snowflake của câu trong lượt |
| SessionId | long | Lượt cha |
| LearningTopicId, LanguageId | long | Nối scope với lượt cha bằng FK ghép |
| LearningTopicItemId | long | ID item nguồn |
| VocabularyEntryId | long | Nguồn vocabulary gắn với item đó |
| TopicItemVersion, VocabularyVersion | long | Revision nguồn đã chụp |
| Position | int | Thứ tự từ 0 đến QuestionCount−1 |
| DisplayText | string(200) | Prompt được chụp |
| Term | string(200) | Từ/cụm từ được chụp |
| ExpectedAnswer | string(200) | Cách đọc chính đã chụp |
| AcceptedAnswers | varchar(200)[] | Tối đa 4 cách đọc thay thế đã chụp |
| Options | varchar(200)[] | 2–4 lựa chọn theo đúng thứ tự đã phát |
| CorrectOptionIndex | int | Chỉ số lựa chọn đúng trong snapshot |
| SelectedOptionIndex | int? | Chỉ số đã chọn, chốt một lần |
| AnsweredAt | DateTimeOffset? | Thời điểm chốt |
| Version | long | 1 khi chưa trả lời, 2 sau khi trả lời |
| CreatedAt, UpdatedAt | DateTimeOffset | Audit timestamps |

`IsCorrect` tính từ hai chỉ số, không tạo cột. Các mảng trả defensive copy.
`LearningTopicPracticeQuestion` là input bất biến đã validate, không phải bảng/entity EF.
Factory chuẩn hóa trim/NFC, chặn blank/NUL/quá dài, lựa chọn trùng và trường hợp nhiều lựa chọn đúng.
Một lựa chọn đúng có thể là biến thể chấp nhận; ExpectedAnswer vẫn giữ cách đọc chính để trả feedback.

### LearningTopicProgress

Nằm trong `Domain/LearningProgress`, cùng nhóm với progress hiện có.

| Field | Kiểu | Ý nghĩa |
| --- | --- | --- |
| Id | long | Snowflake PK |
| LearningProfileId, LearningTopicId, LanguageId | long | Phạm vi tiến độ |
| TargetLanguage | string(35) | Mã ngôn ngữ dùng cho FK scope |
| CompletedSessionCount | long | Số lượt hoàn thành đã cộng |
| AnsweredQuestionCount | long | Tổng câu trong các lượt hoàn thành đã cộng |
| CorrectAnswerCount | long | Tổng câu đúng trong các lượt đó |
| LastPracticedAt | DateTimeOffset? | Max EndedAt của các lượt đã cộng |
| Version | long | Concurrency token |
| CreatedAt, UpdatedAt | DateTimeOffset | Audit timestamps |

`IncorrectAnswerCount` là AnsweredQuestionCount−CorrectAnswerCount, không tạo cột.
Lượt được ghi nhận muộn vẫn cộng vào tổng nhưng không kéo lùi LastPracticedAt.
Thời điểm thực hành có thể sớm hơn thời điểm tạo row summary, nhưng không được sau UpdatedAt.

## DB và ownership

Ba bảng mới là `learning_topic_practice_sessions`, `learning_topic_practice_session_items`,
`learning_topic_progress`. Mọi ID/revision dương, cột bắt buộc NOT NULL, timestamp dùng timestamptz.

Session và progress đều dùng ba FK scope.

| FK | Principal | Xóa principal |
| --- | --- | --- |
| (learning_profile_id, target_language) | learning_profiles(id, target_language) | CASCADE |
| (language_id, target_language) | languages(id, code) | RESTRICT |
| (learning_topic_id, language_id) | learning_topics(id, language_id) | RESTRICT |

TargetLanguage được lưu thêm để DB kiểm tra cùng lúc mã ngôn ngữ đích của profile và catalog.
Không thể tạo lượt/summary với profile Đức và topic Nhật qua SQL bằng cách chỉ dùng các ID tồn tại.
Ownership người dùng đi qua learning_profiles.user_id; Application/API kiểm tra user đăng nhập và kiểm tra lại ownership tại SQL ghi.

FK của session item bảo vệ đủ ba quan hệ.

- (session_id, learning_topic_id, language_id) → session(id, learning_topic_id, language_id), CASCADE.
- (learning_topic_item_id, learning_topic_id, vocabulary_entry_id) → learning_topic_items(id, learning_topic_id, vocabulary_entry_id), RESTRICT.
- (vocabulary_entry_id, language_id) → vocabulary_entries(id, language_id), RESTRICT.

FK cuối bảo vệ cả trường hợp catalog item bị tạo sai language qua SQL. Xóa profile/user dọn
cả lượt, câu và summary của chủ sở hữu. Xóa nguồn catalog đang có lịch sử bị chặn; có thể ẩn nguồn.

Để PostgreSQL hỗ trợ các FK ghép, migration thêm alternate key trên năm bảng nguồn,
giữ nguyên PK và dữ liệu hiện có. Đây là unique constraint phục vụ ownership, không phải index tra cứu trùng lặp.

- learning_profiles(id, target_language).
- languages(id, code).
- learning_topics(id, language_id).
- learning_topic_items(id, learning_topic_id, vocabulary_entry_id).
- vocabulary_entries(id, language_id).

## Constraints và index

CHECK kiểm soát enum, language tag, UUID khác rỗng, số câu, version, thứ tự, thời gian,
trạng thái kết thúc/receipt và quan hệ selected index với AnsweredAt/version.
Mảng phải một chiều, lower bound 1, không null element, không blank, đúng số lượng và distinct
không phân biệt hoa thường. CorrectOptionIndex phải nằm trong Options và trỏ tới cách đọc chính
hoặc biến thể; DB cũng kiểm tra có đúng một lựa chọn hợp lệ. varchar(200)[] giới hạn từng phần tử.

Summary CHECK bảo đảm các count không âm, Correct ≤ Answered và số câu nằm trong 5–10 lần số lượt.
Phép nhân trong CHECK dùng numeric để không overflow bigint. Row count 0 cần LastPracticedAt null;
row count >0 cần LastPracticedAt có giá trị và không sau UpdatedAt.
Số child bằng QuestionCount và tổng các bộ đếm qua nhiều row do Domain/Application transaction bảo vệ.

Các index chính.

- Session unique (learning_profile_id, request_id) để chống tạo trùng.
- History (learning_profile_id, target_language, id DESC).
- History theo topic (learning_profile_id, target_language, learning_topic_id, id DESC).
- Item unique (session_id, position).
- Item unique (session_id, learning_topic_id, language_id, learning_topic_item_id).
- Progress unique (learning_profile_id, target_language, learning_topic_id).
- Index các FK nguồn/language để kiểm tra tham chiếu và xóa nguồn.

TargetLanguage cố định bởi FK profile nên unique progress trên ba cột vẫn là một row tối đa
cho mỗi profile/topic. Topic và LanguageId của item cố định bởi session nên unique item bốn cột
vẫn chặn lặp item nguồn trong một lượt. Các prefix đồng thời phủ FK; không thêm index profile_id
hoặc session_id đơn khi các index trên đã đáp ứng.

## Transaction, version và retry

`RecordCompletedSession(session, now)` kiểm tra scope, trạng thái, load đủ câu, thời gian,
overflow count/version của summary và receipt trước khi thay đổi dữ liệu.
Lần ghi thành công tăng summary version, cộng số liệu và ghi ProgressRecordedAt trên session,
đồng thời tăng session version. Receipt đã có thì trả false và giữ nguyên mọi field.
Receipt theo từng session bảo đảm retry một lượt cũ sau nhiều lượt mới cũng không cộng lại.

Application/API thực hiện các cập nhật liên quan trong cùng transaction.

1. Tạo lượt cùng các item; tạo progress row 0 nếu chưa có, xử lý unique request/scope khi retry.
2. Trả lời cập nhật root và item cùng transaction/SaveChanges.
3. Câu cuối cập nhật item, root hoàn thành, summary và receipt cùng transaction/SaveChanges.
4. Khi concurrency conflict, rollback toàn bộ, reload trạng thái rồi xử lý retry theo contract API.

SaveChanges nhiều entity dùng transaction EF mặc định. Kiểm thử thật cho hai context cùng trả lời
một lượt xác nhận chỉ một câu được chốt. Hai context cộng hai lượt vào cùng summary có một winner;
receipt của loser bị rollback, sau reload/retry cộng được đúng một lần. Không dùng riêng một lần
UPDATE summary rồi ghi receipt ở transaction khác.

API đã dùng RequestId để chống phát trùng, đối chiếu payload khi retry và kiểm tra user ownership.
Câu cuối khóa summary row để hai lượt khác nhau hoàn thành đồng thời đều được cộng; version CAS vẫn bảo vệ từng lượt.
Xem contract HTTP và xử lý 409 trong [tài liệu API](learning-topic-practice-api.md).
Không tự cập nhật VocabularyLearningProgress hoặc GrammarPointProgress khi luyện một chủ đề.

## Migration và chạy BE

Migration `20261206043018_AddLearningTopicPracticeAndProgress` chỉ thêm schema và ownership keys,
không INSERT/UPDATE/DELETE seed hoặc dữ liệu người học. Chạy từ root backend với DB đã cấu hình.

```bash
dotnet ef database update --project src/Infrastructure --startup-project src/Api -- --environment Development
```

Không cần lệnh seed/audio cho ba bảng này. Đợt này chỉ kiểm thử trên DB biệt lập, chưa cập nhật DB ứng dụng.
Các contract HTTP stateless cũ giữ nguyên; FE dùng nhóm API profile-scoped mới để lưu lịch sử và tiến độ.

Down từ chối chạy nếu bất kỳ bảng mới nào có session/item/progress, để tránh xóa lịch sử cá nhân.
Nếu ba bảng trống, Down xóa schema mới cùng năm ownership key đã thêm, giữ nguyên các catalog cũ.
Rollback nhiều migration có thể đã commit các migration Down trước đó trước khi một bước bị chặn.

## Kiểm thử

Console suite `tests/LearningTopicPractice.Tests` dùng PostgreSQL thật, DB phải trống và có tên
`learning_topic_practice_tests`. Không cung cấp connection string thì chỉ chạy Domain/EF model.

```bash
dotnet build RealityLoop.slnx --no-restore -m:1 -p:UseSharedCompilation=false
LEARNING_TOPIC_PRACTICE_TEST_DATABASE='Host=localhost;Database=learning_topic_practice_tests;Username=postgres;Password=TEST_ONLY' \
  dotnet tests/LearningTopicPractice.Tests/bin/Debug/net10.0/LearningTopicPractice.Tests.dll
```

Kiểm tra snapshot và aliases, Unicode, partial navigation, timestamp/version/counter overflow,
retry đáp án/receipt, ghi nhận muộn, FK scope, invalid SQL, unique request/progress,
concurrent root/progress writes, rollback receipt, cascade owner và Up/Down/reapply.
Kết quả xác minh ngày 2026-12-06 trên PostgreSQL 17 biệt lập.

- LearningTopicPractice.Tests vượt qua 455 kiểm tra Domain/EF/PostgreSQL/API, gồm ownership, query budget, source guard và transaction race/rollback.
- SeedCompletion.Tests vượt qua 2492 kiểm tra model, seed, audio, migration và HTTP.
- GrammarPractice.Tests vượt qua 962 kiểm tra hồi quy.
- Grammar.Tests vượt qua 8760 kiểm tra catalog Nhật/Đức, audio và HTTP.
- Build toàn solution thành công, 0 lỗi; còn NU1900 do không truy cập được metadata audit NuGet.
  Lần build đầu có cảnh báo CS8604 đã có sẵn trong OAuthLoginService, không thuộc thay đổi này.
- Up/Down/reapply và nhánh Down từ chối xóa lịch sử đã được kiểm tra trên DB test.
  DB ứng dụng chưa được cập nhật bởi tác vụ này.
