# API luyện đọc, lịch sử và tiến độ — tích hợp FE

API phục vụ bắt đầu bài đọc, trả lời từng câu, tiếp tục lượt đang làm, xem lịch sử và theo dõi kết quả theo LearningProfile. Lượt luyện giữ snapshot toàn bộ đoạn văn/bản dịch và các câu hỏi đã phát. Backend chấm đáp án từ snapshot và ghi nhận tiến độ khi hoàn thành.

Model, constraint và migration nằm trong [reading-practice-model.md](reading-practice-model.md). Catalog đoạn đọc và API tự kiểm tra được mô tả trong [reading-api.md](reading-api.md).

## Chuẩn bị backend

Từ root backend, dùng .NET10, PostgreSQL và connection string hiện có trong user-secrets.

```bash
dotnet restore RealityLoop.slnx
dotnet build RealityLoop.slnx --no-restore
dotnet ef database update --project src/Infrastructure --startup-project src/Api -- --environment Development
dotnet run --project src/Api --launch-profile http
```

Migration cần có `20261220030238_AddReadingPracticeAndProgress`. Các API dùng schema đã tạo ở bước model. Startup thông thường cần DB đã được migrate. Quá trình kiểm thử đợt triển khai này dùng database PostgreSQL riêng.

## Quy ước HTTP

Prefix dùng chung `/api/v1`. Đặt hai route gốc theo profile người dùng đang thao tác.

```text
P = /api/v1/learning-profiles/{profileId}/reading-practice
R = /api/v1/learning-profiles/{profileId}/reading-passage-progress
```

| Method | Route | FE sử dụng |
| --- | --- | --- |
| GET | `P/options` | Khám phá bài đọc có thể luyện và số câu khả dụng |
| POST | `P/sessions` | Phát một lượt luyện, hỗ trợ retry bằng RequestId |
| GET | `P/sessions` | Lịch sử và tìm lượt InProgress để tiếp tục |
| GET | `P/sessions/{sessionId}` | Khôi phục snapshot, đáp án đã chốt và kết quả |
| POST | `P/sessions/{sessionId}/items/{sessionItemId}/answer` | Chốt một lựa chọn và nhận feedback |
| POST | `P/sessions/{sessionId}/abandon` | Bỏ dở lượt và giữ lịch sử |
| GET | `R/summary` | Tổng quan tiến độ đọc của profile |
| GET | `R` | Tiến độ từng đoạn đọc có phân trang |
| GET | `R/{passageId}` | Chi tiết tiến độ một đoạn đọc |

Các endpoint yêu cầu Bearer access token, trả `Cache-Control: no-store` và áp dụng policy `learning-profiles`. POST giới hạn body4096 byte và từ chối field JSON ngoài contract. FE sử dụng cơ chế refresh token hiện có của ứng dụng.

Backend lấy user từ JWT, xác minh profile.UserId và scope session/item. Scope không thuộc user trả404. ID Snowflake trả dưới dạng string, FE giữ nguyên chuỗi khi xây route. Version là number nguyên dương, enum trả tên `InProgress`, `Completed`, `Abandoned`, timestamps là ISO8601 UTC.

Ngôn ngữ đích và ngôn ngữ giải thích lấy từ profile. FE có giao diện tiếng Việt dùng profile.ExplanationLanguage=`vi`. Khi đổi profile, hủy request cũ và thay query key/state theo profileId.

## Khám phá bài đọc

```http
GET P/options?pageSize=20
Authorization: Bearer ACCESS_TOKEN
```

Response gồm `learningProfileId`, `languageId`, `languageCode`, `explanationLanguage`, `minQuestionCount=1`, `maxQuestionCount=100`, `defaultQuestionCount=5`, `passages`, `nextCursor`.

Mỗi passage có `id`, `code`, `nativeTitle`, `title`, `translationLocale`, `isTranslationFallback`, `availableQuestionCount`, `canStart`, `sortOrder`, `version`.

