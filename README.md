# MaintenanceBoard — Đề 10

Dự án thực hành RESTful API và SignalR.

## Nhánh Git
- `main`: phiên bản ổn định, chỉ cập nhật sau khi kiểm tra.
- `develop`: nhánh phát triển chính, dùng cho việc code và thử nghiệm.

## Công nghệ dự kiến
- .NET 8
- ASP.NET Core Minimal API
- SignalR
- Console Client
- Docker / Docker Compose

## Chức năng
- Quản lý danh sách yêu cầu sửa chữa trong bộ nhớ.
- REST API: GET danh sách, GET theo ID, POST tạo mới, DELETE.
- SignalR phát sự kiện `RepairCreated` và `RepairDeleted`.
- Console Client nhận sự kiện trực tiếp và gửi yêu cầu qua HTTP.

> Dữ liệu lưu trong bộ nhớ (in-memory), không sử dụng cơ sở dữ liệu.
