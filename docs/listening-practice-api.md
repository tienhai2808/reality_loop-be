# API luyện nghe theo chủ đề — tích hợp FE

Người dùng nghe audio rồi chọn dạng viết tương ứng, ví dụ số, thứ/ngày, giờ hoặc giá tiền. Backend phát đề, giữ snapshot, chấm từng câu, lưu lịch sử và tự cộng tiến độ khi hoàn thành. Dùng chung theo target language của LearningProfile; seed hiện tại có Nhật và Đức. Không gọi AI và không cần ngân hàng câu hỏi/seed riêng.

## 1. Chạy backend và chuẩn bị audio

Từ root backend, với .NET10 và connection string đã cấu hình trong user-secrets:

```bash
dotnet restore RealityLoop.slnx
dotnet ef database update --project src/Infrastructure --startup-project src/Api -- --environment Development
dotnet run --project src/Api --launch-profile http
```

Migration cần có: `20261208025557_AddListeningPracticeAndProgress`. API dùng nguyên schema đã làm ở bước model, không thêm migration mới. Startup thường không tự migrate. DB thật và R2 chưa bị thay đổi trong tác vụ viết API này.

Nếu DB chưa được gắn URL audio, chạy initializer có sẵn sau khi cấu hình R2:

```bash
dotnet run --project src/Api --no-launch-profile -- --environment Development --initialize-foundation-audio
```

Initializer có thể migrate/upload/gắn URL; xem [hướng dẫn audio](foundation-audio-seeding.md). **Chạy riêng update DB không tạo AudioUrl**. API không tự upload hay HEAD/fetch R2 trong mỗi request. Khi chưa có audio, options trả count0 và không phát bài thay thế bằng chữ.

HTTP profile mặc định: `http://localhost:5285`. FE đặt base URL theo môi trường/tunnel, gồm `/api/v1`. Áp dụng cấu hình Origin/CORS backend hiện có. Audio public đọc trực tiếp từ R2, không gửi JWT hoặc credentials storage tới URL audio. CORS R2 được cấu hình riêng như tài liệu audio.

## 2. Các endpoint và mục đích

Đặt hai prefix:

```text
P = /api/v1/learning-profiles/{profileId}/listening-practice
R = /api/v1/learning-profiles/{profileId}/listening-topic-progress
```

| Method | Path | FE dùng để |
| --- | --- | --- |
| GET | `P/options` | Hiện chủ đề, tên theo locale và số câu thực sự khả dụng |
| POST | `P/sessions` | Bắt đầu một lượt, retry không tạo trùng |
| GET | `P/sessions` | Lịch sử hoặc tìm lượt InProgress để tiếp tục |
| GET | `P/sessions/{sessionId}` | Khôi phục audio/lựa chọn/câu đã nộp của một lượt |
| POST | `P/sessions/{sessionId}/items/{sessionItemId}/answer` | Nộp một lựa chọn và nhận feedback |
| POST | `P/sessions/{sessionId}/abandon` | Bỏ dở lượt, giữ lịch sử |
| GET | `R/summary` | Tổng số lượt hoàn thành/câu trả lời/accuracy của profile |
| GET | `R` | Danh sách tiến độ nghe từng chủ đề, phân trang |
| GET | `R/{topicId}` | Thống kê nghe của một chủ đề |

Tất cả cần Bearer access token theo auth hiện có và trả `Cache-Control: no-store`. Controller dùng rate limit `learning-profiles`. Các POST có giới hạn body4096 byte, từ chối field JSON lạ/thiếu field bắt buộc. Ownership lấy từ JWT và profile.UserId, kiểm tra lại tại SQL ghi; không gửi userId/languageId/điểm/correctIndex từ FE.

ID Snowflake luôn là **string** trong JSON; không ép sang Number trong JavaScript. Index đáp án bắt đầu0. Enum lưu/trả tên `InProgress`, `Completed`, `Abandoned`. Thời gian ISO8601 UTC. Version session và version progress là hai giá trị độc lập.

## 3. Options và cách chọn đề

`GET P/options`:

