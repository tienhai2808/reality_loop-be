# API luyện chủ đề và tiến độ — tích hợp FE

Module dành cho luyện cách đọc các dữ liệu thường dùng: số, lịch/thứ/ngày, giờ, giá tiền, tuổi, số điện thoại và đếm. Dùng chung cho ngôn ngữ của LearningProfile (seed hiện tại: Nhật và Đức). Backend phát câu hỏi, lưu bản chụp đề, chấm đáp án, khôi phục lượt đang làm và cộng thống kê khi hoàn thành. Không gọi AI.

## 1. Chạy backend

Tại root backend, dùng .NET 10 và PostgreSQL đã cấu hình trong user-secrets:

```bash
dotnet restore RealityLoop.slnx
dotnet ef database update --project src/Infrastructure --startup-project src/Api -- --environment Development
dotnet run --project src/Api --launch-profile http
```

Migration cần có: `20261206043018_AddLearningTopicPracticeAndProgress`. Phần API dùng nguyên schema này, không thêm migration mới. API không tự migrate lúc startup. Nếu migration đã áp dụng, không phải seed lại. Không cần chạy audio initializer để phát/chấm bài; audio vẫn đi qua API nội dung hiện có. DB thật chưa được cập nhật trong lần triển khai này.

HTTP profile mặc định: `http://localhost:5285`. FE đặt base URL theo môi trường/tunnel, kèm `/api/v1`. Cấu hình Origin FE trong CORS của backend như các API hiện có.

## 2. Quy ước chung

- Mọi endpoint bên dưới cần `Authorization: Bearer <accessToken>`. Ownership lấy từ token; không gửi `userId`, `languageId`, điểm hay cờ đúng/sai.
- Chọn `profileId` từ LearningProfile hiện tại. Backend tự lấy target language và explanation locale từ profile.
- ID Snowflake trong JSON là **string**; không `Number(id)` trong JavaScript. `version` là version lượt làm, khác version nguồn nội dung và version tiến độ.
- Enum trả tên: `InProgress`, `Completed`, `Abandoned`. JSON camelCase, thời gian ISO 8601 UTC, index đáp án bắt đầu từ **0**.
- Response cá nhân `Cache-Control: no-store`; dùng policy rate limit `learning-profiles` hiện có.
- JSON body từ chối field lạ, field bắt buộc thiếu/null và giá trị ngoài giới hạn; request luyện tập tối đa 4096 byte.
- Không dùng optimistic score/progress trên FE. Dùng response backend sau mỗi thao tác.

## 3. Các endpoint

Đặt:

```text
P = /api/v1/learning-profiles/{profileId}/learning-topic-practice
R = /api/v1/learning-profiles/{profileId}/learning-topic-progress
```

| Method | Path | Phục vụ |
| --- | --- | --- |
| GET | `P/options` | Chủ đề của ngôn ngữ đang học, tên theo locale và số item đã publish |
| POST | `P/sessions` | Phát một lượt có snapshot và chống tạo trùng request |
| GET | `P/sessions` | Lịch sử; lọc lượt đang làm để tiếp tục |
| GET | `P/sessions/{sessionId}` | Khôi phục đề, thứ tự lựa chọn và đáp án đã nộp |
| POST | `P/sessions/{sessionId}/items/{sessionItemId}/answer` | Nộp một lựa chọn, nhận feedback và trạng thái mới |
| POST | `P/sessions/{sessionId}/abandon` | Bỏ dở, giữ lịch sử, không cộng thống kê hoàn thành |
| GET | `R/summary` | Tổng số lượt hoàn thành/câu trả lời/độ chính xác của profile |
| GET | `R` | Danh sách tiến độ từng chủ đề, có phân trang |
| GET | `R/{topicId}` | Chi tiết thống kê một chủ đề |

