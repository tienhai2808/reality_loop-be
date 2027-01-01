# Lộ trình học — cấu trúc khóa học, nhóm bài và hoạt động

Module Curriculum tổ chức nội dung học theo chuỗi LearningCourse → LearningUnit → LearningLesson → LearningLessonActivity. Một activity tham chiếu nội dung của module nguồn. Khóa học thuộc một language và mọi node con cùng ngôn ngữ đó.

Phạm vi bước này gồm bốn entity cấu trúc, ba entity dịch, enum, input nguồn có kiểm soát, EF mappings, constraints/index, migration và kiểm thử. Migration cấu trúc khởi tạo catalog rỗng; migration `20261231032221_SeedIntroductoryCurriculum` sau đó bổ sung hai lộ trình nhập môn Nhật/Đức, 16 unit, 49 lesson và 337 activity. Xem [dữ liệu và triển khai seed](curriculum-seed.md). API khám phá lộ trình và nguồn hoạt động được mô tả trong [curriculum-api.md](curriculum-api.md). Lượt học, receipt kết quả module, tiến độ cá nhân và Today được mô tả trong [learning-lessons-api.md](learning-lessons-api.md).

## Bố cục code

- `Domain/Curriculum` giữ bảy entity, LearningActivityKind và LearningActivitySource.
- `Infrastructure/Persistence/Configurations` chứa mapping của từng entity và CurriculumConstraints.
- `ApplicationDbContext` đăng ký bảy DbSet. Các configuration được quét bằng cơ chế hiện có.
- `Persistence/Migrations` chứa migration và snapshot EF.
- `tests/Curriculum.Tests` kiểm tra Domain, model và PostgreSQL thực tế.

## Các field chung

| Field | DB | Ý nghĩa |
| --- | --- | --- |
| Id | bigint PK | ID dương do caller cấp qua Snowflake/IIdGenerator, ValueGeneratedNever |
| Version | bigint, default1 | Concurrency token, tăng checked sau thay đổi |
| CreatedAt | timestamptz, default now() | Mốc tạo, Domain chuyển UTC |
| UpdatedAt | timestamptz | Mốc cập nhật UTC, bằng hoặc sau CreatedAt/lần cập nhật trước |

Entity dùng private constructor và setters được kiểm soát. Chuỗi required được trim, normalize NFC và kiểm tra ký tự null qua FoundationContentValidation. Code tối đa64, lowercase ASCII, bắt đầu bằng chữ và gồm chữ/số/gạch ngang. Locale dùng LanguageTag.Normalize, tối đa35 ký tự với các dạng như vi, en, en-us, zh-hant.

## LearningCourse → learning_courses

| Field riêng | DB | Chức năng |
| --- | --- | --- |
| LanguageId | bigint, required FK | Ngôn ngữ đích của toàn khóa |
| Code | varchar64, required | Mã ổn định trong language |
| NativeTitle | varchar200, required | Tên khóa bằng ngôn ngữ đích |
| NativeDescription | varchar4000, required | Giới thiệu và mục tiêu của khóa |
| IsPublished | boolean, default false | Trạng thái biên tập/xuất bản |
| SortOrder | integer, default0 | Thứ tự hiển thị, không âm |

`Create(...)` kiểm tra ID, code/text và sort order. `Update(nativeTitle, nativeDescription, isPublished, sortOrder, now)` kiểm tra toàn bộ input/version trước khi đổi state. LanguageId và Code giữ nguyên sau tạo.

UNIQUE `(language_id, code)` và alternate key `(id, language_id)`. FK LanguageId tới languages dùng RESTRICT. Ngôn ngữ có khóa tham chiếu được bảo vệ khi xóa. Quản trị có thể dùng trạng thái language/khóa để kiểm soát hiển thị.

## LearningUnit → learning_units

| Field riêng | DB | Chức năng |
| --- | --- | --- |
| LearningCourseId | bigint, required | Khóa học cha |
| LanguageId | bigint, required | Ngôn ngữ kế thừa course |
| Code | varchar64, required | Mã ổn định trong course |
| NativeTitle | varchar200, required | Tên nhóm bài |
| NativeDescription | varchar4000, required | Chủ đề/mục tiêu của nhóm bài |
| IsPublished, SortOrder | boolean, integer | Xuất bản và thứ tự trong course |

Factory nhận entity course, lấy parent ID/language từ course và kiểm tra thời điểm tạo bằng hoặc sau parent. Method Update thay text/publication/order cùng Version/UpdatedAt. Parent và Code giữ nguyên.