Query `pageSize` mặc định20, khoảng1–100. Gửi lại `nextCursor` dưới query `after` đã URL-encode để lấy trang kế tiếp, giữ pageSize/profile nhất quán. Cursor theo `(sortOrder,id)`. Trang cuối hoặc ngôn ngữ đang bật chưa có đoạn xuất bản trả passages rỗng và nextCursor null. Profile không thuộc user, ngôn ngữ thiếu/tắt trả404.

Count chỉ tính câu đã xuất bản, khớp revision đoạn và có bản dịch câu hiện hành với số lựa chọn khớp nguồn. Backend chọn locale yêu cầu rồi `en`. Bản dịch đoạn văn có cùng chính sách fallback và phải khớp revision đoạn gốc. Khi thiếu bản dịch đoạn, title dùng nativeTitle và lượt vẫn có thể đọc đoạn gốc.

FE có thể đặt số câu ban đầu bằng `Math.min(defaultQuestionCount, availableQuestionCount)` khi canStart=true. Tập câu được phát theo `(sortOrder,id)` của câu nguồn, giới hạn questionCount.

## Phát lượt luyện

```http
POST P/sessions
Authorization: Bearer ACCESS_TOKEN
Content-Type: application/json
```

```json
{
  "requestId": "11111111-1111-1111-1111-111111111111",
  "passageCode": "introductions-student",
  "passageVersion": 1,
  "questionCount": 5
}
```

`requestId` là UUID khác empty do FE tạo một lần cho thao tác bắt đầu. Retry lỗi mạng giữ nguyên UUID và payload. `passageCode` lấy từ options/catalog. `passageVersion` bắt buộc, lấy từ options.version hoặc detail.passage.version của đoạn người học đang mở. `questionCount` tùy chọn, mặc định5 và trong khoảng1–100.

Response201 và Location trỏ đến `P/sessions/{id}`. Retry cùng payload trả snapshot của lượt đã tạo với cùng ID và trạng thái hiện tại. Dùng lại requestId với code/version/count khác trả409. Retry vẫn tìm được lượt sau khi nguồn đã được sửa, ẩn hoặc locale của profile đã đổi.

Tạo mới cần đoạn đúng version, đủ câu khả dụng, ngôn ngữ bật và nguồn xuất bản. Snapshot chứa body gốc, bản dịch thực tế và câu/giải thích/đáp án của revision đã chọn. Source guard kiểm tra lại owner, ngôn ngữ, locale, publication, version đoạn/câu/bản dịch và số options trong transaction ghi. Khi source đổi giữa các truy vấn, API trả409 để FE tải lại. Nếu số câu khả dụng thấp hơn count yêu cầu, API trả400.

### Response phiên luyện

Root response có cấu trúc sau.

| Field | Ý nghĩa |
| --- | --- |
| `session` | Metadata và kết quả tổng hợp lượt |
| `body` | Snapshot đoạn văn gốc |
| `translatedBody`, `notes` | Snapshot bản dịch/ghi chú, nullable |
| `translationLocale`, `translationVersion` | Locale và revision bản dịch đoạn thực tế, nullable |
| `items` | Các câu đã phát theo position |

`session` gồm `id`, `requestId`, `learningProfileId`, `readingPassageId`, `passageCode`, `nativeTitle`, `title`, `languageId`, `targetLanguage`, `explanationLanguage`, `passageVersion`, `questionCount`, `status`, `answeredCount`, `correctCount`, `incorrectCount`, `unansweredCount`, `accuracyPercentage`, `version`, `createdAt`, `updatedAt`, `endedAt`, `progressRecordedAt`.

`accuracyPercentage` tính trên số câu đã trả lời, nullable khi chưa có câu trả lời. Receipt `progressRecordedAt` xuất hiện khi lượt được ghi nhận vào summary.