```json
{
  "learningProfileId": "7001",
  "languageId": "1001",
  "languageCode": "ja",
  "explanationLanguage": "vi",
  "topics": [{
    "id": "5001",
    "code": "numbers",
    "name": "Số đếm",
    "translationLocale": "vi",
    "isTranslationFallback": false,
    "availableQuestionCount": 100,
    "sortOrder": 0,
    "canStart": true
  }],
  "minQuestionCount": 5,
  "maxQuestionCount": 10,
  "defaultQuestionCount": 10
}
```

ID/count/tên trong ví dụ chỉ minh họa; dùng dữ liệu thật từ response. Tên fallback locale profile → en → NativeName; `translationLocale=null` nếu dùng NativeName. Ngôn ngữ bật nhưng chưa có chủ đề trả `topics:[]`; không phải lỗi. Profile không thuộc user hoặc language tắt trả404.

`availableQuestionCount` đếm các item đủ điều kiện nghe, **không đếm mọi từ của topic**:

- Topic và word đã publish; word thuộc cùng language và có AudioUrl.
- Có ít nhất một item khác trong cùng topic làm lựa chọn nhiễu hợp lệ.
- Loại lựa chọn trùng dạng viết (không phân biệt hoa thường), trùng URL audio, trùng reading/term, reading chính nằm trong alias của bên kia hoặc alias hai bên giao nhau.

Việc loại âm trùng dựa trên metadata reading/alias/audio URL; backend không tải file để phân tích âm thanh. Lựa chọn là `DisplayText` của item khác; không dùng reading làm chữ trả lời. Một câu có 2–4 lựa chọn, không nhất thiết luôn4.

FE disable bắt đầu khi `canStart=false`. Khi đủ dữ liệu, chọn số câu trong `[minQuestionCount, min(maxQuestionCount, availableQuestionCount)]`; nếu dùng mặc định10 thì vẫn phải clamp theo count. Câu không đủ lựa chọn được loại **trước LIMIT lấy mẫu**, tránh phát ngẫu nhiên vào một nguồn không dùng được dù topic còn đủ nguồn tốt. Options và progress dùng chung định nghĩa nguồn khả dụng.

AudioUrl hợp lệ trong DB không đảm bảo remote đang trả200; FE cần xử lý lỗi player và cho retry, không tự chấm sai khi file tải lỗi. Object audio của lượt đã phát cần tiếp tục được giữ trên storage.

## 4. Phát bài và cấu trúc detail

`POST P/sessions`:

```json
{
  "requestId": "c6045329-37c7-48f2-8abc-dffb01b221fe",
  "topicCode": "numbers",
  "questionCount": 5
}
```

- requestId: UUID khác zero, FE tạo **một lần cho một thao tác bắt đầu** và lưu payload trước POST. Mất mạng/timeout/429 thì retry cùng UUID và payload. Lượt mới dùng UUID mới.
- topicCode: bắt buộc, trim/lowercase theo content code hiện có.
- questionCount:5–10, mặc định10 nếu không gửi.
- Trả201 và `Location` trỏ detail có đủ prefix `/api/v1`, kể cả replay cùng requestId.
- Cùng requestId + profile + payload trả lượt cũ ở trạng thái hiện tại; không reset câu/thứ tự/options, kể cả đã Completed/Abandoned.
- Cùng key nhưng topic/count khác trả409. Key có scope theo profile. Khi đổi topic/count cho một thao tác mới, tạo UUID mới.
- Replay không cần nội dung hiện tại còn publish/audio còn gắn vào nguồn; tạo lượt mới thì cần.

POST create, GET detail, POST answer và POST abandon đều trả cùng dạng:

