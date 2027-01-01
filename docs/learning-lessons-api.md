# API học theo lộ trình — tích hợp FE

Module này biến curriculum thành luồng học có phiên, tiếp tục được sau khi rời app, xác minh kết quả luyện và lưu tiến độ hoàn thành bài. Catalog course/unit/lesson/activity tiếp tục dùng [curriculum-api.md](curriculum-api.md); dữ liệu nhập môn Nhật/Đức và lệnh khởi tạo audio nằm trong [curriculum-seed.md](curriculum-seed.md).

## Chạy backend

Tại root `backend`, dùng cấu hình DB, OAuth và storage/user-secrets hiện có:

```bash
dotnet ef database update --project src/Infrastructure --startup-project src/Api -- --environment Development
dotnet run --project src/Api --launch-profile http
```

API dùng ba bảng của migration `20261231040419_AddLearningLessonSessionsAndProgress`; không thêm migration, package hoặc appsettings ở bước API. Các lượt kiểm thử sử dụng DB cô lập. DB ứng dụng cần áp dụng migration bằng lệnh trên. Nếu audio chưa được upload/gắn URL, chạy initializer theo tài liệu seed/audio hiện có.

## Quy ước chung

- Prefix đầy đủ: `/api/v1/learning-profiles/{profileId}/learning-lessons`.
- Bearer access token; profile phải thuộc user trong token. Profile/session/result của người khác cùng trả 404.
- Response và error dùng `Cache-Control: no-store`. Policy rate limit `learning-profiles`; 429 có `Retry-After`.
- Body tối đa 4096 byte; field JSON không thuộc contract bị từ chối. Client gửi ID, version và request ID; BE đọc kết quả chấm từ DB.
- ID Snowflake trong response là **string**; giữ nguyên trong JavaScript. Request chấp nhận ID dạng chuỗi theo JSON Web binding hiện có. `version` là số, luôn dùng giá trị BE vừa trả.
- Ngôn ngữ đích/giải thích lấy từ profile; phiên giữ snapshot locale tại lúc bắt đầu. Bản dịch lesson hiện hành ưu tiên locale profile → `en` → bản ngữ.
- Không khóa bài theo prerequisite. Bài gợi ý theo thứ tự curriculum; người học vẫn có thể bắt đầu một bài published phù hợp profile.

## Các endpoint

| Method | Path sau prefix | Chức năng |
| --- | --- | --- |
| POST | `/sessions` | Bắt đầu lần học/ôn mới hoặc trả phiên cũ khi retry đúng request ID |
| GET | `/sessions/{sessionId}` | Mở/tiếp tục phiên, lấy item kế tiếp và trạng thái nội dung hiện hành |
| GET | `/sessions` | Lịch sử có lọc và cursor |
| POST | `/sessions/{sessionId}/items/{itemId}/complete` | Xác nhận tự học hoặc ghi nhận kết quả luyện đã được BE chấm |
| POST | `/sessions/{sessionId}/abandon` | Bỏ phiên đang học, cho phép bắt đầu lần mới |
| GET | `/progress` | Tiến độ từng bài, gồm cả bài chưa bắt đầu |
| GET | `/progress/{lessonId}` | Tiến độ một bài và ID phiên active nếu có |
| GET | `/progress/summary` | Tổng hợp theo ngôn ngữ, khóa hoặc nhóm bài |
| GET | `/next` | Ưu tiên bài đang học; nếu không có, gợi ý bài chưa hoàn thành hiện hành đầu tiên |

## 1. Bắt đầu và tiếp tục

```http
POST /api/v1/learning-profiles/{profileId}/learning-lessons/sessions
Authorization: Bearer <accessToken>
Content-Type: application/json

{
  "lessonId": "<lesson ID từ catalog hoặc next>",
  "lessonVersion": 1,
  "requestId": "<UUID tạo một lần cho thao tác bắt đầu>"
}
```

