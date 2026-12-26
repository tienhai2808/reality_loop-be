# API đọc hiểu và tích hợp FE

Module phục vụ màn hình danh sách bài đọc, đọc đoạn văn, chọn đáp án và xem giải thích. Nội dung thuộc ngôn ngữ đích của LearningProfile. Luồng hiện tại tự kiểm tra các câu vừa nộp theo revision của danh mục. Phiên luyện đọc, lịch sử, tiến độ đọc cá nhân và Today được tích hợp qua [reading-practice-api.md](reading-practice-api.md).

Seed có 20 đoạn Nhật/Đức, mỗi đoạn 5 câu hỏi và bản dịch Việt/Anh. Model, dữ liệu và migration nằm trong [reading-model.md](reading-model.md).

## Quy ước chung

Prefix dùng chung `/api/v1`. Cả bốn endpoint yêu cầu `Authorization: Bearer ACCESS_TOKEN`, dùng policy `learning-content` hiện có và trả `Cache-Control: no-store`. FE xử lý refresh token bằng luồng xác thực hiện tại.

ID Snowflake trả về dưới dạng chuỗi. Version là số nguyên dương. Route `languageCode` lấy từ `LearningProfile.targetLanguage`, ví dụ `ja` hoặc `de`. FE có giao diện tiếng Việt truyền `locale=vi`. Locale mặc định là `en`, normalize lowercase và hỗ trợ language tag tối đa 35 ký tự.

`passageCode` là mã ổn định lấy từ discovery, tối đa 64 ký tự, bắt đầu bằng chữ ASCII và gồm chữ, số, gạch ngang. Backend đọc ngôn ngữ đang bật và nội dung đã xuất bản.

| Method | Đường dẫn sau prefix | Chức năng |
| --- | --- | --- |
| GET | `/languages/{languageCode}/reading-passages` | Danh sách đoạn đọc và số câu có thể luyện |
| GET | `/languages/{languageCode}/reading-passages/{passageCode}` | Nội dung gốc và bản dịch đoạn văn |
| GET | `/languages/{languageCode}/reading-passages/{passageCode}/questions` | Câu hỏi và lựa chọn thuộc revision đoạn văn vừa tải |
| POST | `/languages/{languageCode}/reading-passages/{passageCode}/practice/check` | Chấm một nhóm đáp án, trả kết quả và giải thích |

## Danh sách bài đọc

```http
GET /api/v1/languages/ja/reading-passages?locale=vi&pageSize=20
Authorization: Bearer ACCESS_TOKEN
```

Query gồm `locale`, `pageSize` mặc định 20 trong khoảng 1–100 và `after` tùy chọn. Response gồm `items` và `nextCursor`, với cursor null khi hết trang.

Mỗi item có các field sau.

| Field | Ý nghĩa |
| --- | --- |
| `id`, `languageCode`, `code` | Định danh và route chi tiết |
| `nativeTitle` | Tiêu đề bằng ngôn ngữ đích |
| `title` | Tiêu đề đã chọn theo locale, fallback về tiêu đề gốc |
| `translationLocale` | Locale bản dịch thực tế, nullable |
| `isTranslationFallback` | Bản dịch thực tế khác locale yêu cầu hoặc đang dùng nội dung gốc |
| `availableQuestionCount` | Số câu đã xuất bản, khớp revision nguồn và có bản dịch câu hỏi dùng được |
| `canPractice` | True khi `availableQuestionCount > 0` |
| `sortOrder`, `version`, `updatedAt` | Thứ tự, revision đoạn đọc và mốc cập nhật UTC |

Đưa nguyên `nextCursor` vào `after` của request kế tiếp và URL-encode giá trị. Giữ nguyên language, locale và pageSize giữa các trang. Cursor theo `(sortOrder, id)`, độ dài tối đa 30. Khi đổi profile hoặc locale, tải lại trang đầu. Catalog phản ánh dữ liệu hiện tại, FE refresh danh sách khi nội dung được biên tập.

Ngôn ngữ đang bật chưa có bài xuất bản trả `items=[]`, `nextCursor=null`. Ngôn ngữ thiếu hoặc đã tắt trả 404.

## Đọc đoạn văn

```http
GET /api/v1/languages/ja/reading-passages/introductions-student?locale=vi
Authorization: Bearer ACCESS_TOKEN
```

