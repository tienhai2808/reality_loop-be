# API tiến độ học ngữ pháp và tích hợp FE

Feature hỗ trợ hiển thị tiến độ từng điểm ngữ pháp, ghi nhận học, xác nhận hoàn thành và học lại.
Trạng thái thuộc từng LearningProfile và target language của profile đó.
`Completed` ghi nhận thao tác xác nhận đã học của người dùng. Feedback đúng/sai và lịch sử làm bài
được cung cấp qua [API luyện ngữ pháp](grammar-practice-api.md).

Các API dùng JWT, prefix `/api/v1`, CORS, ProblemDetails và policy `learning-profiles` hiện có.
User được lấy từ JWT, profile được chỉ rõ trong URL để FE gắn thao tác với đúng ngôn ngữ.
Header xác thực dùng access token ứng dụng.

```http
Authorization: Bearer <accessToken>
```

| Method | Đường dẫn sau `/api/v1` | Dùng cho |
| --- | --- | --- |
| GET | `/learning-profiles/{profileId}/grammar-progress` | Tổng quan số điểm và tỷ lệ hoàn thành |
| GET | `/learning-profiles/{profileId}/grammar-points/progress` | Trạng thái từng điểm, có filter và cursor |
| GET | `/learning-profiles/{profileId}/grammar-points/{pointId}/progress` | Chi tiết để dựng màn hình và đồng bộ sau conflict |
| POST | `/learning-profiles/{profileId}/grammar-points/{pointId}/progress` | Ghi action Study, Complete hoặc Restart |

`profileId` và `pointId` là Snowflake ID dương. FE giữ nguyên dạng string khi lưu state và ghép URL.
`pointId` lấy từ `id` của catalog hoặc `grammarPointId` của progress. `pointCode` dùng để nối với
đường dẫn nội dung và phạm vi luyện tập. `version` gửi khi ghi là version của progress vừa nhận.

`GET /learning-profiles/{profileId}/grammar-progress` trả 200 với cấu trúc sau.

```ts
interface GrammarProgressSummary {
  learningProfileId: string;
  targetLanguage: string;
  totalPoints: number;
  notStartedPoints: number;
  learningPoints: number;
  completedPoints: number;
  lastStudiedAt: string | null;
  completionPercentage: number;
}
```

PostgreSQL tính tổng trên các point đã xuất bản thuộc target language đang bật.
`notStartedPoints = totalPoints - learningPoints - completedPoints`.
`completionPercentage` tính bằng tỷ lệ Completed/Total, làm tròn hai chữ số, trả 0 khi tổng bằng 0.
`lastStudiedAt` là thời điểm học gần nhất trong các point được tính, null khi tập đó chưa có tiến độ.
Profile thuộc caller nhưng chưa có catalog đang bật trả tổng bằng 0.
Profile thiếu hoặc thuộc user khác trả cùng status 404.

`GET /learning-profiles/{profileId}/grammar-points/progress` trả `{items, nextCursor}`.
Mỗi item có cùng DTO với GET chi tiết và POST.

```ts
type GrammarPointLearningState = "NotStarted" | "Learning" | "Completed";
type GrammarPointProgressAction = "Study" | "Complete" | "Restart";

interface GrammarPointProgress {
  learningProfileId: string;
  grammarPointId: string;
  pointCode: string;
  sortOrder: number;
  status: GrammarPointLearningState;
  version: number;
  lastStudiedAt: string | null;
  completedAt: string | null;
  createdAt: string | null;
  updatedAt: string | null;
}

interface GrammarPointProgressPage {
  items: GrammarPointProgress[];
  nextCursor: string | null;
}
```

Các point chưa bắt đầu vẫn xuất hiện trong danh sách với `status: "NotStarted"`, `version: 0`
và toàn bộ timestamp null. Đây là trạng thái đọc được suy ra từ catalog khi chưa có bản ghi cá nhân.
GET chỉ đọc dữ liệu. Tiến độ áp dụng cho toàn bộ catalog, gồm các point có nội dung lý thuyết
đang chờ bổ sung bộ câu hỏi luyện tập.

Danh sách nhận các query sau.

| Query | Ý nghĩa |
| --- | --- |
| `status` | Tùy chọn NotStarted, Learning hoặc Completed |
| `pageSize` | 1–100, mặc định 100 |
| `after` | Cursor nguyên chuỗi lấy từ nextCursor của trang trước |

Thứ tự là `(sortOrder ASC, grammarPointId ASC)`, khớp convention cursor của catalog.
FE encode cursor khi đưa vào URL bằng `URLSearchParams` hoặc `encodeURIComponent`.
Ví dụ lọc danh sách đang học bằng `?status=Learning&pageSize=20`.
Trang trống hoặc hết cursor trả `items: []`, `nextCursor: null`.
Profile thuộc caller có tập nội dung rỗng trả 200. Profile thiếu hoặc ngoài ownership trả 404.