`lessonVersion` là version của lesson từ catalog/next. BE lấy toàn bộ activity published cùng nguồn theo một snapshot DB, không nhận danh sách activity do FE chọn. Một bài cần 1–100 activity có nguồn published và template phù hợp cho handwriting. Thiếu nguồn/template trả 409. Pool câu luyện tạm thiếu, chẳng hạn audio chưa khởi tạo, vẫn cho mở bài để đọc phần lý thuyết; FE xử lý readiness của activity khi mở phần luyện.

- Tạo thành công: **201**, header `Location` trỏ đến GET session.
- Retry cùng profile/requestId với cùng lessonId/lessonVersion: **200**, trả đúng phiên đã lưu, kể cả phiên đã hoàn thành/bỏ hoặc nội dung hiện tại đã đổi.
- Dùng lại requestId cho tham số khác: **409**.
- Có phiên active của cùng profile/bài nhưng gửi requestId khác: **409**. FE tải `progress/{lessonId}` hoặc `next`, lấy `activeSessionId` để tiếp tục. Không tự bỏ dữ liệu trên thiết bị khác.
- Hai request start cùng UUID chỉ tạo một phiên; một response 201 và response còn lại 200. Không tự tạo phiên ôn mới khi retry thao tác cũ.

FE tạo UUID **một lần cho một ý định bắt đầu**, giữ nguyên UUID và tham số khi retry do mất mạng. Khi người dùng chủ động học lại hoặc bắt đầu lại bản mới sau khi bỏ phiên, tạo UUID mới.

### Response session

POST start, GET detail và POST complete cùng trả `LearningLessonSessionDto`:

```ts
type LessonSession = {
  session: {
    id: string; requestId: string; learningProfileId: string;
    learningLessonId: string; lessonCode: string; title: string;
    languageId: string; targetLanguage: string; explanationLanguage: string;
    lessonVersion: number; contentRevision: string;
    activityCount: number; completedActivityCount: number;
    status: "InProgress" | "Completed" | "Abandoned";
    version: number; createdAt: string; updatedAt: string;
    endedAt: string | null; progressRecordedAt: string | null;
  };
  nativeTitle: string; nativeObjective: string; objective: string;
  translationLocale: string | null; translationVersion: number | null;
  isContentCurrent: boolean; currentContentRevision: string | null;
  nextItemId: string | null;
  items: Array<{
    id: string;                    // ID item của PHIÊN; dùng trong /complete
    learningLessonActivityId: string; // ID activity của CATALOG
    activityCode: string; kind: string; position: number;
    activityVersion: number; sourceVersion: number;
    relatedSourceVersion: number | null;
    templateId: string | null; templateVersion: number | null;
    bindings: { /* tám ID nguồn nullable, như curriculum API */ };
    completedAt: string | null;
    evidence: null | {
      resultId: string; characterId: string | null;
      version: number; completedAt: string;
    };
    currentActivity: null | {
      /* LearningLessonActivityDto của curriculum API:
         source, bindings, isAvailable, unavailableReason,
         availableQuestionCount/minQuestionCount/maxQuestionCount/defaultQuestionCount ... */
    };
  }>;
};
```

`session.title`, mục tiêu, locale, edition, thứ tự và liên kết trong item là snapshot của lần học. `currentActivity` là metadata/readiness nguồn hiện tại; không phải nội dung bài luyện hoặc đáp án. Không có drawings, nét mẫu hay correct-option payload trong API này.

`isContentCurrent=false` khi hierarchy đã ẩn/tắt, activity/nguồn/template thay đổi hoặc snapshot không còn khớp. `currentContentRevision=null` nếu không còn dựng được kế hoạch published đầy đủ. Lịch sử vẫn đọc được theo ownership. FE giữ dữ liệu cũ để hiển thị lịch sử và yêu cầu bỏ phiên rồi bắt đầu bản hiện hành trước khi hoàn thành activity mới. Không trộn item catalog mới vào phiên cũ.

`nextItemId` là item chưa hoàn thành đầu tiên trong phiên InProgress. FE kiểm tra cả `isContentCurrent` trước khi mở activity; `nextItemId` vẫn có thể chỉ đến item cũ trong phiên cần restart. Completed/Abandoned có `nextItemId=null`.

## 2. Hoàn thành activity

### Lý thuyết/tự học