Response có `passage` là item metadata ở trên, cùng `body` là đoạn văn gốc, `translatedBody`, `notes` và `translationVersion`. Ba field sau nullable. FE render văn bản thuần, giữ xuống dòng. Lưu `passage.version` để tải câu hỏi và nộp đáp án.

Backend chọn bản dịch đoạn văn khớp `passage.version` theo thứ tự locale yêu cầu rồi `en`. Khi thiếu cả hai, FE vẫn có đoạn văn gốc và tiêu đề gốc. `translationVersion` là revision bản dịch đang hiển thị.

## Tải câu hỏi

```http
GET /api/v1/languages/ja/reading-passages/introductions-student/questions?passageVersion=1&locale=vi&pageSize=20
Authorization: Bearer ACCESS_TOKEN
```

`passageVersion` bắt buộc, là version từ detail. Query phân trang dùng cùng quy tắc với danh sách.

Response gồm `passageId`, `passageVersion`, `requestedLocale`, `items`, `nextCursor`. Mỗi item gồm `id`, `code`, `prompt`, `options`, `translationLocale`, `isTranslationFallback`, `sortOrder`, `version`, `translationVersion`.

`options` có 2–4 lựa chọn, giữ thứ tự nguồn. FE giữ nguyên index 0-based khi người dùng chọn. Đáp án đúng và giải thích được trả ở bước chấm.

Backend đối chiếu `question.passageVersion == passage.version`, chọn bản dịch hiện hành có `questionVersion == question.version` và số lựa chọn bằng nguồn. Thứ tự locale yêu cầu rồi `en`. Câu thiếu bản dịch dùng được sẽ được bỏ qua. Vì vậy trang có thể rỗng trong khi đoạn đọc vẫn tồn tại. `requestedLocale` phản ánh locale đã normalize để FE dùng khi nộp.

Nếu đoạn văn đổi revision kể từ lúc tải detail, API trả 409 kể cả cursor đang ở cuối trang. FE tải lại detail và các trang câu hỏi để có bộ nội dung đồng bộ.

## Chấm bài tự kiểm tra

```http
POST /api/v1/languages/ja/reading-passages/introductions-student/practice/check
Authorization: Bearer ACCESS_TOKEN
Content-Type: application/json
```

Payload minh họa có ID lấy từ câu hỏi thực tế.

```json
{
  "passageVersion": 1,
  "locale": "vi",
  "answers": [
    {
      "questionId": "1563703640160465000",
      "selectedOptionIndex": 0,
      "version": 1,
      "translationLocale": "vi",
      "translationVersion": 1
    }
  ]
}
```

FE gửi `passageVersion` và `requestedLocale` của trang câu hỏi, cùng `id`, `version`, `translationLocale`, `translationVersion` của từng item. `selectedOptionIndex` là index người dùng chọn. Giới hạn 1–100 câu duy nhất trong một request và body tối đa 32 KiB. Có thể nộp một phần bài hoặc nhiều nhóm khi bài có hơn 100 câu. Kết quả thống kê áp dụng cho nhóm vừa nộp.

Backend kiểm tra toàn bộ nhóm trước khi trả thành công. Mỗi câu phải thuộc đúng đoạn/ngôn ngữ, đang xuất bản và có bản dịch đã chọn. Revision đoạn, câu và bản dịch phải khớp, index phải nằm trong lựa chọn thực tế. `translationLocale` phải là locale yêu cầu hoặc `en`. Backend chấm từ đáp án nguồn trong DB và trả giải thích từ đúng bản dịch FE đã hiển thị. Một bản dịch ưu tiên mới được thêm vào sau khi tải bài vẫn cho phép chấm bản fallback tiếng Anh đã phát hành nếu revision đó còn hợp lệ.

Response gồm `passageId`, `passageVersion`, `requestedLocale`, `items`, `questionCount`, `correctCount`, `incorrectCount`, `accuracyPercentage`. Phần trăm làm tròn hai chữ số và các item giữ thứ tự nộp.