`GET /learning-profiles/{profileId}/grammar-points/{pointId}/progress` trả DTO của một point.
Point phải thuộc target language đang bật và đã xuất bản. Resource thiếu, sai ngôn ngữ hoặc
ngoài ownership trả 404. Có thể dùng endpoint này để đọc trạng thái hiện tại sau khi request ghi
timeout hoặc nhận 409.

`POST /learning-profiles/{profileId}/grammar-points/{pointId}/progress` nhận payload như sau.

```json
{
  "action": "Study",
  "version": 0
}
```

Action và version đều bắt buộc. Version không âm, JSON enum dùng các tên action trong bảng.
Body giới hạn 4 KiB, các field ngoài contract bị từ chối. Thời gian và ID bản ghi tiến độ
được server cấp bằng TimeProvider/Snowflake hiện có.

| Action | Khi chưa có tiến độ | Khi đã có tiến độ |
| --- | --- | --- |
| Study | Tạo Learning, version 1 | Ghi thời điểm học mới và tăng version, giữ trạng thái hiện tại |
| Complete | Tạo và hoàn thành ngay, version 2 | Chuyển Completed, đặt completedAt và tăng version |
| Restart | Trả 400 | Từ Completed sang Learning, xóa completedAt và tăng version |

POST thành công trả 200 cùng DTO mới. FE thay dữ liệu cũ bằng response rồi cập nhật danh sách/tổng quan.
Mốc `createdAt` giữ thời điểm bắt đầu đầu tiên. Học thêm một point đã Completed cập nhật lần học
gần nhất và giữ mốc hoàn thành. Sau Restart, lần Complete tiếp theo ghi mốc hoàn thành mới.

Study đúng timestamp đã ghi, Complete khi đã Completed và Restart khi đang Learning là no-op.
Response giữ nguyên version/timestamp trong các trường hợp này, storage vẫn kiểm tra owner,
publication và version. Handler điều chỉnh clock ít nhất bằng updatedAt đã ghi để giữ thứ tự thời gian.

Mỗi request phải gửi version progress hiện tại. Khi client đang giữ NotStarted, gửi 0.
Snapshot cũ trả 409, gồm cả request có action giống request trước nhưng version đã cũ.
Hai thiết bị ghi cùng một version có một writer thành công. Writer còn lại tải lại trạng thái.
Mỗi cặp profile/point được UNIQUE bảo vệ khi tạo đồng thời.

FE có thể ghép màn hình theo các bước sau.

1. Lấy LearningProfile hiện tại và giữ profile ID làm scope của state/request.
2. Lấy danh mục từ `/api/v1/languages/{targetLanguage}/grammar-points`, truyền locale theo ngôn ngữ giải thích của profile.
3. Lấy progress page, ghép `catalog.items[].id` với `progress.items[].grammarPointId` để gắn trạng thái lên card.
   Với item nằm ngoài trang progress đã tải, GET chi tiết cung cấp state/version chính xác khi mở card.
4. Khi mở detail, lấy nội dung từ API catalog theo pointCode và progress theo pointId.
5. Nút bắt đầu học/học tiếp gửi Study. Nút đã học xong gửi Complete. Nút học lại gửi Restart.
   FE gửi một thao tác tại một thời điểm cho cùng point và dùng version mới từ response.
6. Sau ghi thành công, cập nhật card/detail và tải lại summary. Khi filter trạng thái thay đổi membership,
   tải lại trang progress để hiển thị đúng tập kết quả.

Client HTTP trong ví dụ đã gắn access token và dùng luồng refresh token hiện có của FE.
`api.get/post<T>` trả response body kiểu T và nhận đường dẫn tính từ API origin.

```ts
const root = (profileId: string) => `/api/v1/learning-profiles/${profileId}`;

const getSummary = (profileId: string) =>
  api.get<GrammarProgressSummary>(`${root(profileId)}/grammar-progress`);

const getPointProgress = (profileId: string, pointId: string) =>
  api.get<GrammarPointProgress>(`${root(profileId)}/grammar-points/${pointId}/progress`);

const getProgressPage = (
  profileId: string,
  status?: GrammarPointLearningState,
  after?: string,
) => {
  const query = new URLSearchParams({ pageSize: "20" });
  if (status) query.set("status", status);
  if (after) query.set("after", after);
  return api.get<GrammarPointProgressPage>(`${root(profileId)}/grammar-points/progress?${query}`);
};

const record = (progress: GrammarPointProgress, action: GrammarPointProgressAction) =>
  api.post<GrammarPointProgress>(
    `${root(progress.learningProfileId)}/grammar-points/${progress.grammarPointId}/progress`,
    { action, version: progress.version },
  );
```

Sau timeout hoặc 409, FE GET chi tiết và render trạng thái server đã ghi.
Nếu thao tác vẫn phù hợp, FE có thể gửi lại bằng version mới.
Request progress lấy version từ DTO progress. Version của nội dung catalog quản lý revision nội dung.
Khi đổi profile, các request tiếp theo và dữ liệu hiển thị dùng profile mới.