FK `(learning_course_id, language_id)` → learning_courses `(id, language_id)`, CASCADE. UNIQUE `(learning_course_id, code)` và alternate key `(id, language_id)`.

## LearningLesson → learning_lessons

| Field riêng | DB | Chức năng |
| --- | --- | --- |
| LearningUnitId | bigint, required | Nhóm bài cha |
| LanguageId | bigint, required | Ngôn ngữ kế thừa unit |
| Code | varchar64, required | Mã ổn định trong unit |
| NativeTitle | varchar200, required | Tên bài học |
| NativeObjective | varchar1000, required | Kết quả cụ thể người học hướng tới sau bài |
| IsPublished, SortOrder | boolean, integer | Xuất bản và thứ tự trong unit |

Factory nhận unit và kế thừa language; kiểm tra parent/timestamp tương tự LearningUnit. Update thay title/objective/publication/order qua validation chung.

FK `(learning_unit_id, language_id)` → learning_units `(id, language_id)`, CASCADE. UNIQUE `(learning_unit_id, code)` và alternate key `(id, language_id)`.

## Bản dịch course/unit/lesson

Ba bảng theo convention source revision của Reading.

| Entity/table | FK nguồn | Field văn bản | Marker revision nguồn |
| --- | --- | --- | --- |
| LearningCourseTranslation / learning_course_translations | LearningCourseId | Title200, Description4000 | CourseVersion |
| LearningUnitTranslation / learning_unit_translations | LearningUnitId | Title200, Description4000 | UnitVersion |
| LearningLessonTranslation / learning_lesson_translations | LearningLessonId | Title200, Objective1000 | LessonVersion |

Mỗi entity có Id, Locale35, Version và CreatedAt/UpdatedAt. Văn bản required. Factory nhận nguồn, normalize locale và chụp Version nguồn. Update nhận cùng source ID, kiểm tra timestamp và cập nhật source version marker cùng text/version của bản dịch. Locale và parent giữ nguyên.

UNIQUE `(parent_id, locale)` cũng bao phủ prefix FK. FK nguồn dùng CASCADE. CHECK ID/version marker dương, locale chuẩn, text có nội dung và timestamps hợp lệ. SourceVersion là scalar snapshot để bản dịch cũ giữ được marker khi nguồn được sửa. API tương lai chọn bản dịch hiện hành bằng marker bằng Version nguồn, ưu tiên locale yêu cầu rồi en.

## LearningLessonActivity → learning_lesson_activities

| Field riêng | DB | Chức năng |
| --- | --- | --- |
| LearningLessonId | bigint, required | Bài học cha |
| LanguageId | bigint, required | Ngôn ngữ kế thừa lesson |
| Code | varchar64, required | Định danh hoạt động ổn định trong bài |
| Kind | varchar32, required | Tên enum LearningActivityKind |
| WritingSystemId | bigint? | Bảng chữ nguồn |
| WritingSystemItemId | bigint? | Ký tự dùng luyện viết tay |
| PronunciationRuleId | bigint? | Quy tắc phát âm nguồn |
| VocabularyEntryId | bigint? | Từ nguồn và cầu nối language của nghĩa |
| VocabularySenseId | bigint? | Nghĩa cụ thể phục vụ học/ôn từ vựng |
| GrammarPointId | bigint? | Điểm ngữ pháp nguồn |
| LearningTopicId | bigint? | Chủ đề nguồn để học/luyện/nghe |
| ReadingPassageId | bigint? | Đoạn văn nguồn để đọc/luyện đọc |
| IsPublished, SortOrder | boolean, integer | Xuất bản và thứ tự hoạt động |

Các ID nguồn nullable được kiểm soát bằng CHECK theo Kind và FK thực. Source ID, Kind, lesson, language và Code giữ nguyên sau tạo. `Update(isPublished, sortOrder, now)` đổi trạng thái/thứ tự và tăng Version. Một nguồn có thể xuất hiện ở nhiều bước với Code riêng, ví dụ học một điểm ngữ pháp rồi luyện điểm đó.

### Các loại hoạt động và nguồn tương ứng