```json
{
  "session": {
    "id": "910000000000001",
    "requestId": "c6045329-37c7-48f2-8abc-dffb01b221fe",
    "learningProfileId": "7001",
    "learningTopicId": "5001",
    "languageId": "1001",
    "targetLanguage": "ja",
    "explanationLanguage": "vi",
    "topicVersion": 1,
    "questionCount": 5,
    "status": "InProgress",
    "answeredCount": 0,
    "correctCount": 0,
    "version": 1,
    "createdAt": "2026-12-08T08:00:00Z",
    "updatedAt": "2026-12-08T08:00:00Z",
    "endedAt": null,
    "progressRecordedAt": null,
    "incorrectCount": 0,
    "unansweredCount": 5,
    "accuracyPercentage": null
  },
  "items": [{
    "id": "910000000000002",
    "learningTopicItemId": "6001",
    "vocabularyEntryId": "4001",
    "position": 0,
    "audioUrl": "https://audio.example.com/catalog/4001.mp3",
    "options": ["1", "4", "2", "3"],
    "selectedOptionIndex": null,
    "correctOptionIndex": null,
    "isCorrect": null,
    "displayText": null,
    "term": null,
    "reading": null,
    "answeredAt": null
  }]
}
```

Ví dụ rút gọn items; response thật có đúng questionCount phần tử. URL minh họa, dùng nguyên URL backend trả. FE hiển thị “Câu1”, nút nghe và các options. **Không render DisplayText làm prompt** vì nó chính là dạng viết đúng và đang null. Không lấy term/reading từ catalog để lấp null. API không serialize Domain entity trực tiếp.

Snapshot giữ audio URL, text, nguồn/revisions, đáp án và thứ tự options. Việc sửa/ẩn nguồn hoặc gỡ AudioUrl khỏi vocabulary không làm đổi lượt đã phát; không tự thay URL audio mới vào lượt cũ. Public URL/source ID không phải cơ chế chống gian lận của kỳ thi; đây là bài luyện học.

## 5. Trả lời, feedback, hoàn thành và bỏ dở

`POST P/sessions/{sessionId}/items/{sessionItemId}/answer`:

```json
{ "selectedOptionIndex": 0, "version": 1 }
```

sessionItemId là `items[].id`, **không phải** learningTopicItemId/vocabularyEntryId. Gửi version session mới nhất từ response.

Backend chấm theo snapshot. Câu đã nộp có correctOptionIndex/isCorrect/displayText/term/reading/answeredAt; reading vẫn có thể null nếu nguồn không có transcription. Câu chưa nộp tiếp tục che các field đáp án, kể cả khi lượt đã Abandoned.

- Mỗi câu chỉ chốt một đáp án. Cùng lựa chọn đã ghi với version hiện tại là no-op; lựa chọn khác trả409.
- Version cũ luôn trả409; không tự bỏ qua optimistic concurrency chỉ vì cùng lựa chọn.
- Chỉ InProgress nhận đáp án mới. Câu cuối tự chuyển Completed, ghi EndedAt và cộng tiến độ đúng một lần.
- Final answer + root Completed + receipt ProgressRecordedAt + summary commit trong cùng transaction. Câu cuối tăng version root khi trả lời, rồi thêm một lần khi ghi receipt. **Không tự tính version+1 ở FE**, lấy toàn bộ detail từ response.
- Không có API để FE tự gửi điểm/cộng progress. Accuracy session = correct/answered×100, round2; chưa trả lời thì null.

`POST P/sessions/{sessionId}/abandon`:

```json
{ "version": 3 }
```

Trả detail Abandoned, giữ câu đã làm, ghi EndedAt và tăng version. Bỏ dở lại với version hiện tại là no-op. Không được abandon Completed hoặc nộp câu mới vào Abandoned. Không cộng thống kê hoàn thành từ các câu của lượt bỏ dở. Muốn làm lại thì phát lượt mới.

## 6. Tiếp tục lượt và lịch sử

```text
GET P/sessions?topicCode=numbers&status=InProgress&pageSize=1
GET P/sessions/{sessionId}
GET P/sessions?pageSize=20&before=<nextCursor>
```

topicCode/status/before optional, pageSize mặc định20, giới hạn1–100. History sort ID giảm dần, keyset cursor `before` là ID cuối trang trước; response `{items: SessionSummary[], nextCursor: string|null}`. nextCursor=null nghĩa hết. History chỉ project summary và counters, không load toàn bộ câu cho mỗi lượt.

