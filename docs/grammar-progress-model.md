# Tiến độ học ngữ pháp

## Phạm vi

`GrammarPointProgress` lưu tiến độ học từng điểm ngữ pháp theo `LearningProfile`.
Entity và enum nằm trong `Domain/LearningProgress`, cùng feature với tiến độ bảng chữ.
EF configuration, DbSet, migration và kiểm thử được bổ sung theo cấu trúc hiện có.

Application và API đã được bổ sung. Payload, logic HTTP và luồng ghép frontend được mô tả
trong [tài liệu API tiến độ ngữ pháp](grammar-progress-api.md).

Một profile có tối đa một bản ghi cho mỗi điểm ngữ pháp.
Chưa bắt đầu được biểu diễn bằng việc chưa có bản ghi.
`GrammarPointProgressStatus` gồm `Learning` và `Completed`, persist tên thành chuỗi.
`Completed` ghi nhận người học xác nhận đã học điểm ngữ pháp.
Kết quả làm bài được quản lý bởi các session/item của module luyện ngữ pháp hiện có.

## Entity và hành vi

Entity kế thừa `Domain.Common.Entity`, constructor private và các field được thay đổi
qua factory/method của Domain. ID do caller cấp qua hệ thống Snowflake hiện có.
Domain nhận `DateTimeOffset now` và chuẩn hóa UTC.

```csharp
var progress = GrammarPointProgress.Create(id, profile, grammarPoint, language, now);
progress.RecordStudy(now);
progress.MarkCompleted(now);
progress.RestartLearning(now);
```

`Create` xác nhận ID dương, các input bắt buộc, point thuộc language và target language
của profile khớp language đó. Point phải được xuất bản và language đang bật.
Factory tạo trạng thái `Learning`, Version 1, ba mốc CreatedAt/UpdatedAt/LastStudiedAt bằng nhau.
Quy tắc này áp dụng cho mọi ngôn ngữ trong catalog, gồm cả những point đang có nội dung lý thuyết
và được học trước khi bộ câu hỏi luyện tập được bổ sung.

| Hành vi | Thay đổi |
| --- | --- |
| `RecordStudy` | Cập nhật LastStudiedAt/UpdatedAt và tăng Version, giữ trạng thái cùng CompletedAt hiện tại |
| `MarkCompleted` | Chuyển Completed, đặt CompletedAt/LastStudiedAt/UpdatedAt, tăng Version |
| `RestartLearning` | Chuyển Learning, xóa CompletedAt, đặt LastStudiedAt/UpdatedAt, tăng Version |

RecordStudy cùng timestamp hiện tại, MarkCompleted khi đã Completed và RestartLearning khi
đang Learning là no-op, giữ version và timestamp. Mọi hành vi đều kiểm tra thời gian đi lùi
trước khi xử lý no-op. Học lại rồi hoàn thành tiếp sẽ ghi CompletedAt của lần hoàn thành mới.
CreatedAt giữ thời điểm bắt đầu đầu tiên của bản ghi xuyên suốt các lần học lại.

Mọi tăng version dùng `FoundationContentValidation.Next` và được kiểm tra overflow trước
khi thay đổi state. Input thời gian sai hoặc overflow giữ nguyên toàn bộ entity.

## Bảng `grammar_point_progress`

| Field / column | Kiểu DB | Vai trò |
| --- | --- | --- |
| `Id` / `id` | bigint PK | Snowflake ID, `ValueGeneratedNever` |
| `LearningProfileId` / `learning_profile_id` | bigint NOT NULL | Profile sở hữu tiến độ, cố định sau tạo |
| `GrammarPointId` / `grammar_point_id` | bigint NOT NULL | Điểm ngữ pháp đang học, cố định sau tạo |
| `Status` / `status` | varchar(32) NOT NULL | Learning hoặc Completed, default Learning |
| `LastStudiedAt` / `last_studied_at` | timestamptz NOT NULL | Thời điểm học/chuyển trạng thái gần nhất |
| `CompletedAt` / `completed_at` | timestamptz nullable | Thời điểm hoàn thành trong chu kỳ học hiện tại |
| `Version` / `version` | bigint NOT NULL | Bắt đầu 1, concurrency token do ứng dụng quản lý |
| `CreatedAt` / `created_at` | timestamptz NOT NULL | Thời điểm bắt đầu học đầu tiên, default DB `now()` |
| `UpdatedAt` / `updated_at` | timestamptz NOT NULL | Lần thay đổi tiến độ gần nhất |

