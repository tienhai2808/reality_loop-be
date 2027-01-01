# API khám phá lộ trình và tích hợp FE

API phục vụ màn hình chọn khóa học, nhóm bài, bài học và mở từng hoạt động bằng các module hiện có. Cấu trúc catalog nằm trong [curriculum-model.md](curriculum-model.md). Các GET trả nội dung đã xuất bản, bản dịch hiện hành và metadata nguồn để FE điều hướng.

Sau migration `20261231032221_SeedIntroductoryCurriculum`, catalog có sẵn khóa `intro` cho Nhật và Đức: 8 unit/ngôn ngữ, tổng 49 lesson và 337 activity, đầy đủ Việt/Anh. Xem [nội dung seed và lệnh BE](curriculum-seed.md). Phiên học, ghi nhận hoạt động, tiến độ lesson và bài kế tiếp đã có trong [learning-lessons-api.md](learning-lessons-api.md). Các lượt luyện từ vựng, bảng chữ, ngữ pháp, chủ đề, nghe và đọc tiếp tục dùng API của module tương ứng.

## Chạy backend

Dùng .NET10 và connection string đã cấu hình trong user-secrets tại root backend.

```bash
dotnet restore RealityLoop.slnx
dotnet build RealityLoop.slnx --no-restore
dotnet ef database update --project src/Infrastructure --startup-project src/Api -- --environment Development
dotnet run --project src/Api --launch-profile http
```

Schema cần migration `20261220102515_AddLearningCurriculum` của bước model. Bước API sử dụng schema đó. Kiểm thử triển khai này chạy PostgreSQL cô lập.

## Route và contract chung

Prefix `/api/v1/languages/{languageCode}/learning-courses`. Trong bảng, `C` là prefix này, `U` là `C/{courseCode}/units/{unitCode}`, `L` là `U/lessons/{lessonCode}`.

| Method | Route | Phục vụ |
| --- | --- | --- |
| GET | `C` | Danh sách khóa theo ngôn ngữ |
| GET | `C/{courseCode}` | Giới thiệu khóa học |
| GET | `C/{courseCode}/units` | Nhóm bài theo thứ tự |
| GET | `U` | Chi tiết nhóm bài |
| GET | `U/lessons` | Các bài học của nhóm |
| GET | `L` | Chi tiết mục tiêu bài học |
| GET | `L/activities` | Hoạt động của bài và trạng thái khả dụng |
| GET | `L/activities/{activityCode}` | Metadata mới nhất của một hoạt động trước khi mở module nguồn |

Tất cả cần `Authorization: Bearer ACCESS_TOKEN`, áp dụng policy `learning-content` hiện có và trả `Cache-Control: no-store`. Dùng cơ chế refresh token hiện tại của FE. Catalog dùng chung cho người dùng đã xác thực.

Language lấy từ `LearningProfile.targetLanguage`. Locale nên lấy từ `LearningProfile.explanationLanguage`, ví dụ `vi`, để thống nhất với các API phát bài luyện dựa vào profile. Locale tùy chọn, mặc định en, normalize lowercase qua LanguageTag. Code normalize theo convention catalog, tối đa64 ký tự ASCII chữ/số/gạch ngang và bắt đầu bằng chữ.

ID Snowflake trả string, FE giữ nguyên chuỗi. Version là số nguyên dương. Enum trả tên chuỗi. UpdatedAt là ISO8601 UTC.

### Pagination

Bốn endpoint danh sách dùng `locale`, `pageSize` mặc định20 trong khoảng1–100 và `after` tùy chọn. Response có `items`, `nextCursor` nullable. Gửi lại nextCursor đã URL-encode vào after, giữ language/path/locale/pageSize nhất quán. Thứ tự `(sortOrder,id)`, cursor tối đa30 ký tự.

Trang cuối hoặc parent hợp lệ chưa có child xuất bản trả items rỗng và nextCursor null. Language thiếu/tắt hoặc bất kỳ parent trong path thiếu/ẩn trả404. Cursor theo dữ liệu catalog hiện tại. Khi nội dung/thứ tự thay đổi, FE có thể tải lại trang đầu để đồng bộ.

## Publication và bản dịch