Sáu kind: `WritingSystemStudy`, `PronunciationStudy`, `VocabularyStudy`, `GrammarStudy`, `LearningTopicStudy`, `ReadingStudy`.

```http
POST .../sessions/{sessionId}/items/{sessionItemId}/complete

{ "version": 3 }
```

Đây là xác nhận đã tự học; không chấm điểm và không đánh dấu thành thạo/CEFR. Activity phải là item kế tiếp. Không gửi `resultId`/`characterId` cho phần lý thuyết.

### Bài luyện

FE chạy bài luyện bằng API module tương ứng, sau đó gửi ID kết quả đã hoàn thành:

```http
POST .../sessions/{sessionId}/items/{sessionItemId}/complete

{ "version": 4, "resultId": "<ID session luyện đã Completed>" }
```

Với handwriting:

```json
{ "version": 5, "resultId": "<attemptId>", "characterId": "<graded character ID>" }
```

| Kind | Kết quả gửi về | BE xác minh |
| --- | --- | --- |
| WritingSystemPractice | `session.id` từ API luyện bảng chữ | Completed, đủ câu đã trả lời, đúng profile/system |
| GrammarPractice | `session.id` từ luyện ngữ pháp | Completed, có chọn đúng grammar point, mọi câu thuộc point và đã trả lời |
| LearningTopicPractice | `session.id` từ luyện chủ đề | Completed, đúng profile/topic/topic version |
| ListeningPractice | `session.id` từ luyện nghe | Completed, đúng profile/topic/topic version |
| ReadingPractice | `session.id` từ luyện đọc | Completed, đúng profile/passage/passage version |
| HandwritingPractice | `attempt.id` và `characters[n].id` | Đúng profile/system/template, ký tự thuộc attempt và feedback Passed |

Kết quả phải được tạo **không trước lúc bắt đầu lesson session** và đã kết thúc trước thời điểm ghi nhận. Không dùng lượt luyện cũ để bỏ qua bài mới. BE đọc status, counters, source và grade từ DB; FE không gửi `score`, `passed`, `completed`, phiên bản nguồn hoặc owner.

Module trắc nghiệm hoàn thành khi trả lời hết câu, không yêu cầu đúng 100%. Handwriting cần đúng ký tự được chấm đạt. Một attempt có nhiều ký tự có thể cấp các character ID khác nhau; cùng một character/result không được dùng lại để cộng tiến độ ở phiên khác.

Root version system/grammar point hiện chưa được lưu trong session của hai module đó; BE kiểm tra toàn bộ kế hoạch nguồn hiện hành trong transaction ghi nhận. Topic/listening/reading còn đối chiếu root source version trong kết quả. Lookup theo kết quả chỉ lấy metadata/counters và feedback cần thiết, không tải lại toàn bộ câu hỏi/body/drawing.

### Cập nhật UI

- Sau mỗi response 200, thay session state bằng response mới và dùng `nextItemId` mới. Không tự cộng version: activity cuối còn ghi receipt nên version có thể tăng hơn một.
- Khi item cuối hoàn thành, BE tự chuyển `Completed`, ghi `endedAt`, receipt và tăng progress cùng transaction. Không có endpoint ép hoàn thành toàn bài.
- Gửi lại cùng acknowledgement/result ở **version hiện tại** là no-op. Gửi version cũ trả 409; tải lại session rồi kiểm tra item đã hoàn thành chưa trước khi retry.
- Đổi kết quả của item đã hoàn thành, hoàn thành sai thứ tự hoặc dùng lại kết quả bị từ chối.
- Nếu ghi activity/progress/FK kết quả thất bại, transaction rollback cả phiên, item, receipt và counters. Serialization/CAS race trả 409.

## 3. Điều hướng sang các module

Lấy item bằng `nextItemId`, kiểm tra `isContentCurrent` và `item.currentActivity.isAvailable`. `currentActivity` có cùng contract `LearningLessonActivityDto` và sử dụng được dispatcher 12 kind trong [curriculum-api.md](curriculum-api.md). Giữ riêng **sessionItemId** để callback `/complete`; không nhầm với catalog activity ID.

Các endpoint phát lượt luyện đang có:

