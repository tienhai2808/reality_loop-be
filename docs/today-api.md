# API Today — màn hình Học hôm nay

Today gom dữ liệu hiện có thành một màn hình vào học: từ đến hạn ôn, các lượt luyện đang làm và tiến độ từng kỹ năng. Tiến độ là số liệu lũy kế; từ đến hạn được tính tại một thời điểm UTC `asOf`. Không có bảng/task/mission mới, streak hay bộ đếm hoạt động theo ngày trong contract này.

## 1. Chạy backend

Tại root backend, với .NET10 và cấu hình DB/auth/storage hiện có:

```bash
dotnet restore RealityLoop.slnx
dotnet run --project src/Api --launch-profile http
```

Today không thêm migration, seed, appsettings hoặc yêu cầu init audio mới. Nếu DB chưa có các migration của các module trước, áp dụng migration hiện có trước khi chạy:

```bash
dotnet ef database update --project src/Infrastructure --startup-project src/Api -- --environment Development
```

Startup thường không tự migrate. Tác vụ này chỉ chạy trên DB kiểm thử riêng; chưa cập nhật DB ứng dụng hay R2. HTTP profile mặc định `http://localhost:5285`; FE dùng base URL/tunnel theo môi trường và CORS đã cấu hình.

## 2. Endpoint

```http
GET /api/v1/learning-profiles/{profileId}/today?continueLimit=5
Authorization: Bearer <accessToken>
```

- `profileId` lấy từ flow LearningProfile đang chọn. API xác minh profile.UserId theo token; profile khác/mất quyền/không tồn tại cùng trả404.
- `continueLimit` optional, mặc định5, từ1 đến20; là giới hạn **tổng** bài tiếp tục học trên cả năm module.
- GET chỉ đọc, không đổi profile đang chọn, không phát lượt mới, không ghi nhận học/ôn hoặc cộng điểm.
- Response200, `Cache-Control: no-store`; dùng policy rate limit `learning-profiles` hiện có. ID Snowflake trả string; giữ nguyên, không ép Number trong JavaScript.
- Không cần truyền locale, languageCode, userId, status hay ngày bắt đầu/kết thúc. Scope và locale lấy từ profile; `asOf` lấy một lần bằng TimeProvider của backend.

## 3. Cấu trúc response

| Field | FE sử dụng |
| --- | --- |
| profile | DTO LearningProfile hiện có, gồm target/native/explanation language, goal và version |
| isLanguageEnabled | Catalog ngôn ngữ hiện bật hay không; false cả khi chưa có catalog tương ứng |
| asOf | Mốc UTC dùng để đánh giá từ đến hạn của request này |
| vocabularyReview | Thẻ đã thêm vào bộ ôn, số đến hạn và thời điểm ôn tương lai gần nhất |
| progress.writingSystems | Tiến độ các item bảng chữ được publish, gộp các bảng của ngôn ngữ |
| progress.grammar | Tiến độ học các điểm ngữ pháp được publish |
| progress.learningTopics | Thống kê các lượt luyện đọc chủ đề đã Completed |
| progress.listening | Thống kê các lượt luyện nghe đã Completed |
| progress.reading | Thống kê lượt đọc đoạn văn đã Completed |
| continueLearning | Bài InProgress gần đây nhất từ năm module, đã giới hạn |
| hasMoreContinueLearning | Còn bài InProgress ngoài preview hay không |
| nextLesson | Bài curriculum đang học hoặc bài published chưa hoàn thành hiện hành kế tiếp; contract trong [learning-lessons-api.md](learning-lessons-api.md) |

Ví dụ minh họa đầy đủ (ID, count, tên không phải seed ID cố định):