Mỗi cấp kiểm tra đầy đủ language đang bật và mọi ancestor đã xuất bản. Unit/lesson/activity phải thuộc đúng parent cùng ngôn ngữ trong URL. Child đã ẩn bị bỏ khỏi danh sách và trả404 khi gọi detail.

Bản dịch của course/unit/lesson phải có CourseVersion/UnitVersion/LessonVersion bằng Version nguồn. Chọn locale yêu cầu, tiếp theo en. Khi thiếu cả hai bản dịch hiện hành, title và phần mô tả/mục tiêu dùng nội dung gốc. Source sửa revision sẽ khiến bản dịch cũ ngừng được chọn cho tới khi refresh.

`translationLocale` là locale được chọn, nullable khi dùng native. `isTranslationFallback` true khi locale thực tế khác locale yêu cầu hoặc đang dùng native. `translationVersion` là revision bản dịch được chọn. `version` và `updatedAt` mô tả node nguồn.

## Response course, unit và lesson

### Danh sách khóa

```http
GET /api/v1/languages/de/learning-courses?locale=vi&pageSize=20
Authorization: Bearer ACCESS_TOKEN
```

Mỗi item gồm `id`, `languageCode`, `code`, `nativeTitle`, `title`, `translationLocale`, `isTranslationFallback`, `translationVersion`, `sortOrder`, `version`, `updatedAt`, `unitCount`.

Summary giới hạn metadata. `GET C/{courseCode}` trả `course` là item summary, thêm `nativeDescription` và `description` theo locale đã chọn.

### Nhóm bài

`GET C/{courseCode}/units` trả item gồm `id`, `learningCourseId`, `code`, `nativeTitle`, `title`, metadata bản dịch/version/thứ tự và `lessonCount`.

`GET U` trả `unit` là summary cùng `nativeDescription`, `description`.

### Bài học

`GET U/lessons` trả item gồm `id`, `learningUnitId`, `code`, `nativeTitle`, `title`, metadata bản dịch/version/thứ tự và `activityCount`.

`GET L` trả `lesson` là summary cùng `nativeObjective`, `objective`. FE dùng objective để mô tả điều người học hướng tới ở bài này.

Ba counter chỉ đếm child trực tiếp đang xuất bản. Activity có nguồn tạm thời thiếu điều kiện vẫn được đếm để giữ đúng cấu trúc bài.

## Response hoạt động

`GET L/activities?locale=vi` trả các item với cấu trúc sau.

| Field | Ý nghĩa |
| --- | --- |
| `id`, `learningLessonId`, `code` | Định danh hoạt động và bài cha |
| `kind` | LearningActivityKind, dùng để chọn module FE |
| `sortOrder`, `version`, `updatedAt` | Thứ tự và revision activity |
| `bindings` | Các ID nguồn có kiểu rõ ràng |
| `source` | Metadata của nguồn còn được xuất bản, nullable |
| `isAvailable` | Nguồn thỏa điều kiện mở/học tại snapshot request |
| `unavailableReason` | Lý do nullable khi khả dụng |
| `availableQuestionCount` | Pool câu hỏi thực tế cho loại luyện, nullable với loại học/viết tay |
| `minQuestionCount`, `maxQuestionCount`, `defaultQuestionCount` | Giới hạn của module luyện tương ứng, nullable với loại học/viết tay |

### Typed bindings

Bindings gồm `writingSystemId`, `writingSystemItemId`, `pronunciationRuleId`, `vocabularyEntryId`, `vocabularySenseId`, `grammarPointId`, `learningTopicId`, `readingPassageId`. Tập ID có giá trị đúng theo Kind, các field khác null.

| Kind | Binding có giá trị | FE mở |
| --- | --- | --- |
| WritingSystemStudy | writingSystemId | Bảng chữ theo source.code |
| WritingSystemPractice | writingSystemId | Lượt luyện bảng chữ theo source.code |
| HandwritingPractice | writingSystemId, writingSystemItemId | Template cụ thể của ký tự |
| PronunciationStudy | pronunciationRuleId | Quy tắc phát âm theo source.code |
| VocabularyStudy | vocabularyEntryId, vocabularySenseId | Từ/nghĩa cụ thể, có thể thêm nghĩa vào flashcard qua module VocabularyLearning |
| GrammarStudy | grammarPointId | Điểm ngữ pháp theo source.code |
| GrammarPractice | grammarPointId | Phát bài cho điểm ngữ pháp đó |
| LearningTopicStudy | learningTopicId | Chủ đề theo source.code |
| LearningTopicPractice | learningTopicId | Phát lượt luyện chủ đề |
| ListeningPractice | learningTopicId | Phát lượt nghe chủ đề |
| ReadingStudy | readingPassageId | Đoạn đọc theo source.code |
| ReadingPractice | readingPassageId | Phát lượt luyện đọc theo source.code/version |