| Field trong result item | Ý nghĩa |
| --- | --- |
| `questionId`, `code` | Câu đã chấm |
| `selectedOptionIndex`, `correctOptionIndex` | Index đã chọn và index đúng |
| `isCorrect` | Kết quả đối chiếu |
| `selectedAnswer`, `correctAnswer` | Nội dung lựa chọn theo bản dịch đã nộp |
| `explanation` | Giải thích đáp án |
| `translationLocale`, `version`, `translationVersion` | Nguồn revision dùng để chấm |

## Xử lý lỗi phía FE

Response lỗi theo ProblemDetails hiện có của dự án.

| Status | Trường hợp và thao tác FE |
| --- | --- |
| 400 | Query/body sai, thiếu revision, ID trùng, quá 100 câu hoặc index ngoài lựa chọn. Kiểm tra state và payload |
| 401 | Xử lý xác thực/refresh token theo cơ chế hiện tại |
| 404 | Ngôn ngữ, đoạn, câu hoặc bản dịch đã nộp thiếu/ẩn. Quay lại discovery và tải lại nội dung |
| 409 | Đoạn gốc/câu/bản dịch câu hỏi đã đổi hoặc lựa chọn lệch nguồn. Bỏ state làm bài cũ và tải lại detail + questions |
| 413 | Body vượt 32 KiB. Gửi nhóm câu nhỏ hơn trong giới hạn |
| 429 | Chờ thời gian trong `Retry-After` rồi thử lại |

POST từ chối field JSON ngoài contract ở cả root và từng answer. Khi gặp lỗi của một câu, cả nhóm trả lỗi. Luồng chấm chỉ đọc danh mục nên FE có thể gửi lại cùng payload sau lỗi mạng.

## Ví dụ TypeScript

Đoạn sau nhận `apiBase` là URL backend, `accessToken` từ auth hiện tại và `targetLanguage` từ profile. Wrapper refresh token của dự án có thể gọi thay `request`.

```ts
type ReadingPassageSummary = {
  id: string;
  languageCode: string;
  code: string;
  nativeTitle: string;
  title: string;
  translationLocale: string | null;
  isTranslationFallback: boolean;
  availableQuestionCount: number;
  canPractice: boolean;
  sortOrder: number;
  version: number;
  updatedAt: string;
};
type ReadingPassagePage = { items: ReadingPassageSummary[]; nextCursor: string | null };
type ReadingPassageDetail = {
  passage: ReadingPassageSummary;
  body: string;
  translatedBody: string | null;
  notes: string | null;
  translationVersion: number | null;
};
type ReadingQuestion = {
  id: string;
  code: string;
  prompt: string;
  options: string[];
  translationLocale: string;
  isTranslationFallback: boolean;
  sortOrder: number;
  version: number;
  translationVersion: number;
};
type ReadingQuestionPage = {
  passageId: string;
  passageVersion: number;
  requestedLocale: string;
  items: ReadingQuestion[];
  nextCursor: string | null;
};
type ReadingResultItem = {
  questionId: string;
  code: string;
  selectedOptionIndex: number;
  correctOptionIndex: number;
  isCorrect: boolean;
  selectedAnswer: string;
  correctAnswer: string;
  explanation: string;
  translationLocale: string;
  version: number;
  translationVersion: number;
};
type ReadingResult = {
  passageId: string;
  passageVersion: number;
  requestedLocale: string;
  items: ReadingResultItem[];
  questionCount: number;
  correctCount: number;
  incorrectCount: number;
  accuracyPercentage: number;
};

function readingApi(apiBase: string, accessToken: string, targetLanguage: string) {
  const root = `${apiBase.replace(/\/$/, "")}/api/v1/languages/${encodeURIComponent(targetLanguage)}/reading-passages`;
  async function request<T>(url: string, init?: RequestInit): Promise<T> {
    const response = await fetch(url, {
      ...init,
      cache: "no-store",
      headers: {
        Authorization: `Bearer ${accessToken}`,
        ...(init?.body ? { "Content-Type": "application/json" } : {}),
      },
    });
    if (!response.ok) {
      const problem = await response.json();
      throw Object.assign(new Error(problem.detail ?? problem.title), {
        status: response.status,
        retryAfter: response.headers.get("Retry-After"),
      });
    }
    return response.json() as Promise<T>;
  }
  return {
    list(after?: string) {
      const query = new URLSearchParams({ locale: "vi", pageSize: "20" });
      if (after) query.set("after", after);
      return request<ReadingPassagePage>(`${root}?${query}`);
    },
    detail(code: string) {
      return request<ReadingPassageDetail>(`${root}/${encodeURIComponent(code)}?locale=vi`);
    },
    questions(code: string, passageVersion: number, after?: string) {
      const query = new URLSearchParams({ locale: "vi", passageVersion: String(passageVersion), pageSize: "20" });
      if (after) query.set("after", after);
      return request<ReadingQuestionPage>(`${root}/${encodeURIComponent(code)}/questions?${query}`);
    },
    check(code: string, page: ReadingQuestionPage, selected: Map<string, number>) {
      const answers = page.items
        .filter(q => selected.has(q.id))
        .map(q => ({
          questionId: q.id,
          selectedOptionIndex: selected.get(q.id)!,
          version: q.version,
          translationLocale: q.translationLocale,
          translationVersion: q.translationVersion,
        }));
      if (answers.length < 1 || answers.length > 100) throw new Error("Chọn từ 1 đến 100 câu.");
      return request<ReadingResult>(`${root}/${encodeURIComponent(code)}/practice/check`, {
        method: "POST",
        body: JSON.stringify({ passageVersion: page.passageVersion, locale: page.requestedLocale, answers }),
      });
    },
  };
}
```