| Module | Endpoint tạo lượt, sau `/api/v1/learning-profiles/{profileId}` |
| --- | --- |
| Bảng chữ | POST `/writing-systems/{systemCode}/practice-sessions` |
| Ngữ pháp | POST `/grammar-practice/sessions` |
| Chủ đề | POST `/learning-topic-practice/sessions` |
| Nghe | POST `/listening-practice/sessions` |
| Đọc | POST `/reading-practice/sessions` |
| Viết tay | POST `/writing-systems/{systemCode}/handwriting-attempts` |

Đọc source code, sense ID, template ID và source version từ snapshot/bindings và metadata hiện hành. Với Reading truyền đúng `passageVersion`; topic/listening/reading dùng request UUID của riêng module. Nếu pool câu ít hơn default, chọn `questionCount=min(defaultQuestionCount,availableQuestionCount)` và không nhỏ hơn min. Pool thay đổi sau GET vẫn có thể khiến module yêu cầu reload.

Khi rời app giữa một lượt luyện chưa xong, giữ module session ID trong route/URL để GET detail module và tiếp tục. Các module cũng có history/Today continue để tìm lượt InProgress theo nguồn; chọn lượt tạo không trước `lesson.session.createdAt`. Lesson chỉ lưu receipt sau khi kết quả hoàn thành, không tự phát hoặc tự liên kết một lượt module chưa làm xong.

Ví dụ callback tối thiểu:

```ts
const prefix = `/api/v1/learning-profiles/${profileId}/learning-lessons`;

async function markDone(
  lesson: LessonSession,
  sessionItemId: string,
  proof?: { resultId: string; characterId?: string }
): Promise<LessonSession> {
  const response = await fetch(
    `${prefix}/sessions/${lesson.session.id}/items/${sessionItemId}/complete`,
    {
      method: "POST",
      headers: {
        Authorization: `Bearer ${accessToken}`,
        "Content-Type": "application/json"
      },
      body: JSON.stringify({ version: lesson.session.version, ...proof })
    }
  );
  if (response.status === 409) {
    // Tải lại GET session, kiểm tra version/status/isContentCurrent;
    // item đã xong thì giữ kết quả, plan cũ thì hướng dẫn restart.
    throw await response.json();
  }
  if (!response.ok) throw await response.json();
  return response.json();
}
```

## 4. Bỏ phiên và lịch sử

```http
POST .../sessions/{sessionId}/abandon
{ "version": 8 }
```

Trả `LearningLessonSessionSummaryDto` nằm ở field `session` của response detail, nhưng lần này response chính là summary object, không bọc thêm `session`. Abandon cho phiên InProgress, retry ở version hiện hành là no-op; Completed không thể abandon. Thao tác chỉ cập nhật một root bằng CAS và vẫn dùng được khi giáo trình đã ẩn/thay đổi.

```http
GET .../sessions?lessonId=<optional>&status=InProgress&pageSize=20&before=<cursor>
```

Trả `{ items: LearningLessonSessionSummaryDto[], nextCursor: string|null }`, sắp ID giảm dần. `pageSize` 1–100; giữ nguyên `nextCursor` rồi truyền `before` cho trang tiếp theo. Hết trang trả null. Profile hợp lệ chưa có lịch sử trả items rỗng. Session ở lesson ẩn vẫn xuất hiện trong lịch sử của chủ sở hữu.

## 5. Tiến độ bài/nhóm/khóa

```http
GET .../progress?courseId=<optional>&unitId=<optional>&pageSize=20&after=<cursor>
GET .../progress/{lessonId}
GET .../progress/summary?courseId=<optional>&unitId=<optional>
```

Progress page sắp lesson ID tăng dần; đây là trang tra cứu tiến độ, không thay thứ tự giảng dạy của catalog/next. Trả `{items,nextCursor}`. Không lọc chỉ các hàng đã học: bài published chưa bắt đầu vẫn có count 0, các field tiến độ nullable. Scope khác ngôn ngữ, ẩn, không tồn tại hoặc không thuộc profile trả 404; unit/course hợp lệ rỗng trả page/summary rỗng.