Để resume: lấy lượt InProgress mới nhất đúng profile/topic rồi GET detail. Có thể nhiều lượt InProgress; tạo lượt mới không tự abandon lượt cũ. Có thể tiếp tục snapshot sau khi topic ẩn/language tắt/nguồn đổi; phát lượt mới yêu cầu catalog khả dụng. Actual file của snapshot vẫn cần còn trên storage.

## 7. Tiến độ nghe

```text
GET R/summary
GET R?pageSize=20
GET R?pageSize=20&after=<nextCursor>
GET R/{topicId}
```

Page sort `(sortOrder ASC, topicId ASC)`; `after` là cursor `sortOrder:id`, khác cursor history. Truyền nguyên cursor bằng URLSearchParams. Page response `{items: ListeningTopicProgress[], nextCursor: string|null}`. Detail item:

```json
{
  "learningProfileId": "7001",
  "learningTopicId": "5001",
  "topicCode": "numbers",
  "sortOrder": 0,
  "isAvailable": true,
  "availableQuestionCount": 100,
  "completedSessionCount": 2,
  "answeredQuestionCount": 10,
  "correctAnswerCount": 8,
  "lastPracticedAt": "2026-12-08T08:10:00Z",
  "version": 3,
  "createdAt": "2026-12-08T08:00:00Z",
  "updatedAt": "2026-12-08T08:10:00Z",
  "incorrectAnswerCount": 2,
  "accuracyPercentage": 80
}
```

isAvailable=true khi language bật, topic publish và có ít nhất5 câu nghe đủ điều kiện. availableQuestionCount dùng chung query source với options. Ngôn ngữ tắt vẫn có thể còn count nguồn nhưng isAvailable=false.

GET không tạo progress row. Chủ đề chưa bắt đầu trả count0, version0 và timestamp null. Khi phát lượt đầu thì tạo summary rỗng version1; sau lần hoàn thành đầu mới có LastPracticedAt/version2. LastPracticedAt là EndedAt mới nhất của các lượt Completed đã ghi nhận, không phải thời điểm GET hay bắt đầu lượt.

Danh sách gồm topic publish và topic đã từng bắt đầu rồi bị ẩn, để lịch sử tiến độ không biến mất. Chỉ Completed được cộng. Không suy ra “đã thành thạo/đã học xong chủ đề” từ accuracy; không cập nhật progress luyện đọc/từ vựng/ngữ pháp.

Summary toàn profile:

```json
{
  "learningProfileId": "7001",
  "targetLanguage": "ja",
  "totalTopicCount": 7,
  "practicedTopicCount": 1,
  "completedSessionCount": 2,
  "answeredQuestionCount": 10,
  "correctAnswerCount": 8,
  "lastPracticedAt": "2026-12-08T08:10:00Z",
  "incorrectAnswerCount": 2,
  "accuracyPercentage": 80
}
```

TotalTopicCount theo cùng phạm vi progress (có thể gồm topic ẩn đã có summary), không phải số topic đủ audio. PracticedTopicCount đếm topic có ≥1 lượt Completed. Accuracy aggregate dùng tổng đúng/tổng câu, không lấy trung bình các phần trăm session. Chưa có câu hoàn thành thì accuracy null.

## 8. Luồng FE và TypeScript

1. Lấy LearningProfile hiện tại; GET options và progress/summary của profile đó.
2. Chọn topic/count theo availability. Tạo UUID và lưu pending payload trước POST; thành công lưu session ID và xóa pending start.
3. Render audio/options theo position; giữ nguyên thứ tự options. Chọn câu chưa trả lời bằng answeredAt=null. Replay audio không tạo request ghi DB.
4. Submit tuần tự trong một lượt; khóa nút khi đang gửi, thay toàn bộ detail bằng response. Không gửi hai answer song song với cùng version.
5. Hoàn thành: render kết quả từ backend và invalidate progress list/detail/summary của đúng profile. Không POST cộng điểm riêng.
6. Rời màn hình có thể giữ lượt InProgress để resume; chỉ gọi abandon khi user chọn bỏ lượt.
7. Đổi profile: tách cache/state theo profileId/sessionId; hủy request/player cũ, không mang tiến độ giữa ngôn ngữ.