```json
{
  "profile": {
    "id": "7001",
    "targetLanguage": "ja",
    "nativeLanguage": "vi",
    "explanationLanguage": "vi",
    "proficiencyLevel": "Beginner",
    "primaryGoal": "Study",
    "goalNote": null,
    "version": 1,
    "createdAt": "2026-12-01T09:00:00Z",
    "updatedAt": "2026-12-05T09:00:00Z"
  },
  "isLanguageEnabled": true,
  "asOf": "2026-12-11T09:00:00Z",
  "vocabularyReview": {
    "learningProfileId": "7001",
    "total": 20,
    "new": 5,
    "learning": 10,
    "reviewing": 5,
    "due": 12,
    "nextFutureReviewAt": "2026-12-11T10:00:00Z",
    "asOf": "2026-12-11T09:00:00Z"
  },
  "progress": {
    "writingSystems": {
      "total": 100,
      "learning": 10,
      "completed": 20,
      "lastStudiedAt": "2026-12-10T09:00:00Z",
      "notStarted": 70,
      "completionPercentage": 20
    },
    "grammar": {
      "total": 20,
      "learning": 4,
      "completed": 2,
      "lastStudiedAt": "2026-12-10T09:00:00Z",
      "notStarted": 14,
      "completionPercentage": 10
    },
    "learningTopics": {
      "learningProfileId": "7001",
      "targetLanguage": "ja",
      "totalTopicCount": 7,
      "practicedTopicCount": 1,
      "completedSessionCount": 1,
      "answeredQuestionCount": 5,
      "correctAnswerCount": 4,
      "lastPracticedAt": "2026-12-11T08:00:00Z",
      "incorrectAnswerCount": 1,
      "accuracyPercentage": 80
    },
    "listening": {
      "learningProfileId": "7001",
      "targetLanguage": "ja",
      "totalTopicCount": 7,
      "practicedTopicCount": 0,
      "completedSessionCount": 0,
      "answeredQuestionCount": 0,
      "correctAnswerCount": 0,
      "lastPracticedAt": null,
      "incorrectAnswerCount": 0,
      "accuracyPercentage": null
    },
    "reading": {
      "learningProfileId": "7001",
      "targetLanguage": "ja",
      "totalPassageCount": 10,
      "practicedPassageCount": 0,
      "completedSessionCount": 0,
      "answeredQuestionCount": 0,
      "correctAnswerCount": 0,
      "lastPracticedAt": null,
      "incorrectAnswerCount": 0,
      "accuracyPercentage": null
    }
  },
  "continueLearning": [{
    "kind": "Listening",
    "id": "910000000000001",
    "scopeId": "5001",
    "scopeCode": "numbers",
    "scopeName": "Số đếm",
    "questionCount": 10,
    "answeredCount": 3,
    "version": 4,
    "createdAt": "2026-12-11T08:50:00Z",
    "updatedAt": "2026-12-11T08:55:00Z",
    "unansweredCount": 7
  }],
  "hasMoreContinueLearning": false
}
```

### Ôn từ

`total/new/learning/reviewing` đếm các sense người dùng đã thêm vào bộ ôn và hiện còn khả dụng, không phải toàn bộ vocabulary seed. `due` gồm mọi card có NextReviewAt ≤ asOf, kể cả card New đến hạn ngay khi thêm. `nextFutureReviewAt` là mốc gần nhất > asOf hoặc null. Word ẩn/ngôn ngữ tắt không được tính vào hàng đợi khả dụng, theo API VocabularyLearning hiện có.

Nút “Ôn12 từ” mở flow từ vựng hiện có:

```http
GET /api/v1/learning-profiles/{profileId}/vocabulary-learning?dueOnly=true&pageSize=20
```

Hàng đợi tự xác định AsOf của lần mở đó và giữ mốc qua cursor theo contract riêng; count có thể thay đổi sau khi tải Today vì thời gian hoặc tab khác. Không tự tạo cursor từ Today.asOf hay gửi query AsOf không có trong contract hàng đợi.

### Tiến độ từng kỹ năng

- Bảng chữ: gộp số item của các writing system đã publish trong ngôn ngữ bật. Không phải số nét viết tay hoặc số lượt luyện.
- Ngữ pháp: đếm các point publish, theo GrammarPointProgress. Luyện xong một session không tự đổi trạng thái point nếu module gốc không làm việc đó.
- Hai phần trên có `notStarted = total − learning − completed`; completionPercentage = completed/total×100, round2, total0 thì0. Chưa học có LastStudiedAt null.
- Luyện chủ đề, nghe và đọc đoạn văn chỉ cộng lượt Completed đã được progress ghi nhận. InProgress/Abandoned không làm tăng answered/correct của summary. Accuracy = tổng đúng/tổng câu×100, round2; chưa có câu được tính thì null.
- Chủ đề đã bắt đầu rồi bị ẩn vẫn có thể nằm trong totalTopicCount/progress, đúng phạm vi summary của từng module. LearningTopics và Listening có thể có totalTopicCount khác nhau theo dữ liệu lịch sử của chúng.
- Đọc đoạn văn dùng totalPassageCount/practicedPassageCount theo ReadingPassageProgress. Các đoạn đã bắt đầu rồi bị ẩn giữ kết quả trong summary.
- Không gộp completionPercentage bảng chữ/ngữ pháp với accuracy luyện đọc/nghe thành một điểm chung. PracticedTopicCount không có nghĩa đã thành thạo chủ đề.