Các constraint bảo vệ dữ liệu như sau.

- PK `id`, CHECK ba ID dương và `version > 0`.
- FK `learning_profile_id → learning_profiles(id) ON DELETE CASCADE`.
- FK `grammar_point_id → grammar_points(id) ON DELETE RESTRICT`.
- UNIQUE index `(learning_profile_id, grammar_point_id)` bảo vệ cặp và phủ prefix truy vấn theo profile.
- Index `grammar_point_id` hỗ trợ kiểm tra FK khi xóa catalog.
- CHECK status thuộc `Learning`, `Completed`.
- CHECK `updated_at >= created_at`.
- CHECK `created_at <= last_studied_at <= updated_at`.
- CHECK Learning có CompletedAt null, Completed có CompletedAt khác null.
- CHECK CompletedAt khi có giá trị phải nằm giữa CreatedAt và LastStudiedAt.

Xóa user/profile cascade tiến độ cá nhân tương ứng. Point có tiến độ được bảo vệ khỏi xóa cứng,
có thể dùng `IsPublished` để điều chỉnh việc hiển thị và học mới.

DB kiểm tra FK tồn tại, unique và invariant từng dòng. Quan hệ target language giữa profile
và point được factory kiểm tra qua ancestry. Application khi triển khai writer cần đọc
context thuộc user và kiểm tra lại owner/target language/publication khi ghi theo convention hiện có.

## Version và persistence

`Version` là optimistic concurrency token. EF có điều kiện version gốc khi UPDATE,
writer có snapshot cũ nhận `DbUpdateConcurrencyException`. UNIQUE xử lý tranh chấp tạo cùng cặp
profile/point. Những kiểm tra này được xác minh bằng hai DbContext độc lập trên PostgreSQL thật.

Thao tác tiến độ cập nhật một dòng, có thể ghi bằng một `SaveChanges` hoặc conditional UPDATE
theo owner/id/version. Nếu một use case bổ sung nhiều lần ghi liên quan, transaction cần bao trọn
các thay đổi đó. Writer dùng SQL/ExecuteUpdate cần tự áp dụng điều kiện concurrency tương đương.

Các thống kê đúng/sai và lượt luyện được đọc từ dữ liệu luyện tập hiện có.
Model tiến độ giữ các field phục vụ trạng thái học cá nhân.

## Migration và triển khai

Migration `20261117065515_AddGrammarPointProgress` tạo một bảng và hai index.
Bảng cá nhân bắt đầu rỗng. `Up` chỉ tác động schema mới này.
`Down` xóa bảng cùng các bản ghi tiến độ ngữ pháp của nó.

Áp migration bằng connection string của môi trường triển khai.

```bash
dotnet ef database update --project src/Infrastructure --startup-project src/Api
```

## Kiểm thử

Console runner `tests/GrammarProgress.Tests` theo cách tổ chức test của dự án.

```bash
dotnet build RealityLoop.slnx -m:1 -p:UseSharedCompilation=false
dotnet tests/GrammarProgress.Tests/bin/Debug/net10.0/GrammarProgress.Tests.dll
```

Domain checks chạy độc lập. Để chạy thêm EF/PostgreSQL, đặt `GRAMMAR_PROGRESS_TEST_DATABASE`
thành connection string tới DB trống, biệt lập, tên `grammar_progress_tests`, rồi chạy cùng DLL.
Runner xác nhận tên DB và trạng thái trống trước khi áp migration.

Kiểm thử bao gồm creation, quan hệ ngôn ngữ, publication, UTC, study/completion/restart,
no-op, backdating và overflow, metadata EF, enum strings, CHECK/FK/UNIQUE,
concurrent create/update, cascade/restrict, nâng cấp khi đã có user/profile và lịch sử luyện,
Down/Up và khả năng lặp migration.

Bước model/DB đạt 87 kiểm tra, gồm 42 Domain và 45 EF/PostgreSQL.
Hai suite hồi quy đạt thêm 313 kiểm tra luyện ngữ pháp và 309 kiểm tra tiến độ bảng chữ.
Build toàn solution thành công. Lần biên dịch Application có cảnh báo nullable CS8604 có sẵn
tại `OAuthLoginService`. Kiểm thử DB chạy trên PostgreSQL 17 trong container biệt lập.

Bước API mở rộng runner lên 384 kiểm tra Domain/EF/PostgreSQL/HTTP.
Chi tiết endpoint, query budget và tích hợp FE nằm trong [tài liệu API](grammar-progress-api.md).