Source có `code`, `relatedCode`, `nativeTitle`, `title`, `translationLocale`, `isTranslationFallback`, `version`, `relatedVersion`, `templateId`, `templateRevision`, `templateVersion`.

- Code là mã nguồn dùng trong route của module. Với handwriting, code là writing-system code, relatedCode là mã ký tự. Với vocabulary, code là entry code, relatedCode là sense code.
- NativeTitle là nhãn bằng ngôn ngữ đích. Title chọn bản dịch phù hợp theo convention của module nguồn. Với vocabulary, title lấy nghĩa đã dịch, nativeTitle là từ gốc. Ký tự viết tay dùng symbol và locale null.
- Version là revision nguồn chính. RelatedVersion phản ánh item ký tự/sense khi có. ReadingPractice dùng source.version làm passageVersion khi phát lượt.
- Handwriting chọn template xuất bản có Symbol khớp item hiện tại và Revision cao nhất. Các field template cung cấp định danh/revision để tải template qua API hiện có.

Metadata giới hạn ở nhãn, định danh và khả năng sử dụng. Nội dung học đầy đủ và feedback được lấy từ API module nguồn.

### Khả năng sử dụng

| Kind luyện | Điều kiện và pool |
| --- | --- |
| WritingSystemPractice | Pool trong cùng transcription system, mỗi ký tự có ít nhất một lựa chọn thực sự sai so với mọi reading hợp lệ của ký tự đó. Chọn group có pool câu khả dụng lớn nhất, giới hạn1–20 |
| GrammarPractice | Exercise xuất bản và có bản dịch instruction/explanation trong locale yêu cầu hoặc en, giới hạn5–10 |
| LearningTopicPractice | Item thuộc topic và vocabulary đã xuất bản cùng ngôn ngữ, giới hạn5–10 |
| ListeningPractice | Dùng query Eligible của module nghe, có audio và distractor không mơ hồ, giới hạn5–10 |
| ReadingPractice | Dùng query CurrentQuestions của module đọc, source revision/bản dịch/số options khớp, giới hạn1–100 |
| HandwritingPractice | Có template xuất bản khớp symbol hiện tại của đúng ký tự |

Các loại Study cần nguồn còn xuất bản đúng ngôn ngữ. Các module có thể trả phần giải thích/bản dịch theo khả năng của nguồn hiện tại.

Lý do không khả dụng gồm `SourceUnavailable` khi nguồn ẩn/thiếu, `InsufficientQuestions` khi pool thấp hơn minimum, `MissingTemplate` khi ký tự thiếu template phù hợp. Nguồn ẩn trả source null để bảo vệ metadata draft. Activity đã xuất bản vẫn xuất hiện ở vị trí của nó với trạng thái tương ứng.

Availability phản ánh snapshot metadata. Khi mở, FE nên tải detail activity mới rồi gọi API nguồn. Các endpoint nguồn tiếp tục xác minh profile, language, revision và điều kiện phát bài tại thời điểm thao tác. Nếu có lỗi source thay đổi, tải lại activity/options phù hợp.

## Luồng ghép FE

1. Lấy profile đang dùng, targetLanguage và explanationLanguage.
2. Tải courses theo language/locale. Chọn khóa → tải detail và units.
3. Chọn unit → tải detail và lessons. Chọn lesson → tải objective và trang activities.
4. Hiển thị hoạt động theo sortOrder/id. Dùng unavailableReason để giải thích trạng thái nút.
5. Khi chọn hoạt động khả dụng, refresh detail rồi mở component/module dựa vào kind và bindings/source.
6. Với bài luyện, chọn questionCount trong min/max và không vượt availableQuestionCount. Có thể bắt đầu từ `Math.min(defaultQuestionCount, availableQuestionCount)` sau khi isAvailable=true.
7. Dùng profileId cùng targetLanguage khi gọi module cá nhân. Các module luyện ghi lịch sử/tiến độ riêng theo contract hiện có.

