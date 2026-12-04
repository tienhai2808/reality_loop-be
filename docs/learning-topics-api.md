# Chủ đề học cơ bản và Số đếm

Module LearningTopics tổ chức kiến thức thường dùng thành chủ đề theo từng ngôn ngữ.
Xem [bộ seed đầy đủ và lệnh BE](seed-completion.md) cho bảy chủ đề mỗi ngôn ngữ và audio hiện tại.

Chủ đề `numbers` cho `ja` và `de` gồm giới thiệu, sáu nhóm quy tắc,
bảng tra 58 giá trị và bài tự luyện chọn cách đọc.

Hiện đã có thêm `calendar` và `clock-time` cho cả hai ngôn ngữ. Phạm vi, seed và luồng FE
nằm trong [time-and-calendar-content.md](time-and-calendar-content.md). Các endpoint bên dưới
dùng chung topicCode từ discovery.

Mỗi bảng số có đầy đủ 0–25, các chục 30–90, số 99, 100/101/110, các trăm 200–900,
các nghìn 1000–9000 và 10000/100000/1000000/100000000.
Các quy tắc giải thích cách ghép những giá trị còn lại. Đây là bảng mẫu và các số nền tảng.

Các nhóm quy tắc đi theo thứ tự số cơ bản, 11–19 hoặc 13–19, hàng chục, hàng trăm,
hàng nghìn và số lớn. Nội dung Nhật có các dạng 4/7/9, biến âm của 300/600/800,
3000/8000 và đơn vị 万/億. Nội dung Đức có 16/17, 30/60/70, đơn vị đứng trước
hàng chục, ein/eins, hundert/tausend và Million/Millionen.

