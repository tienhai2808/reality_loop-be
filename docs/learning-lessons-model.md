# Phiên học và tiến độ bài học trong lộ trình

Phần này bổ sung Domain, EF Core mappings và migration cho việc học theo curriculum hiện có. Ba bảng mới không chứa dữ liệu seed của người học. API, repository, xác minh kết quả các module và tích hợp Today được mô tả trong [learning-lessons-api.md](learning-lessons-api.md).

## Model và mục đích

| Entity | Bảng | Mục đích |
| --- | --- | --- |
| `LearningLessonSession` | `learning_lesson_sessions` | Một lần học hoặc ôn lại bài, giữ nội dung kế hoạch tại lúc bắt đầu |
| `LearningLessonSessionItem` | `learning_lesson_session_items` | Một activity trong lần học, thứ tự và receipt hoàn thành |
| `LearningLessonProgress` | `learning_lesson_progress` | Tổng hợp hoàn thành của một learning profile với một lesson |

Session/item và các input xác thực nằm trong `Domain/LearningLessons`; aggregate tiến độ nằm trong `Domain/LearningProgress`, cùng quy ước các module hiện có. Không tạo progress riêng cho course hoặc unit. Khi làm API, số bài đã hoàn thành sẽ được tổng hợp từ tiến độ lesson theo hierarchy.

Mỗi entity có `Id: long` do Snowflake generator hiện có cấp, `Version: long` bắt đầu 1 và là concurrency token, `CreatedAt/UpdatedAt: DateTimeOffset` UTC. ID và quan hệ nguồn không có public setter; mọi thay đổi trạng thái thông qua aggregate. Enum dùng tên chuỗi `varchar(32)` và CHECK.

## LearningLessonSession

| Field | Ý nghĩa |
| --- | --- |
| `RequestId: Guid` | Khóa idempotency cho thao tác bắt đầu phiên, unique cùng profile |
| `LearningProfileId`, `LearningLessonId`, `LanguageId` | Chủ sở hữu, bài học và catalog ngôn ngữ |
| `TargetLanguage`, `ExplanationLanguage` | Snapshot ngôn ngữ đích và giải thích của profile |
| `LessonVersion`, `UnitVersion`, `CourseVersion` | Version hierarchy khi bắt đầu |
| `LessonCode` | Mã bài bất biến để tham chiếu lịch sử |
| `NativeTitle`, `NativeObjective` | Tiêu đề và mục tiêu bản ngữ tại lúc bắt đầu |
| `Title`, `Objective` | Snapshot nội dung hiển thị đã chọn bản dịch |
| `TranslationLocale`, `TranslationVersion` | Bản dịch hiện hành đúng locale profile, fallback `en`, hoặc cùng null khi dùng bản ngữ |
| `ContentRevision: string(64)` | SHA-256 lowercase của kế hoạch nội dung theo thứ tự |
| `ActivityCount: int` | Số activity đã snapshot, giới hạn 1–100 |
| `Status` | `InProgress`, `Completed`, `Abandoned` |
| `EndedAt?` | Thời điểm hoàn thành hoặc bỏ phiên |
| `ProgressRecordedAt?` | Receipt xác nhận kết quả phiên đã được cộng vào aggregate tiến độ |

Collection `Items` dùng backing field riêng, trả read-only. `CompletedActivityCount` và `NextItemId` được tính từ collection đã load đầy đủ, không persist thêm bộ đếm/vị trí dễ lệch nhau. `NextItemId` chỉ có giá trị trong phiên đang học.

`Create(...)` nhận profile, enabled language, published course/unit/lesson, bản dịch hiện hành tùy chọn và danh sách snapshot activity. Kiểm tra hierarchy, ngôn ngữ, timestamp, số lượng, ID item/activity duy nhất. Thứ tự ổn định theo `SortOrder`, rồi ID activity. Phía application phải đọc **đủ** danh sách activity published trong một DB snapshot; Domain không thể biết các hàng bị bỏ qua ngoài bộ input.

`ContentRevision` gồm lesson ID/version, unit/course version, activity ID/version/kind theo thứ tự, source version, related source version và template ID/version. Không chứa ID của lần học, request ID hoặc locale. Activity hoặc nguồn có thể đổi mà version lesson không đổi; mã này nhận biết khác biệt đó. Bản dịch hiển thị được giữ riêng và không làm đổi định danh kế hoạch học.

## LearningLessonSessionItem