Nối vào HTTP wrapper auth/refresh/error handling hiện có của FE:

```ts
type PracticeStatus = 'InProgress' | 'Completed' | 'Abandoned';
interface ListeningItem {
  id: string; learningTopicItemId: string; vocabularyEntryId: string;
  position: number; audioUrl: string; options: string[];
  selectedOptionIndex: number | null; correctOptionIndex: number | null;
  isCorrect: boolean | null; displayText: string | null;
  term: string | null; reading: string | null; answeredAt: string | null;
}
interface ListeningDetail {
  session: {
    id: string; requestId: string; learningProfileId: string; learningTopicId: string;
    languageId: string; targetLanguage: string; explanationLanguage: string;
    topicVersion: number; questionCount: number; status: PracticeStatus;
    answeredCount: number; correctCount: number; incorrectCount: number;
    unansweredCount: number; accuracyPercentage: number | null; version: number;
    createdAt: string; updatedAt: string; endedAt: string | null;
    progressRecordedAt: string | null;
  };
  items: ListeningItem[];
}
const root = (profileId: string) => `/learning-profiles/${profileId}/listening-practice`;
// api có base URL gồm /api/v1 và tự attach Bearer; không hardcode token.
const start = (profileId: string, payload: {
  requestId: string; topicCode: string; questionCount: number;
}) => api.post<ListeningDetail>(`${root(profileId)}/sessions`, payload);

const resume = (profileId: string, sessionId: string) =>
  api.get<ListeningDetail>(`${root(profileId)}/sessions/${sessionId}`);

const answer = (detail: ListeningDetail, itemId: string, index: number) =>
  api.post<ListeningDetail>(
    `${root(detail.session.learningProfileId)}/sessions/${detail.session.id}/items/${itemId}/answer`,
    { selectedOptionIndex: index, version: detail.session.version });

const abandon = (detail: ListeningDetail) => api.post<ListeningDetail>(
  `${root(detail.session.learningProfileId)}/sessions/${detail.session.id}/abandon`,
  { version: detail.session.version });

// Tạo một lần khi user bắt đầu lượt mới, lưu theo profile + thao tác trước POST.
const payload = { requestId: crypto.randomUUID(), topicCode: 'numbers', questionCount: 5 };
// Mọi retry của thao tác đó dùng lại payload, không gọi randomUUID() trong retry callback.
```

Player dùng một instance hoặc `<audio controls src={item.audioUrl}>`. Đổi câu thì pause/reset player trước; tránh nhiều audio phát chồng. Gọi play từ thao tác user để đáp ứng autoplay policy, bắt lỗi play/load và cho nghe lại. Không gửi token ứng dụng tới host R2. Nếu dùng fetch/Web Audio/crossOrigin, phải có CORS R2 phù hợp.

## 9. Lỗi, mất mạng và concurrency

| Status | FE xử lý |
| --- | --- |
| 400 | Payload/cursor/enum sai hoặc không đủ câu nghe; hiện detail, sửa input/count |
| 401 | Dùng refresh token flow hiện có, retry có kiểm soát |
| 404 | Profile/session/item không thuộc user, không tồn tại hoặc scope mới không còn khả dụng |
| 409 | Version cũ/terminal state/đổi đáp án/requestId đổi payload/nguồn đổi lúc phát; reload trạng thái trước retry |
| 413 | Body vượt giới hạn |
| 429 | Đợi Retry-After; giữ nguyên requestId và thao tác đang retry |

Error dùng ProblemDetails có traceId theo dự án. Với mất response answer, GET detail trước: nếu câu đã có đúng selectedOptionIndex đã gửi thì coi là đã thành công; nếu tab khác đã trả lời khác thì hiển thị kết quả đã lưu. Không tự lấy version mới rồi POST lại một lựa chọn khác. Với abandon cũng GET xác minh terminal state trước retry.

Nếu phát bài bị409 do nguồn đổi mà chưa có session, reload options và thử lại payload hợp lệ. Nếu user đổi topic/count thì đó là thao tác mới với UUID mới. Replay create cùng UUID đã tồn tại trả trạng thái hiện tại của lượt đó.