### GET P/options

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
    "sortOrder": 0
  }],
  "minQuestionCount": 5,
  "maxQuestionCount": 10,
  "defaultQuestionCount": 10
}
```

ID và số lượng trong ví dụ chỉ minh họa; luôn dùng response thực. Tên fallback: locale profile → `en` → native name. `translationLocale=null` nếu dùng native name. Ngôn ngữ bật nhưng chưa có chủ đề trả `topics:[]`.

`availableQuestionCount` là số item có vocabulary đã publish, không phải hạn mức lượt. FE chỉ cho chọn số câu từ 5 đến `min(10, availableQuestionCount)`. Nội dung không có đủ cách đọc khác nhau để tạo đáp án nhiễu trả 400 khi phát bài; không tự bịa đáp án. Nội dung seed hiện tại hỗ trợ các chủ đề ở cả hai ngôn ngữ.

### POST P/sessions

```json
{
  "requestId": "4b26e09a-3554-4de8-8572-9d2364142c91",
  "topicCode": "numbers",
  "questionCount": 5
}
```

- `requestId`: UUID khác zero, **FE tạo một lần cho một thao tác bắt đầu**. Lưu trước khi gửi; khi mất mạng/retry giữ nguyên UUID và payload. Muốn lượt mới tạo UUID mới.
- `topicCode`: bắt buộc, backend trim/lowercase theo chuẩn content code hiện có.
- `questionCount`: 5–10, mặc định 10 nếu bỏ qua.
- Trả `201 Created` và `Location` tới detail, kể cả retry trả lại lượt cũ. Không thêm lượt mới khi retry đồng thời.
- UUID đã dùng cho topic/count khác → 409. UUID scope theo profile; dùng profile khác là thao tác độc lập.
- Retry cùng payload trả **trạng thái hiện tại** của lượt cũ, kể cả đã hoàn thành/bỏ dở, thay vì reset đề. Locale profile thay đổi không đổi snapshot cũ.

Response phát bài, đọc detail, trả lời và bỏ dở đều cùng dạng:

```json
{
  "session": {
    "id": "910000000000001",
    "requestId": "4b26e09a-3554-4de8-8572-9d2364142c91",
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
    "createdAt": "2026-12-06T04:00:00Z",
    "updatedAt": "2026-12-06T04:00:00Z",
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
    "displayText": "1",
    "options": ["に", "いち", "さん", "よん"],
    "selectedOptionIndex": null,
    "correctOptionIndex": null,
    "isCorrect": null,
    "term": null,
    "expectedAnswer": null,
    "acceptedAnswers": null,
    "answeredAt": null
  }]
}
```

Ví dụ rút gọn `items`; response thực có đúng `questionCount` phần tử. FE render **displayText** làm câu hỏi và **options** làm lựa chọn. Không lấy reading/term từ catalog để suy ra đáp án. `sessionItemId` trong đường dẫn là `items[].id`, **không phải** learningTopicItemId hay vocabularyEntryId.

Mỗi câu có 2–4 lựa chọn không trùng (không phân biệt hoa thường); chỉ một đáp án hợp lệ kể cả khi nguồn chấp nhận nhiều alias. Đề và lựa chọn được chụp lại. Unanswered không lộ `correctOptionIndex`, `term`, `expectedAnswer`, `acceptedAnswers`, kể cả lượt đã bỏ dở. Đây là bài luyện, không phải kỳ thi bảo mật: catalog vẫn có đáp án công khai.

### POST .../answer

```json
{ "selectedOptionIndex": 1, "version": 1 }
```

Backend kiểm tra ownership và version, chấm theo snapshot; trả nguyên detail mới. Câu vừa trả lời có `selectedOptionIndex`, `correctOptionIndex`, `isCorrect`, `term`, `expectedAnswer`, `acceptedAnswers`, `answeredAt`. Các câu chưa trả lời tiếp tục che đáp án.

- Mỗi câu chỉ chấp nhận một đáp án; không sửa đáp án sau khi đã nộp.
- Trả lời mới tăng session version một lần. Câu cuối cùng tự chuyển `Completed`, ghi `endedAt`, cộng summary và đánh dấu `progressRecordedAt` trong **cùng transaction**. Việc ghi receipt tăng thêm một version, nên **không tự tính `version + 1` bên FE**. Dùng version trong response.
- Request mang version cũ → 409, kể cả request ban đầu có thể đã commit nhưng response bị mất. GET detail rồi reconcile câu đó. Nếu lựa chọn đã được ghi đúng như gửi, coi là thành công.
- Gửi lại cùng đáp án với **version hiện tại** là no-op; không tăng điểm/version/summary. Gửi đáp án khác cho câu đã trả lời → 409.
- Chỉ trả lời câu mới khi status `InProgress`. Không dùng `If-Match`; version nằm trong JSON body theo convention của dự án.

### POST .../abandon

```json
{ "version": 3 }
```

Chỉ bỏ dở lượt đang làm; trả detail `Abandoned`, tăng version, lưu endedAt và giữ đáp án cũ. Không cộng progress từ lượt bỏ dở. Bỏ dở lại với version hiện tại là no-op. Bỏ dở lượt Completed → 409. Lượt Abandoned không được mở lại; phát lượt mới nếu muốn làm lại.

### GET P/sessions và GET P/sessions/{sessionId}

```text
GET P/sessions?topicCode=numbers&status=InProgress&pageSize=20
GET P/sessions?pageSize=20&before=<nextCursor>
```

`topicCode`, `status`, `before` là optional; pageSize mặc định20, giới hạn1–100. History sort ID giảm dần; `before` là ID cuối trang trước. Response `{items: SessionSummary[], nextCursor: string|null}`. Chỉ trả summary, không tải toàn bộ câu của từng lượt. `nextCursor=null` nghĩa hết trang.

Dùng `status=InProgress&topicCode=...&pageSize=1` để tìm lượt mới nhất, rồi GET detail để tiếp tục. Hệ thống cho phép nhiều lượt đang làm; không tự bỏ lượt cũ khi tạo lượt mới. Lịch sử/snapshot vẫn đọc và làm tiếp khi catalog ẩn hoặc ngôn ngữ tắt. Thao tác phát lượt mới yêu cầu ngôn ngữ bật và topic/vocabulary publish.

### GET R, R/{topicId} và R/summary

```text
GET R?pageSize=20
GET R?pageSize=20&after=<nextCursor>
GET R/5001
```

Progress sort `(sortOrder ASC, topicId ASC)`; `after` là cursor riêng của progress (định dạng `sortOrder:id`), không dùng cursor history. Response page `{items: LearningTopicProgress[], nextCursor: string|null}`.

```json
{
  "learningProfileId": "7001",
  "learningTopicId": "5001",
  "topicCode": "numbers",
  "sortOrder": 0,
  "isAvailable": true,
  "completedSessionCount": 2,
  "answeredQuestionCount": 10,
  "correctAnswerCount": 8,
  "lastPracticedAt": "2026-12-06T04:05:00Z",
  "version": 3,
  "createdAt": "2026-12-06T04:00:00Z",
  "updatedAt": "2026-12-06T04:05:00Z",
  "incorrectAnswerCount": 2,
  "accuracyPercentage": 80
}
```

- Chỉ **lượt Completed** được cộng; số câu sai = answered − correct, accuracy = correct/answered ×100, làm tròn2 chữ số. Chưa có câu được tính → accuracy null.
- GET không tạo dòng DB. Chủ đề chưa bắt đầu trả count0, version0, timestamp null. Khi phát lượt đầu, tạo summary rỗng version1; chỉ sau lần hoàn thành đầu mới có lastPracticedAt/version2.
- `lastPracticedAt` là endedAt mới nhất trong các lượt Completed, không phải thời điểm GET hay thời điểm phát bài.
- Danh sách có topic publish và topic từng bắt đầu rồi bị ẩn; `isAvailable=false` nếu topic ẩn/ngôn ngữ tắt. Dữ liệu cũ không biến mất.
- Không có trạng thái “mastered”, “đã học xong chủ đề” hoặc phần trăm hoàn thành nội dung. Accuracy không phải completion rate. Không tự thay đổi progress từ vựng/ngữ pháp.

`GET R/summary`:

```json
{
  "learningProfileId": "7001",
  "targetLanguage": "ja",
  "totalTopicCount": 7,
  "practicedTopicCount": 1,
  "completedSessionCount": 2,
  "answeredQuestionCount": 10,
  "correctAnswerCount": 8,
  "lastPracticedAt": "2026-12-06T04:05:00Z",
  "incorrectAnswerCount": 2,
  "accuracyPercentage": 80
}
```

`practicedTopicCount` đếm chủ đề có ≥1 lượt Completed; total theo cùng phạm vi danh sách progress (gồm topic cũ bị ẩn có summary). Đây là tổng toàn profile, không phải tổng một trang.

## 4. Luồng FE và TypeScript

1. Lấy profile hiện tại; GET options và progress/summary để dựng màn hình.
2. Chọn topic và số câu; tạo UUID, lưu payload rồi POST sessions. Lưu session ID để refresh trang có thể GET lại.
3. Render theo `position`, giữ nguyên thứ tự options backend. Chọn câu chưa trả lời theo `answeredAt === null`.
4. Khi submit, khóa nút trong lúc request đang chạy; thay **toàn bộ detail** bằng response. Không gửi nhiều answer song song trong cùng session.
5. Hoàn thành: hiện kết quả từ response, invalidate progress page/detail/summary của đúng profile. Không gọi API cộng điểm riêng.
6. Thoát: có thể giữ InProgress để tiếp tục; nếu người dùng chọn bỏ lượt mới gọi abandon.
7. Đổi profile: đổi query/cache key theo profile và session, hủy request cũ; không trộn tiến độ hai ngôn ngữ.

Ví dụ nối vào HTTP client đã có refresh token/error handling của FE:

```ts
type SessionStatus = 'InProgress' | 'Completed' | 'Abandoned';
interface PracticeItem {
  id: string; learningTopicItemId: string; vocabularyEntryId: string;
  position: number; displayText: string; options: string[];
  selectedOptionIndex: number | null; correctOptionIndex: number | null;
  isCorrect: boolean | null; term: string | null; expectedAnswer: string | null;
  acceptedAnswers: string[] | null; answeredAt: string | null;
}
interface PracticeDetail {
  session: {
    id: string; requestId: string; learningProfileId: string;
    learningTopicId: string; languageId: string; targetLanguage: string;
    explanationLanguage: string; topicVersion: number; questionCount: number;
    status: SessionStatus; version: number;
    answeredCount: number; correctCount: number; incorrectCount: number;
    unansweredCount: number; accuracyPercentage: number | null;
    createdAt: string; updatedAt: string; endedAt: string | null;
    progressRecordedAt: string | null;
  };
  items: PracticeItem[];
}
// api.get<T>/post<T> là wrapper hiện có, base URL đã gồm /api/v1,
// tự attach Bearer và xử lý ProblemDetails. Không hardcode accessToken.
const practicePath = (profileId: string) =>
  `/learning-profiles/${profileId}/learning-topic-practice`;