| LearningActivityKind | Field nguồn bắt buộc |
| --- | --- |
| WritingSystemStudy | WritingSystemId |
| WritingSystemPractice | WritingSystemId |
| HandwritingPractice | WritingSystemId + WritingSystemItemId |
| PronunciationStudy | PronunciationRuleId |
| VocabularyStudy | VocabularyEntryId + VocabularySenseId |
| GrammarStudy | GrammarPointId |
| GrammarPractice | GrammarPointId |
| LearningTopicStudy | LearningTopicId |
| LearningTopicPractice | LearningTopicId |
| ListeningPractice | LearningTopicId |
| ReadingStudy | ReadingPassageId |
| ReadingPractice | ReadingPassageId |

Kind lưu tên string và có enum CHECK. CHECK source yêu cầu đúng tập cột của từng loại bằng num_nonnulls và các điều kiện IS NOT NULL. Các nguồn còn lại null, source ID hiện diện phải dương. VocabularyStudy giữ nghĩa cụ thể vì VocabularyLearning theo dõi mỗi sense. HandwritingPractice giữ ký tự cụ thể để chọn template/revision khả dụng ở bước thực hiện.

### LearningActivitySource

Input bất biến có các factory ForWritingSystem, ForHandwriting, ForPronunciation, ForVocabulary, ForGrammar, ForTopic, ForReading. Mỗi factory chỉ nhận kind phù hợp loại nguồn. Vocabulary và handwriting kiểm tra quan hệ entry/sense, system/item. Input giữ language, các ID và source UpdatedAt lớn nhất để activity kiểm tra scope/timestamp.

`LearningLessonActivity.Create(...)` nhận lesson và input này, từ đó xác minh language khớp trước khi lưu ID. Đây là bước biên soạn catalog, cho phép kết nối nguồn/cha đang ở dạng draft. Việc bắt đầu học cần kiểm tra publication của toàn hierarchy, language và điều kiện sẵn sàng của module nguồn.

### Ràng buộc quan hệ

- FK `(learning_lesson_id, language_id)` → learning_lessons `(id, language_id)`, CASCADE.
- FK `(writing_system_id, language_id)` → writing_systems `(id, language_id)`.
- FK `(writing_system_item_id, writing_system_id)` → writing_system_items `(id, writing_system_id)`.
- FK `(pronunciation_rule_id, language_id)` → pronunciation_rules `(id, language_id)`.
- FK `(vocabulary_entry_id, language_id)` → vocabulary_entries `(id, language_id)`.
- FK `(vocabulary_sense_id, vocabulary_entry_id)` → vocabulary_senses `(id, vocabulary_entry_id)`.
- FK `(grammar_point_id, language_id)` → grammar_points `(id, language_id)`.
- FK `(learning_topic_id, language_id)` → learning_topics `(id, language_id)`.
- FK `(reading_passage_id, language_id)` → reading_passages `(id, language_id)`.

Tám FK nguồn dùng RESTRICT. Nhờ đó DB chặn nguồn ngoại ngữ, nghĩa của từ khác hoặc ký tự của bảng chữ khác ngay cả khi ghi SQL trực tiếp. Xóa course cascade toàn unit/lesson/activity và các bản dịch thuộc course đó. Nguồn nội dung vẫn do module nguồn quản lý.

Migration bổ sung năm alternate key cần thiết ở writing_systems, writing_system_items, pronunciation_rules, vocabulary_senses, grammar_points. Các principal key của vocabulary_entries, learning_topics và reading_passages đã có từ module trước.

## Index và invariant

- Bốn bảng cấu trúc có CHECK ID/FK/version dương, code hợp lệ, sort order không âm, UpdatedAt≥CreatedAt và required text có nội dung.
- Course có index `(language_id, sort_order, id)` cho phân trang theo ngôn ngữ.
- Unit/lesson/activity có index `(parent_id, language_id, sort_order, id)` bao phủ FK cha và phân trang cùng language của parent.
- Code unique trong phạm vi parent. Translation locale unique trong parent.
- Tám index nguồn activity là index ghép tương ứng FK với filter SourceId IS NOT NULL để giảm lưu trữ các hàng có nguồn khác loại.
- Thứ tự SortOrder cho phép bằng nhau, ID là tie-break. Tiến trình đọc tương lai dùng keyset cùng parent/language.

Version là concurrency token trên cả bảy entity. Các phép tăng được checked trước khi gán state. Snapshot đầu vào và bindings bất biến giữ ID ổn định cho bước tích hợp tiến độ sau này. Khi cần nguồn/kind/parent khác, tạo activity/node với định danh phù hợp thay đổi nội dung.

## Publication và lưu dữ liệu khi tích hợp API