Để hiển thị kết quả luyện trên trang chi tiết, dùng history của feature luyện ngữ pháp.

```http
GET /api/v1/learning-profiles/{profileId}/grammar-practice/sessions?grammarPointCode={pointCode}&pageSize=5
```

Filter này lấy các lượt được tạo với scope point đó. Lượt tổng hợp có grammarPointId null trong summary.
Feedback từng câu và điểm của lượt được lấy từ GET chi tiết session theo luồng API luyện ngữ pháp.
Progress được cập nhật qua các thao tác Study/Complete/Restart ở màn hình học.

Lỗi dùng ProblemDetails/traceId theo middleware chung.

| Status | Cách xử lý |
| --- | --- |
| 400 | Sửa action/version/query hoặc thao tác Restart trên point chưa bắt đầu |
| 401 | Dùng luồng refresh/login của ứng dụng |
| 404 | Tải lại profile/catalog tương ứng với resource đang truy cập |
| 409 | GET lại progress và đồng bộ version trước thao tác tiếp theo |
| 413 | Giảm body về đúng contract, giới hạn 4 KiB |
| 429 | Chờ theo Retry-After |

Tập hiển thị và các thao tác học dùng language đang bật cùng point đã xuất bản.
Việc ẩn nội dung quyết định tập point được đọc/ghi qua các API này.
Bản ghi tiến độ được dùng tiếp khi nội dung được bật lại.

Feature giữ cấu trúc `Application/LearningProgress/Commands`, `Queries`, `Models`, `Validation`.
Controller gọi handler qua DI. `IGrammarPointProgressRepository` nằm ở Application, implementation
nằm trong `Infrastructure/Persistence/Repositories`. Domain quản lý các invariant và chuyển trạng thái.
Validation ID/version và cursor dùng logic dùng chung hiện có.

| Luồng | Số lệnh dữ liệu của feature |
| --- | --- |
| Tổng quan | 1, aggregate tại PostgreSQL |
| Chi tiết | 1 |
| Page có kết quả | 1, giới hạn pageSize + 1 tại DB |
| Page trống | 2, thêm EXISTS phân biệt ownership |
| POST thành công hoặc no-op | 2, một lần đọc context và một lệnh ghi/kiểm tra version |
| Payload/query sai | 0 |

Query budget được đo bằng interceptor trong kiểm thử HTTP. Xác thực phiên dùng pipeline chung.
Read dùng AsNoTracking. Index `(learning_profile_id, grammar_point_id)` hỗ trợ tìm/cập nhật/left join
và UNIQUE tạo mới. Catalog index `(language_id, sort_order, id)` hỗ trợ page/cursor.

Mỗi thao tác ghi là một statement nguyên tử. INSERT SELECT kiểm tra lại owner, target language,
publication rồi xử lý tranh chấp cặp profile/point bằng ON CONFLICT. UPDATE dùng CTE kiểm tra eligibility
và điều kiện id/profile/point/version. Các dòng profile/language/point được khóa SHARE trong statement
ghi để kiểm tra lại thay đổi catalog xảy ra trong lúc chờ khóa. No-op dùng EXISTS theo cùng scope/version.

Các thao tác này cập nhật một dòng và dùng transaction tự động của statement PostgreSQL.
Migration được dùng là `20261117065515_AddGrammarPointProgress` ở bước model.
Triển khai theo cấu hình DB của môi trường ứng dụng.

```bash
dotnet ef database update --project src/Infrastructure --startup-project src/Api
dotnet run --project src/Api
```

Console runner `tests/GrammarProgress.Tests` chạy Domain và, khi có DB, cả EF/PostgreSQL/HTTP qua Kestrel.
Đặt `GRAMMAR_PROGRESS_TEST_DATABASE` thành connection string của DB trống biệt lập tên `grammar_progress_tests`.
Runner xác nhận tên DB và trạng thái trống trước khi áp migrations.

```bash
dotnet build RealityLoop.slnx -m:1 -p:UseSharedCompilation=false
dotnet tests/GrammarProgress.Tests/bin/Debug/net10.0/GrammarProgress.Tests.dll
```

Kiểm thử bao gồm ownership, target language, NotStarted ảo, summary/filter/cursor, action/version,
no-op, concurrent create/update, thay đổi publication trước ghi và trong lúc chờ khóa,
query budget, rate limit, preservation của lịch sử luyện và model/migration đã có.

Lần xác minh đạt 384 kiểm tra Domain/EF/PostgreSQL/HTTP của module và 309 kiểm tra hồi quy
tiến độ bảng chữ. Build toàn solution thành công. Lần biên dịch Application có cảnh báo
nullable CS8604 có sẵn tại OAuthLoginService. Các kiểm thử dùng PostgreSQL 17 và HTTP localhost
trong môi trường biệt lập.