Mỗi `LearningLessonProgressDto` gồm:

- `learningProfileId`, `learningLessonId`, `courseId/courseCode`, `unitId/unitCode`, `lessonCode`, `title`, `translationLocale`, `lessonVersion`.
- `completedSessionCount`: tổng lần hoàn thành đã ghi nhận; `isCurrentCompleted`: đã hoàn thành đúng kế hoạch published hiện hành hay chưa.
- `activeSessionId`: phiên đang học cùng bài nếu có; có thể cần restart, kiểm tra GET session.
- `firstCompletedAt`, `lastCompletedAt`, `lastCompletedLessonVersion`, `lastCompletedContentRevision`, `version`, `updatedAt`; null khi chưa có dữ liệu tương ứng.

Summary gồm `learningProfileId`, `targetLanguage`, `totalLessons`, `completedLessons`, `previouslyCompletedLessons`, `activeLessons`, `remainingLessons`, `completionPercentage`.

`completedLessons` và progress bar chỉ tính edition hiện hành. `previouslyCompletedLessons` là số bài **đã từng** hoàn thành, bao gồm các bài hiện vẫn hoàn thành; hai count không phải hai tập rời nhau. Dùng count này làm lịch sử, không cộng với completedLessons. Bản thân tiến độ cũ và các phiên không bị sửa/xóa khi nguồn hoặc cấu trúc bài thay đổi.

## 6. Bài kế tiếp và Today

```http
GET .../next?courseId=<optional>
```

Trả:

```ts
type NextLesson = {
  learningProfileId: string;
  targetLanguage: string;
  isLanguageEnabled: boolean;
  hasPublishedLessons: boolean;
  allCompleted: boolean;
  lesson: LearningLessonProgressDto | null;
};
```

Ưu tiên phiên active cập nhật gần nhất. Nếu không có, chọn bài chưa hoàn thành hiện hành theo course sort/id → unit sort/id → lesson sort/id. Bài mới chọn có thể đang chờ đủ tài nguyên; kiểm tra catalog readiness hoặc response start. Không tự tạo session hoặc cộng progress trong GET.

- `lesson.activeSessionId != null`: GET session để tiếp tục/kiểm tra edition.
- `lesson != null` và không có active: start bằng lesson ID/version được trả, UUID mới.
- `allCompleted=true`: có nội dung published và tất cả bài hiện hành đã hoàn thành; có thể mở catalog để ôn lại bằng start UUID mới.
- `hasPublishedLessons=false`: chưa có nội dung trong scope, hoặc ngôn ngữ chưa khả dụng; không hiển thị như đã học xong.
- `isLanguageEnabled=false`: tắt phát bài mới; lịch sử phiên vẫn đọc được.

`GET /api/v1/learning-profiles/{profileId}/today` có thêm **`nextLesson`** cùng contract trên. `continueLearning` của năm module cũ giữ contract; card bài học theo curriculum lấy từ `nextLesson`. Không cần gọi next riêng khi FE đã lấy Today.

## Lỗi và phục hồi

| Status | Tình huống / FE xử lý |
| --- | --- |
| 400 | Body/query/ID/version thiếu hoặc sai, field không thuộc contract, dùng result cho lý thuyết, thiếu character handwriting, kết quả sai nguồn/timeline; sửa request |
| 401 | Thiếu/sai token; dùng luồng refresh/login hiện có |
| 404 | Profile/session/item/kết quả không thuộc user hoặc không tồn tại; published scope không hợp lệ |
| 409 | Version/source edition thay đổi, active session tồn tại, sai thứ tự/trạng thái, chưa hoàn tất module, kết quả đã được dùng, CAS/serialization race; reload trạng thái trước khi quyết định retry/restart |
| 413 | Body vượt 4096 byte |
| 429 | Vượt rate limit, chờ Retry-After |

FE xử lý theo status và dữ liệu tải lại, không parse chuỗi tiếng Anh trong `detail` làm mã nghiệp vụ. Khi lỗi 409 lúc ghi kết quả, giữ module result ID để retry hợp lệ sau khi GET session xác nhận item chưa được ghi; không tự làm lại hoặc tự cộng counter.