Các cờ publication độc lập phục vụ biên soạn. Bước đọc công khai kiểm tra toàn chuỗi course/unit/lesson/activity cùng language đang bật. Bước thực hiện activity kiểm tra nguồn còn tồn tại/được xuất bản, bản dịch phù hợp và điều kiện module như audio, template hoặc số câu luyện.

Một thao tác biên soạn nhiều node có thể lưu qua cùng SaveChanges để EF tạo transaction. Với nhiều lần ghi hoặc kiểm tra source xen kẽ, caller dùng transaction và version/source guard phù hợp. Conflict cần rollback/reload trước retry. Kiểm thử đã xác minh một lỗi unique ở activity rollback cả course/unit/lesson trong batch đó.

API/lượt học sau này có thể chụp nội dung và revision khi phát bài như các module luyện hiện tại. Course/Unit/Lesson Version phản ánh các field của entity tương ứng. Các node con có version riêng, việc thêm/sửa child được theo dõi ở child và cần quy tắc xuất bản/phiên học của bước tích hợp.

## Migration và lệnh backend

Migration `20261220102515_AddLearningCurriculum` tạo bảy bảng, constraints/index và thêm năm unique key nguồn. Dữ liệu của các module đang tồn tại được giữ nguyên qua migration.

Down khóa bảy bảng trong cùng transaction rồi kiểm tra dữ liệu đã biên soạn. Khi có dữ liệu, rollback migration bị từ chối để bảo vệ nội dung. Khi trống, Down xóa bảy bảng và năm key vừa thêm.

Từ root backend, với connection string hiện có trong user-secrets.

```bash
dotnet restore RealityLoop.slnx
dotnet build RealityLoop.slnx --no-restore
dotnet ef database update --project src/Infrastructure --startup-project src/Api -- --environment Development
```

Migration trong tác vụ này được xác minh trên PostgreSQL riêng. DB triển khai áp dụng bằng lệnh ở trên trong môi trường tương ứng.

## Kiểm thử

```bash
# Domain và EF model
dotnet run --project tests/Curriculum.Tests

# Thêm PostgreSQL, DB riêng ban đầu rỗng và có tên chính xác curriculum_tests
CURRICULUM_TEST_DATABASE='Host=localhost;Port=55449;Database=curriculum_tests;Username=postgres;Password=YOUR_TEST_PASSWORD' \
  dotnet run --project tests/Curriculum.Tests
```

Runner kiểm tra đủ12 kind, scope language/parent, Unicode/code/locale, text limits, source revision của bản dịch, overflow/atomic mutation, enum persistence, mọi FK source, type/source CHECK, unique, optimistic concurrency trên cả bảy entity, batch rollback, cascade và Up/Down/reapply. Fingerprint đối chiếu mọi bảng ở baseline trước migration, gồm user/profile, audio URL và lượt luyện đọc đã tồn tại. Các thao tác dữ liệu thực hiện trong DB test cô lập.

## Kết quả xác minh

Ngày 2026-12-20 trên PostgreSQL17 cô lập.

- Curriculum.Tests qua317 kiểm tra Domain/model/PostgreSQL.
- ReadingPractice.Tests qua500 kiểm tra hồi quy Domain/model/PostgreSQL/API.
- Reading.Tests qua1413 kiểm tra hồi quy Domain/model/seed/PostgreSQL/API.
- Migration Up giữ dữ liệu cũ, Down bảo vệ nội dung đã biên soạn, Down khi trống và reapply đều được xác minh.
- Build toàn solution thành công. Các lượt build ghi nhận warning CS8604 tại OAuth hiện có, NU1903 cho dependency Microsoft.Bcl.Cryptography10.0.2 và NU1900 khi truy cập metadata audit NuGet.

Hai helper fingerprint của test migration Reading/ReadingPractice được cập nhật để giữ cố định danh sách bảng ở baseline trước migration. Mỗi lần đối chiếu tiếp tục kiểm tra đầy đủ các bảng đó khi những migration mới thêm bảng khác.

Kiểm tra hồi quy bổ sung trên Domain/scoring/scheduler gồm Grammar7484, Handwriting81 và VocabularyLearning63 kiểm tra đều qua. Các lượt này chạy chế độ Domain của từng suite. Build cuối toàn solution có0 lỗi, với warning NU1903 và NU1900 đã ghi nhận ở trên.

Kết quả kiểm thử sau migration seed và cơ chế bảo vệ rollback dữ liệu nhập môn nằm trong [curriculum-seed.md](curriculum-seed.md).