## 10. Kiến trúc, transaction và kiểm thử

- Application/ListeningPractice chứa command/query/DTO theo feature; progress query/DTO trong Application/LearningProgress; interfaces ở Application/Common/Interfaces. Handler được đăng ký trực tiếp như codebase, không thêm dispatcher/MediatR.
- Infrastructure/Persistence/Repositories chứa EF repositories; Queries/ListeningPracticeSources tập trung eligibility để options/progress/sampling cùng quy tắc. Controller/contracts chỉ xử lý HTTP.
- Create: receipt lookup → owned context → một SQL lấy mẫu có LIMIT và distractors → transaction conditional root INSERT, summary ON CONFLICT DO NOTHING, batch INSERT items. Kiểm tra lại owner/locale/topic/item/word revision, publication và **audio URL khớp snapshot** tại INSERT; shared locks giữ nguồn câu hỏi đến commit.
- Answer: snapshot read → root CAS → child CAS cùng transaction. Final answer thêm row lock summary và cập nhật cả aggregate/receipt, chống mất increment giữa hai lượt khác nhau. Lỗi child CAS rollback cả root/receipt/summary.
- Abandon chỉ đổi một root row bằng conditional UPDATE; không thêm transaction thủ công cho một statement.
- Snapshot/history không phụ thuộc publication hiện tại; root write kiểm tra ownership trong SQL. Không query theo vòng lặp item, không load toàn bộ catalog về app; history chỉ project counters và dùng keyset pagination.

Budget thông thường (SQL command, không tính BEGIN/COMMIT):

| Luồng | SQL |
| --- | ---: |
| Options, session detail, progress summary/detail/page có dữ liệu | 1 |
| History có dữ liệu | 1 |
| History/progress page rỗng cần xác minh profile | 2 |
| Create mới | 6 |
| Replay create đã tồn tại | 1 |
| Answer thường | 3 |
| Answer cuối + progress | 5 |
| Answer/abandon no-op với version hiện tại | 2 |
| Abandon mới | 2 |
| Không đủ câu nghe khi create | 3 |

Create race có thể thêm lookup lấy snapshot đã thắng. Một SQL vẫn có correlated eligibility/lateral subquery; số command không phải latency/RPS. Chưa load test để khẳng định SLA. Không thêm cache cho dữ liệu phiên cá nhân trong bước này.

```bash
# Domain + EF model:
dotnet run --project tests/ListeningPractice.Tests

# Full suite: chỉ chấp nhận DB trống, riêng và đúng tên listening_practice_tests.
LISTENING_PRACTICE_TEST_DATABASE='Host=localhost;Port=55440;Database=listening_practice_tests;Username=listening_test;Password=<test-password>' \
  dotnet run --project tests/ListeningPractice.Tests
```

Test host dùng PostgreSQL thật, HTTP localhost, auth giả và SQL interceptor; gắn URL giả trong DB test, không upload/gọi R2. Kiểm tra ownership, strict payload, query budget, Location/no-store, che đáp án, source/audio guard, alias/homophone eligibility, retry, terminal race và rollback. Phát bài từ cả7 topic ở Nhật/Đức. Test này không khẳng định file audio trên R2 thật đang truy cập được; cần kiểm tra môi trường triển khai theo tài liệu audio.

Xem [model/DB luyện nghe](listening-practice-model.md) và [API luyện đọc chủ đề](learning-topic-practice-api.md). Hai loại lượt và tiến độ độc lập; không dùng item ID/version của module này để gọi module kia.

Kết quả xác minh ngày 2026-12-08 trên PostgreSQL17 biệt lập:

- ListeningPractice.Tests: 602 kiểm tra Domain/EF/PostgreSQL/HTTP qua.
- LearningTopicPractice.Tests: 455 kiểm tra hồi quy Domain/EF/PostgreSQL/HTTP qua.
- Build toàn solution thành công, 0 lỗi; còn NU1900 do môi trường không truy cập được metadata audit NuGet.
- Chưa load test RPS/SLA; DB ứng dụng, R2 và code FE không bị thay đổi trong tác vụ này.