Query key nên gồm languageCode, locale và toàn bộ path/cursor. Khi đổi profile/language/locale, hủy request cũ và xóa state đang chọn không còn cùng scope. ID giữ string xuyên suốt. Khi nội dung thay đổi hoặc bắt đầu bài gặp404/409, tải lại catalog/activity/options liên quan.

### Ví dụ TypeScript điều hướng sang API nguồn

Ví dụ trả request cho API wrapper hiện có. Path đã gồm `/api/v1`. Giao diện có thể dùng cùng thông tin để mở component phù hợp trước khi gọi request.

```ts
type ActivityKind =
  | "WritingSystemStudy" | "WritingSystemPractice" | "HandwritingPractice"
  | "PronunciationStudy" | "VocabularyStudy" | "GrammarStudy" | "GrammarPractice"
  | "LearningTopicStudy" | "LearningTopicPractice" | "ListeningPractice"
  | "ReadingStudy" | "ReadingPractice";
type Activity = {
  kind: ActivityKind;
  isAvailable: boolean;
  unavailableReason: string | null;
  availableQuestionCount: number | null;
  defaultQuestionCount: number | null;
  source: { code: string; version: number; templateId: string | null } | null;
  bindings: { vocabularySenseId: string | null; writingSystemItemId: string | null };
};
type ModuleRequest = { method: "GET" | "POST"; path: string; body?: object };

function moduleRequest(activity: Activity, profileId: string, language: string, locale: string, requestId: string): ModuleRequest {
  if (!activity.isAvailable || !activity.source) throw new Error(activity.unavailableReason ?? "Nguồn chưa khả dụng");
  const code = encodeURIComponent(activity.source.code);
  const catalog = `/api/v1/languages/${encodeURIComponent(language)}`;
  const profile = `/api/v1/learning-profiles/${encodeURIComponent(profileId)}`;
  const query = new URLSearchParams({ locale }).toString();
  const count = Math.min(activity.defaultQuestionCount ?? 1, activity.availableQuestionCount ?? 1);
  switch (activity.kind) {
    case "WritingSystemStudy": return { method: "GET", path: `${catalog}/writing-systems/${code}?${query}` };
    case "WritingSystemPractice": return { method: "POST", path: `${profile}/writing-systems/${code}/practice-sessions`, body: { questionCount: count } };
    case "HandwritingPractice": {
      if (!activity.source.templateId) throw new Error("Thiếu template");
      return { method: "GET", path: `${profile}/writing-systems/${code}/handwriting-templates/${encodeURIComponent(activity.source.templateId)}` };
    }
    case "PronunciationStudy": return { method: "GET", path: `${catalog}/pronunciation-rules/${code}?${query}` };
    case "VocabularyStudy": return { method: "GET", path: `${catalog}/vocabulary/${code}` };
    case "GrammarStudy": return { method: "GET", path: `${catalog}/grammar-points/${code}?${query}` };
    case "GrammarPractice": return { method: "POST", path: `${profile}/grammar-practice/sessions`, body: { grammarPointCode: activity.source.code, questionCount: count } };
    case "LearningTopicStudy": return { method: "GET", path: `${catalog}/learning-topics/${code}?${query}` };
    case "LearningTopicPractice": return { method: "POST", path: `${profile}/learning-topic-practice/sessions`, body: { requestId, topicCode: activity.source.code, questionCount: count } };
    case "ListeningPractice": return { method: "POST", path: `${profile}/listening-practice/sessions`, body: { requestId, topicCode: activity.source.code, questionCount: count } };
    case "ReadingStudy": return { method: "GET", path: `${catalog}/reading-passages/${code}?${query}` };
    case "ReadingPractice": return { method: "POST", path: `${profile}/reading-practice/sessions`, body: { requestId, passageCode: activity.source.code, passageVersion: activity.source.version, questionCount: count } };
  }
}
```