isLanguageEnabled=false làm số liệu live như vocabulary, bảng chữ và ngữ pháp trở về phạm vi khả dụng rỗng. Các thống kê chủ đề cũ và lượt snapshot đang làm vẫn có thể được giữ để xem/tiếp tục. FE vẫn render continueLearning theo response, thay vì khóa toàn màn hình.

Profile mới chưa học trả các bộ đếm0, thời gian null, continueLearning rỗng. Nếu đã có curriculum thì total/notStarted vẫn phản ánh nội dung đó. Profile ngôn ngữ chưa có catalog vẫn trả200 với isLanguageEnabled=false và các phần rỗng; Today không tự tạo catalog hoặc learning profile.

## 4. Bài đang làm và cách mở lại

Kind là enum Application, không có enum/bảng mới trong DB:

| kind | Scope | GET detail khi bấm tiếp tục |
| --- | --- | --- |
| WritingSystem | scopeId của bảng chữ, scopeCode như hiragana | `/api/v1/learning-profiles/{profileId}/practice-sessions/{id}` |
| Grammar | scopeId của grammar point hoặc null khi bài tổng hợp | `/api/v1/learning-profiles/{profileId}/grammar-practice/sessions/{id}` |
| LearningTopic | scopeId của topic | `/api/v1/learning-profiles/{profileId}/learning-topic-practice/sessions/{id}` |
| Listening | scopeId của topic | `/api/v1/learning-profiles/{profileId}/listening-practice/sessions/{id}` |
| Reading | scopeId của đoạn đọc, scopeCode là passageCode | `/api/v1/learning-profiles/{profileId}/reading-practice/sessions/{id}` |

- `id` là **session ID**, không phải scopeId. Dù ở hai module cùng topic thì session ID/kind khác nhau.
- Tất cả card đều InProgress trong snapshot đọc. Completed/Abandoned không được đưa vào danh sách.
- Sort toàn bộ theo UpdatedAt DESC → ID DESC → kind ASC làm tie-break cuối. kind thứ tự WritingSystem, Grammar, LearningTopic, Listening, Reading.
- answeredCount tính từ các child đã có AnsweredAt; không tải options/audio/đáp án lên Today. questionCount là số câu đã phát, unansweredCount = questionCount − answeredCount.
- scopeName của Reading dùng title snapshot của lượt. Các kind còn lại dùng locale profile hiện tại → en → NativeName, kể cả scope đã ẩn. Đây là nhãn hiện tại của scope; nội dung khi GET detail vẫn theo snapshot của lượt.
- Grammar tổng hợp có scopeId/scopeCode/scopeName null. FE có thể đặt nhãn “Ngữ pháp tổng hợp”.
- hasMoreContinueLearning là dấu hiệu preview còn bị cắt; không phải cursor. Muốn xem thêm, mở lịch sử của module tương ứng với status=InProgress theo tài liệu module.
- Bấm card luôn GET detail mới nhất rồi dùng version của detail khi POST answer/abandon. Version trong Today chỉ là thông tin preview; tab khác có thể đã hoàn thành lượt sau khi Today tải.

Lượt snapshot vẫn mở lại khi scope ẩn/language tắt; audio file của bài nghe cần còn trên storage. Practice bảng chữ là bài chọn cách đọc; canvas viết tay hiện chỉ có lượt nộp đã ghi nhận, không có InProgress để tiếp tục trong preview này.

## 5. Ghép FE

1. Lấy profile đang chọn theo LearningProfile flow hiện có rồi gọi một GET Today cho profile đó.
2. Render phần ôn từ, các card tiếp tục học và năm khu vực tiến độ từ cùng response. Dùng `profile.targetLanguage` cho nhãn/ngữ cảnh màn hình.
3. Khi bấm ôn từ, mở VocabularyLearning; khi bấm card, mở GET detail theo kind. Nếu detail đã terminal, hiển thị kết quả hoặc trạng thái hiện tại.
4. Sau review từ, trả lời/bỏ dở/hoàn thành bài hoặc cập nhật progress/preferences, invalidate Today của đúng profile. Refetch khi quay lại màn hình/focus để thấy thay đổi từ tab khác.
5. Cache/query key có profileId và continueLimit; đổi profile thì hủy request cũ và không gán response cũ cho profile mới. Logout xóa state cá nhân theo auth flow hiện có.