## Query và transaction

- Source metadata cho tối đa 101 activity được đọc bằng một UNION ALL batch; không gọi DB theo từng activity. Row dư chỉ dùng phát hiện bài quá giới hạn 100.
- GET session: 3 SQL thông thường; hierarchy mất/ẩn dùng 2. History: 1 SQL; page rỗng có thêm 1 SQL xác minh owner.
- GET progress/detail/summary/next: 1 SQL thông thường. Page progress rỗng thêm 1 SQL xác minh scope. Kiểm tra edition hoàn thành được thực hiện trong SQL theo hierarchy/activity/source/template version và vị trí, không phát hàng loạt GET plan.
- Start bình thường: 7 SQL, gồm lookup idempotency, đọc plan snapshot, revalidate trong transaction, upsert progress rỗng và insert root/items theo batch. Replay: 3 SQL. Xung đột có thể thêm lookup request ID sau rollback.
- Complete lý thuyết: 5 SQL; bài luyện: 6. Activity cuối thêm 2 SQL cho progress lock/update. Retry no-op ở version hiện hành: 4. Các budget này là command SQL, không bao gồm BEGIN/COMMIT và có thể tăng nếu provider chia batch lớn.
- Abandon: 2 SQL, chỉ root CAS thay đổi; không cần transaction nhiều câu ghi.
- Today: 3 SQL trong cùng RepeatableRead snapshot, gồm overview, continue preview và nextLesson.

Start và complete dùng transaction RepeatableRead để read/revalidate plan nhất quán. Các source edit đồng thời có thể được sắp trước/sau snapshot của thao tác; nguồn đổi sau đó làm session được báo outdated ở lần đọc tiếp. CAS trên root cùng item/progress và receipt chống mất cập nhật/cộng hai lần. Không có lock toàn catalog hoặc transaction chờ người dùng học.

Progress row được khóa trước root CAS khi kết thúc bài. Bảy FK kết quả giữ `NO ACTION DEFERRABLE INITIALLY DEFERRED`: kết quả bị xóa sau lúc validation nhưng trước commit khiến toàn bộ credit rollback. PostgreSQL serialization/deadlock được nhận diện qua typed inner exception của Npgsql và trả 409. Không retry ngầm trên object Domain đã mutate.

## Kiểm thử

```bash
dotnet build RealityLoop.slnx --no-restore

# Domain/model không cần DB
dotnet run --project tests/LearningLessons.Tests --no-build

# Toàn bộ migration/constraint/HTTP, DB riêng ban đầu trống đúng tên lesson_tests
LESSON_TEST_DATABASE='Host=localhost;Port=55451;Database=lesson_tests;Username=lesson;Password=lesson-test-only' \
  dotnet run --project tests/LearningLessons.Tests --no-build
```

Các integration test dùng Kestrel và PostgreSQL thật, auth giả chỉ trong test host, cấu hình test-only. Không gọi OAuth, AI, Redis hoặc R2 thật. Test bao phủ đầy đủ 12 kind; một luồng bảng chữ đi qua API phát/chấm hiện có trước khi credit lesson; ownership, unknown fields, bounds, current edition, active/idempotency, concurrency, lỗi giữa transaction, proof bị xóa trước commit, cursor trang 100, read-only fingerprint và query budgets. Hồi quy Today/curriculum chạy trên DB riêng.

Kết quả xác minh sau khi hoàn thành API:

- LearningLessons.Tests: **532** kiểm tra Domain/model/PostgreSQL/API thành công.
- Today.Tests: **132** kiểm tra hồi quy model/PostgreSQL/HTTP thành công, với budget mới ba SQL.
- Curriculum.Tests: **2663** kiểm tra hồi quy Domain/model/seed/PostgreSQL/API thành công.
- Build toàn solution: **0 lỗi**, 17 warning NU1903 của dependency Microsoft.Bcl.Cryptography 10.0.2 hiện có.
- `git diff --check` thành công. Các DB/container dùng kiểm thử được dọn sau khi xác minh; DB ứng dụng và storage thật chưa được cập nhật trong tác vụ này.