| Nhóm field | Ý nghĩa |
| --- | --- |
| `SessionId`, `LearningProfileId`, `LearningLessonId`, `LanguageId` | Scope FK đầy đủ của phiên |
| `LearningLessonActivityId`, `ActivityVersion`, `ActivityCode`, `Kind` | Activity gốc và edition đã snapshot |
| `Position: int` | Thứ tự 0–99 trong phiên, unique theo session |
| `SourceVersion`, `RelatedSourceVersion?` | Version nguồn; related version chỉ có ở cặp vocabulary entry/sense và writing system/character |
| `WritingSystemId?`, `WritingSystemItemId?` | Nguồn bảng chữ hoặc ký tự |
| `PronunciationRuleId?` | Quy tắc phát âm |
| `VocabularyEntryId?`, `VocabularySenseId?` | Đúng entry và nghĩa đã chọn |
| `GrammarPointId?` | Điểm ngữ pháp |
| `LearningTopicId?` | Chủ đề cơ bản |
| `ReadingPassageId?` | Bài đọc |
| `TemplateId?`, `TemplateVersion?` | Chỉ handwriting; mẫu published đúng ký tự và symbol lúc tạo snapshot |
| `WritingPracticeSessionId?` | Kết quả luyện bảng chữ |
| `HandwritingAttemptId?`, `HandwritingCharacterId?` | Attempt và đúng ký tự đã chấm trong attempt |
| `GrammarPracticeSessionId?` | Kết quả luyện ngữ pháp có chọn đúng point |
| `TopicPracticeSessionId?` | Kết quả luyện chủ đề |
| `ListeningPracticeSessionId?` | Kết quả luyện nghe |
| `ReadingPracticeSessionId?` | Kết quả luyện đọc |
| `EvidenceVersion?`, `EvidenceCompletedAt?` | Version kết quả module và thời điểm module đã hoàn thành khi ghi receipt |
| `CompletedAt?` | Thời điểm activity được ghi nhận trong phiên |

Input `LearningLessonActivitySnapshot` được tạo từ activity và `LearningActivitySource` hiện hành. Source input được bổ sung metadata immutable `Version`, `RelatedVersion`, `IsPublished`, `Symbol` để giữ edition mà không giữ reference tới entity mutable. Snapshot đối chiếu đủ tám ID nguồn, kind, language, publication và template. Các model catalog hiện có tiếp tục dùng input này như trước; metadata bổ sung không thêm cột catalog hoặc đổi seed.

Snapshot giữ kế hoạch, liên kết và phiên bản, không nhân bản toàn bộ nội dung lý thuyết, câu hỏi, audio hay nét viết. Các module luyện đã lưu snapshot bài luyện của riêng chúng. Nếu nội dung lý thuyết gốc thay đổi, API sau này phải đối chiếu revision và hướng dẫn bắt đầu lại/đồng bộ; không được hiển thị bản mới rồi xác nhận đó là bản cũ.

## Hành vi hoàn thành

`LearningLessonSession.AcknowledgeStudy(itemId, now)` cho sáu loại: `WritingSystemStudy`, `PronunciationStudy`, `VocabularyStudy`, `GrammarStudy`, `LearningTopicStudy`, `ReadingStudy`. Đây là xác nhận tự học, không phải kết quả chấm điểm hay chứng nhận thành thạo.

`CompletePractice(itemId, evidence, now)` nhận `LearningLessonPracticeEvidence` do backend dựng từ entity kết quả thật. Không có factory nhận `completed=true`, điểm hoặc ID trần từ FE.

| Kind | Điều kiện Domain |
| --- | --- |
| WritingSystemPractice | Session `Completed`, load đủ mọi câu đã trả lời, đúng profile/system |
| GrammarPractice | Session `Completed`, scope có grammar point, đủ mọi câu đúng point và đã trả lời |
| LearningTopicPractice | Session `Completed`, đủ câu, đúng profile/topic và topic version đã snapshot |
| ListeningPractice | Tương tự topic, dùng session nghe và topic version |
| ReadingPractice | Session `Completed`, đủ câu, đúng profile/passage và passage version |
| HandwritingPractice | Load đủ ký tự của graded attempt; đúng profile/system/template và ký tự được chọn có feedback `Passed` |

Các session trắc nghiệm hoàn thành khi đã trả lời hết câu; không áp thêm điều kiện đúng 100%. Handwriting dùng kết quả đạt của đúng ký tự; những ký tự khác trong cùng attempt có thể chưa đạt. Một attempt tối đa bốn ký tự có thể cấp receipt cho các activity khác nhau qua các character ID khác nhau.