Ví dụ nối vào wrapper API đã có (base URL gồm /api/v1, tự attach Bearer và xử lý refresh/ProblemDetails):

```ts
type PracticeKind = 'WritingSystem' | 'Grammar' | 'LearningTopic' | 'Listening' | 'Reading';
interface ContinueCard {
  kind: PracticeKind;
  id: string;
  scopeId: string | null;
  scopeCode: string | null;
  scopeName: string | null;
  questionCount: number;
  answeredCount: number;
  unansweredCount: number;
  version: number;
  createdAt: string;
  updatedAt: string;
}
interface CatalogProgress {
  total: number; learning: number; completed: number; notStarted: number;
  lastStudiedAt: string | null; completionPercentage: number;
}
interface PracticeProgress {
  learningProfileId: string; targetLanguage: string;
  totalTopicCount: number; practicedTopicCount: number; completedSessionCount: number;
  answeredQuestionCount: number; correctAnswerCount: number; incorrectAnswerCount: number;
  accuracyPercentage: number | null; lastPracticedAt: string | null;
}
interface ReadingProgress {
  learningProfileId: string; targetLanguage: string;
  totalPassageCount: number; practicedPassageCount: number; completedSessionCount: number;
  answeredQuestionCount: number; correctAnswerCount: number; incorrectAnswerCount: number;
  accuracyPercentage: number | null; lastPracticedAt: string | null;
}
interface TodayOverview {
  profile: LearningProfile; // dùng type LearningProfile hiện có, các ID vẫn là string
  isLanguageEnabled: boolean;
  asOf: string;
  vocabularyReview: {
    learningProfileId: string; total: number; new: number; learning: number;
    reviewing: number; due: number; nextFutureReviewAt: string | null; asOf: string;
  };
  progress: {
    writingSystems: CatalogProgress; grammar: CatalogProgress;
    learningTopics: PracticeProgress; listening: PracticeProgress; reading: ReadingProgress;
  };
  continueLearning: ContinueCard[];
  hasMoreContinueLearning: boolean;
}
const getToday = (profileId: string, continueLimit = 5) => {
  const query = new URLSearchParams({ continueLimit: String(continueLimit) });
  return api.get<TodayOverview>(`/learning-profiles/${profileId}/today?${query}`);
};
const detailPath = (profileId: string, card: ContinueCard): string => {
  const prefix = `/learning-profiles/${profileId}`;
  switch (card.kind) {
    case 'WritingSystem': return `${prefix}/practice-sessions/${card.id}`;
    case 'Grammar': return `${prefix}/grammar-practice/sessions/${card.id}`;
    case 'LearningTopic': return `${prefix}/learning-topic-practice/sessions/${card.id}`;
    case 'Listening': return `${prefix}/listening-practice/sessions/${card.id}`;
    case 'Reading': return `${prefix}/reading-practice/sessions/${card.id}`;
  }
};
// GET detailPath(...) theo DTO của module, rồi mới cho trả lời bằng version mới nhất.
// Query key gợi ý: ['today', profileId, continueLimit].
```

FE chưa được sửa trong tác vụ backend này. `asOf` phục vụ mốc ôn từ và thông tin tải; hiển thị giờ theo locale người dùng. Các phần progress lũy kế không có day-boundary để FE tự diễn giải thành số đã học hôm nay.

## 6. Lỗi

| Status | Ý nghĩa / xử lý |
| --- | --- |
| 400 | continueLimit sai kiểu hoặc ngoài1–20; sửa query |
| 401 | Auth/refresh token flow hiện có |
| 404 | Profile không tồn tại/không thuộc user; tải lại danh sách/current profile |
| 429 | Chờ Retry-After trước refetch |

Error theo ProblemDetails có traceId. GET an toàn để refetch; không tạo idempotency key hay version body. Mỗi mutation vẫn dùng endpoint và concurrency protocol của module gốc.

## 7. Query, snapshot và kiến trúc