Nội dung được biên soạn cho ứng dụng sau khi đối chiếu tài liệu của các đơn vị xuất bản.
Tham khảo [Irodori của Japan Foundation](https://www.irodori.jpf.go.jp/assets/data/wordlist_X.pdf),
[từ vựng Marugoto](https://marugoto.jpf.go.jp/assets/docs/download/starter_a/MarugotoStarterWordbook_EN.pdf),
[Goethe A1](https://www.goethe.de/pro/relaunch/prf/es/A1_SD1_Wortliste_02.pdf)
và [ngữ pháp Lagune của Hueber](https://legacy.hueber.de/media/36/Lagune_Grammatik_V01.pdf).
Cần vòng thẩm định nội dung của giáo viên trước khi gắn nhãn đã được thẩm định chuyên môn.

## Model và DB

Bốn entity mới nằm trong `Domain/LearningTopics`. Chúng dùng Snowflake ID do caller cung cấp,
factory kiểm soát input, UTC DateTimeOffset, version bắt đầu 1, timestamp và CHECK theo convention.
Các liên kết item/rule được tạo bất biến. Topic và translation có Update kiểm tra timestamp/overflow.

| Bảng | Field chính | Chức năng |
| --- | --- | --- |
| `learning_topics` | id, language_id, code, native_name, is_published, sort_order | Chủ đề thuộc một ngôn ngữ |
| `learning_topic_translations` | id, learning_topic_id, locale, name, introduction | Tên và giới thiệu theo locale |
| `learning_topic_items` | id, learning_topic_id, vocabulary_entry_id, display_text, accepted_answers, sort_order | Bảng tra và cách đọc thay thế |
| `learning_topic_rules` | id, learning_topic_id, pronunciation_rule_id, sort_order | Các quy tắc theo thứ tự học |

Cả bốn bảng có version, created_at và updated_at. Version là concurrency token,
ID dùng ValueGeneratedNever. Các FK tới nguồn vocabulary/rule/language dùng RESTRICT,
FK tới topic dùng CASCADE. Factory kiểm tra item/rule thuộc cùng language với topic.
Repository cũng đối chiếu language của nguồn khi đọc. FK kiểm tra tồn tại, các ràng buộc
language giữa nhiều bảng được Domain và repository bảo vệ.

Unique gồm `(language_id, code)`, `(topic_id, locale)`, `(topic_id, vocabulary_entry_id)`,
`(topic_id, display_text)` và `(topic_id, pronunciation_rule_id)`, với topic_id ở đây là cột learning_topic_id.
Các index `(learning_topic_id, sort_order, id)` hỗ trợ cursor bảng tra và thứ tự quy tắc.
Index source FK hỗ trợ kiểm tra xóa nguồn. Các index prefix đã phủ topic được tận dụng.

`accepted_answers` là varchar(200)[] gồm tối đa bốn biến thể. Domain trim/NFC, kiểm tra blank,
NUL, độ dài và trùng sau chuẩn hóa. DB kiểm tra shape, null, text và trùng không phân biệt hoa thường.
Cách đọc chính lấy từ VocabularyEntry.Reading, fallback Term cho ngôn ngữ viết theo chữ cái như Đức.
Các biến thể được liệt kê rõ trong bảng tra và feedback. Chấm so sánh NFC/trim, bỏ qua khác biệt hoa thường.

28 từ số đã có được tái sử dụng theo ID. Đợt này thêm 88 entry, 88 sense và 176 bản dịch nghĩa,
12 PronunciationRule và 24 bản dịch quy tắc. Tổng vocabulary sau đợt Số đếm là 488 entry, 490 sense,
980 bản dịch nghĩa, cùng 36 quy tắc phát âm/cách đọc. Tổng sau đợt Thời gian và lịch
là 770 entry, 772 sense, 1544 bản dịch nghĩa và 60 quy tắc. Sau đợt hoàn thiện ngày 2026-12-03,
tổng là 1300 entry, 1302 sense, 2604 bản dịch nghĩa và 108 quy tắc.
Các mô tả/ví dụ ghép số nằm trong Explanation của rule. AudioUrl lấy từ entry và được gắn bởi initializer R2. Bundle hiện có mapping audio
cho tất cả entry; chỉ chạy migration sẽ chưa gắn URL.

Seed dùng allocation generator 1023, millisecond +6/+7, base Nhật `1563703640093356032`
và Đức `1563703640097550336`. Các key và ID cố định trong NumberSeedData từng ngôn ngữ.
Timestamp phát hành là `2026-12-02T00:00:00Z`.

## API và luồng FE

Prefix chung là `/api/v1/languages/{languageCode}/learning-topics`.
Các endpoint yêu cầu Bearer JWT, dùng CORS/ProblemDetails/no-store và rate limit learning-content hiện có.
FE giữ ID dạng string. Locale chuẩn hóa language tag, mặc định en, ưu tiên bản dịch yêu cầu
rồi en và tên gốc khi thiếu bản dịch.

| Method | Đường dẫn sau prefix | Mục đích |
| --- | --- | --- |
| GET | `?locale=vi` | Danh sách chủ đề đã xuất bản |
| GET | `/numbers?locale=vi` | Giới thiệu và sáu quy tắc được bản địa hóa |
| GET | `/numbers/items?pageSize=50&after=...` | Bảng tra, mỗi trang 1–100 mục |
| POST | `/numbers/practice` | Phát 5–10 câu tự luyện |
| POST | `/numbers/practice/check` | Chấm toàn bộ 5–10 đáp án, trả kết quả và cách đọc |

FE dùng `code` từ discovery để ghép URL. `numbers` là dữ liệu seed của đợt đầu.
`calendar` và `clock-time` cũng được discovery trả về.
Handler và repository dùng code/language từ request theo convention catalog.

GET detail trả `{topic, introduction, rules}`. Topic có id, languageCode, code, name,
translationLocale, isTranslationFallback, sortOrder và version. Mỗi rule có id, code, name,
explanation, usageNote, translationLocale, isTranslationFallback, sortOrder và version.
FE render explanation/usageNote dưới dạng text.

GET items trả `{items, nextCursor}`. Mỗi item có các field sau.

```ts
interface LearningTopicItem {
  id: string;
  vocabularyEntryId: string;
  displayText: string;
  term: string;
  reading: string;
  audioUrl: string | null;
  alternativeReadings: string[];
  sortOrder: number;
  version: number;
  vocabularyVersion: number;
}
```

FE hiển thị số ở displayText, từ/cách viết ở term, cách đọc ở reading và các biến thể.
Nhật dùng kana cho reading. Đức dùng cách viết của từ số, kết hợp các giải thích cách đọc
và tài liệu phát âm hiện có. Cần tải tiếp đến khi nextCursor null vì bảng có 58 mục,
vượt pageSize mặc định 50. Thứ tự cursor là sortOrder tăng dần, rồi ID tăng dần.
Cursor được encode bằng URLSearchParams khi gửi lại.

POST practice nhận `{"questionCount":5}`, mặc định 5, tối đa 10. Response có items gồm
itemId, displayText, options, version và vocabularyVersion. Mỗi câu có 2–4 lựa chọn,
thường là 4 với bộ seed hiện tại. Các lựa chọn được xáo và kiểm tra để chỉ có một lựa chọn được chấp nhận.
FE dùng nhãn “Chọn cách đọc của số” và gửi nguyên text lựa chọn được chọn.

```json
{
  "answers": [
    {"itemId":"<id-cau-1>","answer":"<text-da-chon>","version":1,"vocabularyVersion":1},
    {"itemId":"<id-cau-2>","answer":"<text-da-chon>","version":1,"vocabularyVersion":1},
    {"itemId":"<id-cau-3>","answer":"<text-da-chon>","version":1,"vocabularyVersion":1},
    {"itemId":"<id-cau-4>","answer":"<text-da-chon>","version":1,"vocabularyVersion":1},
    {"itemId":"<id-cau-5>","answer":"<text-da-chon>","version":1,"vocabularyVersion":1}
  ]
}
```

POST check nhận từng ID một lần và so sánh đáp án với nguồn trong DB.
Response có questionCount, correctCount, accuracyPercentage và items. Mỗi kết quả câu có
itemId, displayText, submittedAnswer, isCorrect, expectedAnswer, alternativeReadings và term.
Server tính điểm trên số câu đã nộp và làm tròn phần trăm hai chữ số.

Bài luyện này là tự kiểm tra theo từng lần gửi. Server xác nhận ID thuộc đúng chủ đề đã xuất bản
và revision còn hiện tại. Kết quả trả trực tiếp cho FE, FE giữ lựa chọn trong state màn hình.
Nếu reload, người dùng có thể phát bài mới. Việc theo dõi lịch sử phiên và tiến độ học cá nhân
hiện được cung cấp ở các module tương ứng đã có của ứng dụng.

FE có thể dựng luồng theo thứ tự như sau.

1. Từ targetLanguage của LearningProfile, gọi discovery và hiển thị chủ đề Số đếm.
2. Gọi detail với locale=vi, hiển thị giới thiệu và quy tắc.
3. Gọi items và tải hết cursor để dựng bảng tra.
4. Khi bấm luyện, POST practice, lưu DTO và đáp án chọn trong state.
5. Khi nộp, gửi các itemId/text/version/vocabularyVersion tới POST check, render điểm và feedback.
6. Khi nhận 409, tải lại nội dung và phát bài mới vì revision nguồn đã thay đổi.

Ví dụ TypeScript dùng HTTP client đã gắn Bearer token và luồng refresh hiện có.
Ở đây api.get/post trả response body kiểu T.

```ts
interface TopicQuestion {
  itemId: string;
  displayText: string;
  options: string[];
  version: number;
  vocabularyVersion: number;
}

interface TopicAnswerResult {
  itemId: string;
  displayText: string;
  submittedAnswer: string;
  isCorrect: boolean;
  expectedAnswer: string;
  alternativeReadings: string[];
  term: string;
}

const topicPath = (language: string, code: string) =>
  `/api/v1/languages/${encodeURIComponent(language)}/learning-topics/${encodeURIComponent(code)}`;

const startPractice = (language: string, code: string) =>
  api.post<{ items: TopicQuestion[] }>(`${topicPath(language, code)}/practice`, { questionCount: 5 });

const checkPractice = (
  language: string,
  code: string,
  choices: Array<{ question: TopicQuestion; selectedText: string }>,
) => api.post<{
  items: TopicAnswerResult[];
  questionCount: number;
  correctCount: number;
  accuracyPercentage: number;
}>(`${topicPath(language, code)}/practice/check`, {
  answers: choices.map(({ question, selectedText }) => ({
    itemId: question.itemId,
    answer: selectedText,
    version: question.version,
    vocabularyVersion: question.vocabularyVersion,
  })),
});
```

## Tính nhất quán và query budget

Read và chấm dùng AsNoTracking, chỉ lấy những nguồn đã xuất bản trong language đang bật.
Sample dùng ORDER BY random() và LIMIT ở PostgreSQL. Với 58 mục mỗi chủ đề, tập lấy mẫu nhỏ.
Thời gian lấy mẫu tăng theo số mục đủ điều kiện khi catalog lớn lên.

Check lấy 5–10 ID trong một query, từ chối ID trùng, ID ngoài chủ đề và revision cũ.
Mỗi query đọc dùng snapshot của statement PostgreSQL. Các endpoint này thực hiện đọc/chấm,
được bảo vệ bởi transaction đọc tự động của mỗi statement.

| Luồng | Lệnh dữ liệu của feature |
| --- | --- |
| Discovery có kết quả | 1 |
| Discovery rỗng | 2 để phân biệt language thiếu/ẩn |
| Detail | 1 |
| Items có kết quả | 1 |
| Items rỗng | 2 để phân biệt topic thiếu/ẩn |
| Phát bài có đủ câu | 1 |
| Chấm bài | 1 |
| Payload sai | 0 |

Status gồm 400 khi payload/cursor/số câu sai hoặc thiếu lựa chọn khả dụng, 401 khi chưa xác thực,
404 khi nguồn thiếu/ẩn hoặc ID sai phạm vi, 409 khi revision thay đổi, 413 khi body vượt 8 KiB,
429 khi vượt rate limit. Body POST dùng strict unmapped-member validation theo convention API.

## Migration và kiểm thử

Migration `20261202113624_AddNumberLearningTopics` tạo bốn bảng cùng FK/index/CHECK,
thêm dữ liệu chủ đề và những entry/rule còn thiếu. Những entry/rule đã phát hành được giữ nguyên.
Down xóa các liên kết chủ đề trước khi xóa phần seed mới. FK từ vocabulary learning bảo vệ các
nghĩa đã được người học sử dụng. Khi Down của migration này bị chặn, transaction hoàn tác
những thay đổi của migration này. Nếu rollback qua nhiều migration, các bước Down trước đó
có thể đã commit trước khi một migration cũ hơn bị chặn.

```bash
dotnet ef database update --project src/Infrastructure --startup-project src/Api
dotnet run --project src/Api
```

Console runner LearningTopics.Tests chạy Domain độc lập. Đặt LEARNING_TOPICS_TEST_DATABASE tới
DB trống biệt lập tên learning_topics_tests để chạy EF/PostgreSQL/HTTP thật.

```bash
dotnet build RealityLoop.slnx -m:1 -p:UseSharedCompilation=false
dotnet tests/LearningTopics.Tests/bin/Debug/net10.0/LearningTopics.Tests.dll
```

Các kiểm tra bao gồm validation/Unicode/aliases, seed liên kết và ID, dữ liệu cũ, Up/Down,
rollback có vocabulary learning tham chiếu, cursor, locale fallback, grading đúng/sai/biến thể,
revision, publication, auth, rate limit, payload size và query budget.

Kết quả xác minh ngày 2026-12-02 trên PostgreSQL 17 biệt lập.

- LearningTopics.Tests vượt qua 365 kiểm tra Domain/EF/PostgreSQL/HTTP.
- Hồi quy Vocabulary.Tests vượt qua 382 kiểm tra.
- Hồi quy Grammar.Tests vượt qua 8357 kiểm tra.
- Build toàn solution thành công, không có lỗi. Còn cảnh báo NU1900 do không truy cập được
  nguồn kiểm tra lỗ hổng NuGet và CS8604 có sẵn trong OAuthLoginService.

Migration đã được kiểm tra Up/Down trên DB test. Chưa chạy update trên DB của ứng dụng.