Kết quả phải được tạo sau hoặc cùng lúc bắt đầu lesson session, kết thúc không trước lúc tạo và không sau thời điểm ghi receipt. Phải hoàn thành theo thứ tự activity. Retry cùng acknowledgement/result là no-op; đổi kết quả của activity đã hoàn thành bị từ chối. Bỏ phiên là idempotent, phiên đã hoàn thành không thể bỏ. Phiên bỏ dở không đóng góp aggregate.

Luyện bảng chữ và ngữ pháp hiện chưa lưu version của system/point ở cấp session module. Evidence của hai loại này xác thực owner/scope và toàn bộ câu đã trả lời; **API sau này phải kiểm tra version nguồn hiện hành với snapshot curriculum khi cấp/ghi kết quả**. Với topic, listening và reading, evidence có thêm root source version để Domain đối chiếu trực tiếp. Không được suy diễn một root version mà module không lưu.

Application phải load và xác minh kết quả từ DB; lớp input Domain không thay thế truy vấn ownership, transaction hoặc kiểm tra nguồn còn khả dụng của use case.

## LearningLessonProgress

| Field | Ý nghĩa |
| --- | --- |
| `LearningProfileId`, `LearningLessonId`, `LanguageId`, `TargetLanguage` | Unique progress cho đúng profile, bài và ngôn ngữ |
| `CompletedSessionCount` | Số lần học/ôn đã hoàn thành và ghi receipt; không tính bỏ dở |
| `FirstCompletedAt?` | Thời điểm hoàn thành đầu tiên |
| `LastCompletedAt?` | Thời điểm hoàn thành gần nhất |
| `LastCompletedLessonVersion?` | Lesson version của lần hoàn thành gần nhất |
| `LastCompletedContentRevision?` | Kế hoạch nội dung của lần hoàn thành gần nhất |

Hàng mới có count 0 và bốn field kết quả null. `RecordCompletedSession(...)` kiểm tra owner/lesson/language, phiên đã hoàn thành và receipt chưa được ghi; tăng count và version rồi ghi receipt lên session. Receipt tới muộn vẫn giữ min/max thời điểm đúng và không đè edition của lần hoàn thành mới hơn. Khi trùng thời điểm hoàn thành, receipt xử lý sau được chọn làm metadata gần nhất.

Count/revision không tự chứng nhận đã hoàn thành **bản hiện tại**. API sau này so `LastCompletedContentRevision` với kế hoạch hiện hành; lịch sử cũ được bảo toàn khi giáo trình thay đổi. Không sửa version của catalog/profile khi đổi tiến độ cá nhân.

Session receipt và aggregate phải được lưu **trong cùng transaction**, cùng optimistic concurrency tokens; khi xung đột phải tải lại cả hai trước khi retry. Domain kiểm tra overflow/version trước khi mutate để không để lại trạng thái dở dang trong bộ nhớ.

## Ràng buộc DB và index

- FK session/progress `(learning_profile_id, target_language)` → profile `(id, target_language)` CASCADE; `(language_id, target_language)` → language `(id, code)` RESTRICT; `(learning_lesson_id, language_id)` → lesson `(id, language_id)` RESTRICT.
- Item FK `(session_id, learning_profile_id, learning_lesson_id, language_id)` → session scope CASCADE. FK `(activity_id, lesson_id, language_id, kind)` → activity scope RESTRICT, dùng tên cột đầy đủ `learning_lesson_activity_id`/`learning_lesson_id`.
- Proof FK dùng `(result_id, learning_profile_id, source_id)` cho writing, handwriting, topic, listening, reading. Grammar dùng `(result_id, learning_profile_id, language_id)` vì grammar point ở session cũ nullable. Domain kiểm tra đúng point.
- Handwriting character FK `(character_id, attempt_id, template_id)` xác nhận ký tự thực sự thuộc attempt và template; template FK cũng bao gồm writing-system item.
- Các proof/character dùng `NO ACTION DEFERRABLE INITIALLY DEFERRED`: FK được kiểm tra ở cuối transaction, chặn commit nếu xóa riêng kết quả đã cấp receipt. Khi xóa profile, cascade có thể dọn cả kết quả và lesson item trước khi kiểm tra FK, không phụ thuộc thứ tự trigger. Profile cleanup cascade được kiểm tra trên PostgreSQL thật. Khi application mở transaction riêng, lỗi FK có thể chỉ xuất hiện lúc commit và phải rollback toàn bộ transaction.
- Unique `(learning_profile_id, request_id)` chống lặp thao tác start; partial unique `(learning_profile_id, learning_lesson_id)` với `status='InProgress'` chống hai phiên active cùng bài.
- Hai index history `(profile_id,id DESC)` và `(profile_id,lesson_id,id DESC)` phục vụ danh sách và resume. Dùng tên cột đầy đủ `learning_profile_id`/`learning_lesson_id` trong DB.
- Item unique vị trí và activity trong session; index FK session được gộp với unique activity để tránh thêm index trùng prefix. Proof FK có partial unique index khi non-null, ngăn dùng lại cùng kết quả ở phiên khác. Handwriting attempt là index non-unique, character receipt mới là unique.
- Progress unique `(learning_profile_id,target_language,learning_lesson_id)`; không thêm index profile đơn lẻ.
- CHECK ID/version dương, request GUID không rỗng, language/code/text chuẩn, revision 64 ký tự hex lowercase, enum hợp lệ, thứ tự/số lượng hợp lệ, timestamps/receipt/end state nhất quán, đúng shape nguồn/kết quả theo kind. Pending item không có proof; study hoàn thành không có proof; practice hoàn thành có đúng loại proof.