- Application/Today: query, handler và DTO; interface ITodayReadRepository trong Application/Common/Interfaces. Controller/contracts nằm ở Api; TodayReadRepository ở Infrastructure/Persistence/Repositories. Domain và EF model/schema giữ nguyên.
- Handler xác minh input, lấy user từ ICurrentUser và chụp clock một lần; không gọi nối tiếp nhiều handler/module API và không chạy nhiều lệnh đồng thời trên cùng DbContext.
- SQL1: lọc owner/profile rồi left-join các aggregate đã group về tối đa một row/profile. Không nhân chéo item vocabulary×bảng chữ×grammar; đếm/tổng hợp ở PostgreSQL, không tải histories về app để đếm. Trường hợp không có dữ liệu giữ lại profile và trả0/null.
- SQL2: mỗi nguồn InProgress lấy TOP(limit+1) trước UNION ALL, sau đó lấy TOP(limit+1) toàn bộ. AnsweredCount và nhãn locale chỉ project cho danh sách cuối, không tải child snapshots. Có row dư thì cắt một row và bật hasMoreContinueLearning.
- Mỗi branch lọc owner/profile/ngôn ngữ; query dùng các index profile/scope hiện có. Payload tối đa20 card, không dùng OFFSET hoặc query theo vòng lặp card.
- SQL3: lấy nextLesson bằng truy vấn tiến độ/edition trong SQL, ưu tiên phiên active rồi theo thứ tự curriculum.
- Ba câu đọc nằm trong một transaction RepeatableRead ngắn, không có ghi hay thời gian chờ tương tác người dùng. Profile/preferences, summary, resume và nextLesson cùng snapshot MVCC dù có request khác commit giữa các câu đọc.
- AsOf là clock cutoff cho due, không phải tham số truy vấn lịch sử DB tại một thời điểm quá khứ. Lần refetch sau sẽ thấy các commit mới.
- Transaction/read đều awaited tuần tự, không Task.WhenAll trên DbContext. Dùng AsNoTracking; GET không phát ID hay gọi AI/R2.

Budget SQL command (không tính BEGIN/COMMIT/rollback của driver):

| Request | SQL |
| --- | ---: |
| Thành công, kể cả profile chưa học/chưa có catalog | 3 |
| Profile thiếu/không thuộc user | 1 |
| Input/auth/rate-limit bị chặn | 0 |

Số SQL command không phải kết quả đo RPS/latency. Query resume còn phải lọc/sắp xếp các session trong scope bằng schema/index hiện tại; chưa có load test để khẳng định SLA. Không thêm cache hay index migration khi chưa có dữ liệu đo.

## 8. Kiểm thử

```bash
# Kiểm tra model không lệch snapshot, không cần DB:
dotnet run --project tests/Today.Tests

# Full integration: chỉ dùng DB trống/riêng, tên bắt buộc today_tests.
TODAY_TEST_DATABASE='Host=localhost;Port=55442;Database=today_tests;Username=today_test;Password=<test-password>' \
  dotnet run --project tests/Today.Tests
```

Test boot HTTP thật với auth giả, PostgreSQL thật và SQL interceptor; không dùng DB ứng dụng. Fixture gồm bốn dạng session, bài terminal, progress, từ đến hạn đúng boundary và profile Nhật/Đức/trống/catalog thiếu.

Kiểm tra đối chiếu các summary API gốc, thứ tự/limit global, quyền sở hữu, zero state, tên locale fallback, source ẩn/language tắt, no-store/rate-limit, query budget và resume link. So sánh fingerprint toàn bộ profile/selection/learning histories trước-sau các GET để xác minh không ghi dữ liệu. Test concurrency hoàn thành bài nghe bằng connection khác ngay giữa SQL1 và SQL2, xác minh response cũ nhất quán và request sau thấy cả progress/terminal state đã commit.

Các API tiếp tục học/ghi kết quả theo tài liệu: [từ vựng](vocabulary-learning-api.md), [bảng chữ](writing-system-practice-api.md), [ngữ pháp](grammar-practice-api.md), [chủ đề](learning-topic-practice-api.md), [nghe](listening-practice-api.md), [đọc đoạn văn](reading-practice-api.md).

Kết quả xác minh ngày 2026-12-11 trên PostgreSQL17 biệt lập:

- Today.Tests: 132 kiểm tra model/PostgreSQL/HTTP qua.
- ListeningPractice.Tests: 602 kiểm tra hồi quy Domain/EF/PostgreSQL/HTTP qua.
- Build toàn solution thành công, 0 lỗi; còn NU1900 do không truy cập được metadata audit NuGet trong môi trường kiểm thử.
- Không có migration mới; DB ứng dụng, R2 và code FE chưa bị thay đổi bởi tác vụ này. Chưa load test RPS/SLA.