Với VocabularyStudy, dùng bindings.vocabularySenseId để chọn đúng nghĩa trong trang senses của entry. Nếu người dùng thêm nghĩa vào danh sách học, gọi PUT `/api/v1/learning-profiles/{profileId}/vocabulary-senses/{senseId}/learning-progress`, rồi dùng DTO/module flashcard hiện có.

RequestId cho các API hỗ trợ receipt được tạo một lần bằng `crypto.randomUUID()` cho thao tác bắt đầu và giữ nguyên khi retry lỗi mạng. Template GET mở canvas theo module viết tay, sau đó nộp nét theo [handwriting-api.md](handwriting-api.md).

## Error và query budget

| Status | Ý nghĩa và xử lý |
| --- | --- |
| 400 | Language/code/locale/cursor/pageSize sai, sửa query theo contract |
| 401 | Xử lý auth/refresh token hiện tại |
| 404 | Node/ancestor thiếu hoặc ẩn, language thiếu/tắt, tải lại parent hoặc điều hướng lên cấp trên |
| 429 | Tôn trọng Retry-After |

API trả ProblemDetails theo middleware hiện có. Một activity tạm thiếu nguồn vẫn có thể trả200 với isAvailable=false. Trạng thái này giúp FE giữ cấu trúc bài học và giải thích lý do.

List/detail course/unit/lesson dùng một SQL thông thường. List rỗng chạy thêm một SQL kiểm tra parent/language. Page được giới hạn trước khi tra bản dịch và đếm child. Detail thiếu node dùng một SQL.

Activity list/detail có dữ liệu dùng hai SQL trong transaction RepeatableRead. Lần đầu đọc tối đa pageSize+1 activity đúng hierarchy. Lần sau đọc metadata của tối đa100 activity bằng một UNION ALL batch cho các loại nguồn. Page rỗng cần hai SQL để phân biệt parent hợp lệ; activity detail thiếu dùng một SQL. Các query dùng AsNoTracking, tham số hóa và CancellationToken. Projection nguồn giới hạn metadata, số câu và template reference.

## Kiểm thử

```bash
dotnet build RealityLoop.slnx --no-restore
# Domain/model
dotnet run --project tests/Curriculum.Tests --no-build
# Migration, constraint và HTTP trên database riêng ban đầu rỗng
CURRICULUM_TEST_DATABASE='Host=localhost;Port=55450;Database=curriculum_tests;Username=postgres;Password=YOUR_TEST_PASSWORD' \
  dotnet run --project tests/Curriculum.Tests --no-build
```

Đặt tên biến môi trường là CURRICULUM_TEST_DATABASE trong lệnh integration. Runner chặn tên database khác hoặc DB đã có bảng. Suite biên soạn fixture kiểm thử riêng, kiểm tra các cấp publication, locale/source revision, đủ12 kind, pagination, readiness, auth/rate limit, query budget, read-only fingerprint và source đổi giữa hai câu SQL.

## Kiến trúc và kết quả xác minh

Api giữ controller và request contract. Application giữ tám query/handler, DTO, policy khả dụng và ICurriculumReadRepository. Infrastructure thực hiện projection, lọc hierarchy và batch nguồn. Domain dùng bảy entity Curriculum của bước model. Handler/repository đăng ký trực tiếp qua DI theo codebase.

Ngày 2026-12-20 trên PostgreSQL17 cô lập.

- Curriculum.Tests qua765 kiểm tra Domain/model/PostgreSQL/HTTP.
- ReadingPractice.Tests qua500 kiểm tra hồi quy Domain/model/PostgreSQL/API.
- Reading.Tests qua1413 kiểm tra hồi quy Domain/model/seed/PostgreSQL/API.
- Suite kiểm tra trang100 activity, pool bảng chữ có alias/multiple transcription systems và mở lượt luyện qua API bảng chữ thực tế.
- Activity/source snapshot được kiểm tra bằng writer độc lập thay publication giữa hai SELECT.
- Build toàn solution thành công. Các lượt build ghi nhận warning OAuth CS8604 hiện có, NU1903 tại Microsoft.Bcl.Cryptography10.0.2 và NU1900 khi truy cập metadata audit NuGet.

Kết quả kiểm thử sau khi bổ sung lộ trình nhập môn và hướng dẫn áp dụng nằm trong [curriculum-seed.md](curriculum-seed.md).