Mỗi item có `id` là sessionItemId, `readingQuestionId` là ID câu catalog, `questionCode`, `position`, `prompt`, `options`, `translationLocale`, `questionVersion`, `translationVersion`, `selectedOptionIndex`, `correctOptionIndex`, `isCorrect`, `explanation`, `answeredAt`.

FE dùng `item.id` để nộp đáp án. Options có2–4 lựa chọn, index0-based và giữ thứ tự snapshot. Các field selected/correct/isCorrect/explanation/answeredAt của câu chưa trả lời là null. Sau khi chốt, API trả index đã chọn, index đúng và giải thích của câu đó. Body/prompt/options render dưới dạng text thuần, giữ xuống dòng của đoạn văn.

## Trả lời, tiếp tục và bỏ dở

```http
POST P/sessions/{sessionId}/items/{sessionItemId}/answer
Content-Type: application/json
```

```json
{ "selectedOptionIndex": 0, "version": 1 }
```

Version là `session.version` mới nhất. Response200 là toàn bộ phiên với trạng thái cập nhật. FE thay state phiên bằng response server, tuần tự hóa thao tác trả lời trong cùng lượt và khóa nút nộp khi request đang chạy.

Câu đã chốt giữ nguyên lựa chọn. Cùng đáp án với version hiện tại trả trạng thái hiện tại theo no-op. Đổi đáp án đã chốt trả409. Version cũ trả409. Nếu request trước bị mất response, FE GET detail, kiểm tra selectedOptionIndex/answeredAt rồi tiếp tục bằng version mới. Root version cuối lượt có thể tăng thêm khi ghi receipt, FE luôn dùng giá trị server trả về.

Câu cuối chuyển Completed và ghi root, đáp án cuối, receipt và progress trong cùng transaction. Hai lượt khác nhau hoàn thành cùng đoạn được serialize trên đúng summary row. Hai request cùng root cạnh tranh expected version sẽ có một lần ghi thắng.

`GET P/sessions/{sessionId}` trả snapshot đã lưu để tiếp tục hoặc xem kết quả. Nguồn được sửa/ẩn và language bị tắt vẫn giữ lịch sử/resume của chủ sở hữu. Các câu còn lại trong lượt đã phát tiếp tục được chấm theo snapshot.

```http
POST P/sessions/{sessionId}/abandon
Content-Type: application/json
```

```json
{ "version": 3 }
```

Bỏ dở trả200 với trạng thái Abandoned, giữ câu đã trả lời. Retry bỏ dở với version hiện tại là no-op. Completed giữ terminal state. Lượt bỏ dở giữ kết quả trong lịch sử, còn summary tổng hợp các lượt Completed.

## Lịch sử và tiến độ

`GET P/sessions?status=InProgress&passageCode=introductions-student&pageSize=20` dùng cho tiếp tục bài. Bỏ status để xem mọi trạng thái. Query status/code tùy chọn, pageSize1–100 mặc định20, `before` là nextCursor của trang trước. Response gồm items là session metadata và nextCursor nullable. History sắp ID giảm dần và giữ title/code snapshot, payload đoạn văn được tải qua detail.

`GET R/summary` trả `learningProfileId`, `targetLanguage`, `totalPassageCount`, `practicedPassageCount`, `completedSessionCount`, `answeredQuestionCount`, `correctAnswerCount`, `incorrectAnswerCount`, `accuracyPercentage`, `lastPracticedAt`.

`GET R?pageSize=20&after=...` dùng cursor `(sortOrder,id)` như options, trả items/nextCursor. `GET R/{passageId}` trả một item gồm `learningProfileId`, `readingPassageId`, `passageCode`, `sortOrder`, `isAvailable`, `availableQuestionCount`, các counter/accuracy/lastPracticedAt cùng `version`, `createdAt`, `updatedAt`.