FE có thể chấm từng trang như ví dụ hoặc gộp các item đã tải với cùng `passageId`, `passageVersion`, `requestedLocale`. Query key nên chứa target language, code, locale, passageVersion và cursor. Khi chuyển profile, hủy request cũ và xóa state đáp án tương ứng.

## Cấu trúc và truy vấn

Controller và request contract thuộc `Api`. Query/command handler, DTO, validation và repository interface thuộc `Application/Reading` và `Application/Common/Interfaces`. SQL projection và repository thuộc `Infrastructure/Persistence/Repositories`. Domain dùng bốn entity Reading hiện có.

GET danh sách thường chạy một SELECT, giới hạn trang trước khi đếm câu/bổ sung bản dịch và dùng index `(language_id, sort_order, id)`. Trang rỗng chạy thêm một SELECT phân biệt language thiếu/tắt. GET detail, GET questions và POST check mỗi flow dùng một SELECT. Các query dùng `AsNoTracking`, cancellation token và tham số hóa. GET questions giữ passage anchor ngay cả khi hết trang để kiểm tra revision chính xác.

POST check đọc passage, các câu được yêu cầu và các bản dịch ứng viên trong cùng một câu SQL. PostgreSQL cung cấp snapshot nhất quán của statement. Flow này chỉ đọc dữ liệu, chấm trên snapshot đó và trả revision đã dùng. Các thao tác cập nhật nội dung tiếp theo được phát hiện qua revision ở request kế tiếp.

## Chạy backend và kiểm thử

Áp dụng migration Reading từ bước model nếu DB chưa có bốn bảng.

```bash
dotnet restore RealityLoop.slnx
dotnet ef database update --project src/Infrastructure --startup-project src/Api
dotnet run --project src/Api
```

Giữ connection string, signing key và secrets theo cấu hình triển khai hiện tại. Module dùng seed trong migration và các policy sẵn có.

```bash
dotnet build RealityLoop.slnx --no-restore
dotnet run --project tests/Reading.Tests --no-build
```

Lệnh test trên chạy Domain/model/seed. Để chạy thêm migration và HTTP thực tế, dùng database PostgreSQL cô lập ban đầu rỗng có tên chính xác `reading_tests`.

```bash
READING_TEST_DATABASE='Host=localhost;Port=55446;Database=reading_tests;Username=postgres;Password=YOUR_TEST_PASSWORD' \
  dotnet run --project tests/Reading.Tests --no-build
```

Runner kiểm tra migration Up/Down/reapply, seed, constraint, HTTP/auth, phân trang toàn bộ seed, chấm điểm, revision/fallback, query budget và rate limit. Runner cập nhật/xóa dữ liệu kiểm thử trong DB này.

Kết quả xác minh ngày 2026-12-18 gồm 1413 kiểm tra Reading.Tests và 2492 kiểm tra hồi quy SeedCompletion.Tests đều qua trên PostgreSQL17 cô lập. Reading.Tests bao gồm batch 100 đáp án và tám request chấm đồng thời. Build toàn solution thành công.