Migration bổ sung chín alternate key trên các principal hiện có để PostgreSQL enforce composite FK; không thay field nullable của grammar session, không thay dữ liệu nguồn. CHECK không thay kiểm tra liên hàng của aggregate: tất cả activity đã load và đã hoàn thành được Domain kiểm tra trước khi đóng phiên.

## Migration và chạy BE

Migration: `20261231040419_AddLearningLessonSessionsAndProgress`.

```bash
# Tại root backend; dùng cấu hình DB/user-secrets hiện có.
dotnet ef database update --project src/Infrastructure --startup-project src/Api -- --environment Development
```

Up tạo ba bảng cùng index/constraints, chín scoped key và đặt bảy FK kết quả thành deferred bằng SQL tường minh. EF mapping giữ `NO ACTION`; tùy chọn deferred được đặt trong migration SQL. Không tạo tiến độ giả hoặc sửa seed cũ. Down khóa cả ba bảng trong transaction rồi từ chối nếu có bất kỳ session/item/progress; chỉ khi trống mới xóa bảng và chín key thuộc migration này.

Khởi tạo DB bằng migrations để áp dụng đầy đủ tùy chọn PostgreSQL; `EnsureCreated` không thực thi SQL của migration. Nếu migration sau thay hoặc tạo lại các FK kết quả này, cần giữ `DEFERRABLE INITIALLY DEFERRED`. Suite DB kiểm tra cả bảy flag này để phát hiện thay đổi làm mất hành vi cascade.

Model/DB này được sử dụng bởi [API phiên học và tiến độ](learning-lessons-api.md). Catalog tiếp tục theo [curriculum-api.md](curriculum-api.md).

## Kiểm thử

```bash
dotnet run --project tests/LearningLessons.Tests

# DB ban đầu rỗng, tên chính xác lesson_tests.
LESSON_TEST_DATABASE='Host=localhost;Port=55451;Database=lesson_tests;Username=lesson;Password=lesson-test-only' \
  dotnet run --project tests/LearningLessons.Tests
```

Suite kiểm tra đủ 12 kind, snapshot và revision, hierarchy/locale, thứ tự, idempotency, ownership, source edition, đầy đủ navigation, overflow nguyên tử, receipt tới muộn, scope/unique/check/FK trên PostgreSQL, module result reuse, optimistic concurrency, transaction rollback, profile cascade và bảo toàn baseline qua Up/Down/reapply.

Kết quả xác minh trên PostgreSQL 17 riêng:

- LearningLessons.Tests: 166 kiểm tra Domain/model/PostgreSQL thành công.
- Curriculum.Tests: 2663 kiểm tra hồi quy Domain/model/seed/PostgreSQL/API thành công. Fixture seed nhắm đúng migration seed để kiểm tra rollback của nó độc lập với những migration thêm sau.
- Build toàn `RealityLoop.slnx`: 0 lỗi; 18 warning NU1903 từ dependency Microsoft.Bcl.Cryptography 10.0.2 hiện có ở các project.
- Up/reapply giữ nguyên fingerprint mọi bảng nguồn, user/profile, audio và các kết quả module đã tồn tại trước migration; profile cleanup giữ dữ liệu của profile khác.

Các lượt xác minh chỉ dùng database test cô lập. DB ứng dụng chưa được cập nhật trong tác vụ này; chạy lệnh migration ở trên để áp dụng vào môi trường của bạn.

Kết quả kiểm thử HTTP và tích hợp Today sau bước API được ghi trong [learning-lessons-api.md](learning-lessons-api.md).