Đoạn chưa bắt đầu trả counter0, version0 và timestamps null. Khi phát lượt đầu, progress row được tạo với counter0 và version1. Các lượt Completed được cộng một lần. Đoạn đã ẩn nhưng từng bắt đầu vẫn xuất hiện trong tiến độ. `isAvailable` phản ánh khả năng bắt đầu lượt mới theo source hiện tại. Tổng lượt/accuracy thể hiện kết quả bài luyện đã chấm.

## Today

`GET /api/v1/learning-profiles/{profileId}/today` bổ sung `progress.reading` với cùng cấu trúc summary ở trên.

`continueLearning` có thêm discriminator `kind="Reading"`. Với card này, `id` là sessionId, `scopeId` là readingPassageId, `scopeCode` là passageCode. FE mở `P/sessions/{id}` để resume. Tên card dùng title snapshot của lượt, cùng version và số câu đã trả lời hiện tại.

FE cần cập nhật enum/union điều hướng để xử lý Reading và thêm khối tiến độ đọc. Today giữ read snapshot transaction, tổng hợp summary và giới hạn danh sách tiếp tục ở server.

## Xử lý lỗi và đồng bộ state FE

| Status | FE xử lý |
| --- | --- |
| 400 | Sửa payload/query, số câu vượt pool, index ngoài lựa chọn thực tế |
| 401 | Thực hiện auth/refresh token theo luồng hiện tại |
| 404 | Scope thiếu/không thuộc chủ sở hữu hoặc nguồn mới thiếu/ẩn, tải lại danh sách phù hợp |
| 409 | Tạo bài thì tải lại source/options và dùng requestId mới cho thao tác mới. Đang làm thì GET detail để đối chiếu đáp án và lấy version mới |
| 413 | Body quá4096 byte, kiểm tra payload đúng contract |
| 429 | Tôn trọng Retry-After trước khi gửi tiếp |

Sau answer/abandon thành công, thay state detail bằng response và invalidate history, passage progress, summary và Today của đúng profile. Khi phát bài thành công, invalidate history/Today/progress row vì đã tạo lượt và summary rỗng. Query key bao gồm profileId và các filter/cursor. Giữ requestId tạo bài đang retry cho tới khi xác định được kết quả.

## Ví dụ TypeScript

Ví dụ dùng request wrapper đã xử lý Bearer/auth của FE. `ReadingSession` giữ các field FE cần cho tương tác.

```ts
type ReadingItem = {
  id: string;
  readingQuestionId: string;
  position: number;
  prompt: string;
  options: string[];
  selectedOptionIndex: number | null;
  correctOptionIndex: number | null;
  isCorrect: boolean | null;
  explanation: string | null;
  answeredAt: string | null;
};
type ReadingSession = {
  session: {
    id: string;
    version: number;
    status: "InProgress" | "Completed" | "Abandoned";
    questionCount: number;
    answeredCount: number;
    correctCount: number;
    title: string;
    passageCode: string;
    passageVersion: number;
    progressRecordedAt: string | null;
  };
  body: string;
  translatedBody: string | null;
  notes: string | null;
  items: ReadingItem[];
};
type RequestApi = <T>(path: string, init?: RequestInit) => Promise<T>;

function readingPractice(api: RequestApi, profileId: string) {
  const root = `/api/v1/learning-profiles/${encodeURIComponent(profileId)}/reading-practice`;
  return {
    start(requestId: string, passageCode: string, passageVersion: number, questionCount: number) {
      return api<ReadingSession>(`${root}/sessions`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ requestId, passageCode, passageVersion, questionCount }),
      });
    },
    resume(sessionId: string) {
      return api<ReadingSession>(`${root}/sessions/${encodeURIComponent(sessionId)}`);
    },
    answer(current: ReadingSession, sessionItemId: string, selectedOptionIndex: number) {
      return api<ReadingSession>(`${root}/sessions/${encodeURIComponent(current.session.id)}/items/${encodeURIComponent(sessionItemId)}/answer`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ selectedOptionIndex, version: current.session.version }),
      });
    },
    abandon(current: ReadingSession) {
      return api<ReadingSession>(`${root}/sessions/${encodeURIComponent(current.session.id)}/abandon`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ version: current.session.version }),
      });
    },
  };
}
```