async function startPractice(profileId: string, payload: {
  requestId: string; topicCode: string; questionCount: number;
}): Promise<PracticeDetail> {
  // Caller lưu payload trước khi gọi; retry network dùng lại chính payload đó.
  return api.post<PracticeDetail>(`${practicePath(profileId)}/sessions`, payload);
}

async function answerPractice(detail: PracticeDetail, itemId: string, index: number) {
  const root = `${practicePath(detail.session.learningProfileId)}/sessions/${detail.session.id}`;
  return api.post<PracticeDetail>(`${root}/items/${itemId}/answer`, {
    selectedOptionIndex: index, version: detail.session.version,
  });
}

async function resumePractice(profileId: string, sessionId: string) {
  return api.get<PracticeDetail>(`${practicePath(profileId)}/sessions/${sessionId}`);
}

// Lần bắt đầu mới:
const payload = { requestId: crypto.randomUUID(), topicCode: 'calendar', questionCount: 5 };
// Lưu payload theo profile + pending-start trước POST, xóa pending sau khi nhận session.
// Khi lỗi mạng, dùng lại payload; không tạo randomUUID() lần nữa trong retry callback.
```

API catalog stateless `POST /languages/{languageCode}/learning-topics/{topicCode}/practice` và `/practice/check` vẫn được giữ cho FE cũ. Chúng **không** lưu lịch sử/tiến độ; màn hình cần resume/progress phải chuyển sang nhóm profile-scoped mới. Không trộn item ID/version của hai luồng.

## 5. Lỗi và retry

| Status | Ý nghĩa / FE xử lý |
| --- | --- |
| 400 | Payload/cursor/enum sai, count không đủ hoặc không có cách đọc nhiễu hợp lệ; hiện lỗi, sửa input |
| 401 | Dùng cơ chế refresh token hiện có của FE, retry có kiểm soát |
| 404 | Profile/session/item không thuộc user, không tồn tại, hoặc phát bài từ catalog không còn khả dụng; không suy ra user khác tồn tại |
| 409 | Version cũ, câu đã trả lời khác, terminal state, requestId đổi payload, hoặc nguồn thay đổi khi phát; GET lại trạng thái trước khi quyết định retry |
| 413 | Body quá lớn |
| 429 | Đợi `Retry-After`; không tự tạo lượt/UUID mới |

Error dùng ProblemDetails chuẩn dự án, có traceId. Không tự POST lại answer với version mới trước khi kiểm tra lựa chọn đã được ghi; thao tác ở tab khác có thể đã trả lời câu đó. Với lỗi phát bài do nguồn thay đổi nhưng chưa có session, GET lại options rồi retry payload hợp lệ.

## 6. Transaction, query và kiểm thử

- Phát bài: request receipt lookup → owned profile/topic context → sample + distractors trong một SQL có LIMIT → transaction gồm conditional root INSERT, summary `ON CONFLICT DO NOTHING`, batch INSERT snapshot items. Source revision/publication và owner/locale được kiểm tra lại trong câu INSERT; shared row locks giữ nguồn tới commit.
- Trả lời: snapshot read → root version CAS → item CAS trong transaction. Câu cuối thêm khóa một summary row, Domain cập nhật counters/receipt rồi ghi cùng transaction; hai session hoàn thành cùng topic không làm mất increment.
- Bỏ dở chỉ đổi một root row, dùng một conditional UPDATE; không cần transaction thủ công cho một statement.
- Tất cả write root kiểm tra owner tại SQL; GET lịch sử/detail chỉ scope owner, không phụ thuộc publication hiện tại. Summary không nhận input từ FE.
- Không có query theo vòng lặp câu hỏi hay N+1; lịch sử chỉ project counters. Pagination dùng keyset, không OFFSET; sử dụng index trong migration model.

Budget thông thường, tính số SQL commands (không tính BEGIN/COMMIT):

| Luồng | SQL |
| --- | ---: |
| Options, detail, summary, progress detail/page có dữ liệu | 1 |
| History có dữ liệu | 1 |
| History/progress page rỗng cần xác minh profile | 2 |
| Phát mới | 6 |
| Retry phát cùng requestId đã tồn tại | 1 |
| Answer thường | 3 |
| Answer cuối + progress | 5 |
| Answer/abandon no-op với version hiện tại | 2 |
| Abandon mới | 2 |

Trường hợp create race có thể thêm lookup lấy snapshot đã thắng. Budget không phải latency/SLA; chưa có load test để khẳng định RPS. Test tích hợp kiểm tra SQL budget, ownership, version, body validation, che đáp án, retry, pagination, race và toàn bộ topic seed ở Nhật/Đức trên PostgreSQL riêng.

```bash
# Domain và EF model, không cần DB:
dotnet run --project tests/LearningTopicPractice.Tests

# Full test: chỉ chấp nhận DB trống/riêng có đúng tên learning_topic_practice_tests.
# Tuyệt đối không trỏ vào DB ứng dụng; runner kiểm tra tên + bảng trống trước migration.
LEARNING_TOPIC_PRACTICE_TEST_DATABASE='Host=localhost;Port=55436;Database=learning_topic_practice_tests;Username=topic_test;Password=<test-password>' \
  dotnet run --project tests/LearningTopicPractice.Tests
```

Cấu trúc code: `Application/LearningTopicPractice` chứa command/query/DTO; `Application/LearningProgress` chứa progress query/DTO; interfaces trong `Application/Common/Interfaces`; EF repositories trong `Infrastructure/Persistence/Repositories`; HTTP contract/controller trong `Api`. Domain và migration theo [tài liệu model](learning-topic-practice-model.md).