Một thao tác bắt đầu mới dùng `crypto.randomUUID()`, giữ cùng UUID khi retry. FE chọn bài qua options hoặc catalog đã có và render snapshot từ response phiên.

## Kiến trúc và query budget

Controller/contracts thuộc Api. Commands/Queries, DTO, validation và interface persistence thuộc Application. Domain giữ invariant của ba entity hiện có. Repositories và query nguồn dùng chung với catalog thuộc Infrastructure. Handler được đăng ký trực tiếp qua DI theo codebase.

Các lệnh được tham số hóa, truyền CancellationToken và query đọc dùng AsNoTracking. Options giới hạn trang trước khi đếm câu/chọn bản dịch. Source selection giới hạn questionCount theo index thứ tự câu. Create dùng transaction với source guard/FOR SHARE, unique RequestId và batch INSERT children. Answer dùng root/child CAS. Câu cuối khóa một summary row trước root CAS, rồi lưu receipt và summary cùng transaction. Abandon đổi một root qua conditional UPDATE.

| Flow | SQL command thông thường |
| --- | ---: |
| Options | 1 |
| Tạo mới lượt5 câu | 6 |
| Retry tạo với RequestId đã có | 1 |
| History có dữ liệu | 1 |
| History rỗng hoặc thiếu owner | 2 |
| Detail | 1 |
| Trả lời câu thường | 3 |
| Trả lời câu cuối | 5 |
| Retry cùng đáp án với version hiện tại | 2 |
| Abandon/retry abandon | 2 |
| Progress summary/detail | 1 |
| Progress page có dữ liệu | 1 |
| Progress page rỗng hoặc thiếu owner | 2 |
| Today | 2 |

Budget trên tính các câu SQL dữ liệu, transaction boundaries do provider quản lý riêng. Batch lớn có thể được provider chia theo giới hạn tham số/batching. Các trường hợp source thay đổi, tạo trùng đồng thời hoặc lỗi validation có budget tương ứng đường đi đó.

## Kiểm thử

```bash
dotnet build RealityLoop.slnx --no-restore
# Domain/model
dotnet run --project tests/ReadingPractice.Tests --no-build
# Thêm migration, HTTP, source guard, retry, concurrency và rollback trên DB riêng ban đầu rỗng
READING_PRACTICE_TEST_DATABASE='Host=localhost;Port=55448;Database=reading_practice_tests;Username=postgres;Password=YOUR_TEST_PASSWORD' \
  dotnet run --project tests/ReadingPractice.Tests --no-build
```

Runner chặn database tên khác hoặc đã có bảng. Suite tạo/chỉnh/xóa dữ liệu thử trong database này.

## Kết quả xác minh

Ngày 2026-12-20 trên PostgreSQL17 cô lập.

- ReadingPractice.Tests qua500 kiểm tra Domain/model/PostgreSQL/HTTP, gồm nguồn đổi giữa đọc và ghi, ownership, retry tạo, concurrent create/answer/complete, rollback câu cuối và phát phiên100 câu.
- Reading.Tests qua1413 kiểm tra hồi quy catalog/domain/DB/HTTP sau khi chia sẻ query nguồn.
- Today.Tests qua132 kiểm tra model/PostgreSQL/HTTP. Luồng Reading trong Today được kiểm tra thêm ở ReadingPractice.Tests.
- Build toàn solution thành công với0 lỗi. Môi trường ghi nhận warning CS8604 tại OAuth hiện có, NU1903 cho Microsoft.Bcl.Cryptography10.0.2 và NU1900 khi truy cập metadata audit NuGet trong các lượt build.
