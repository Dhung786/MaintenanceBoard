# MaintenanceBoard — Đề kiểm tra thực hành số 10

Ứng dụng C#/.NET 8 quản lý yêu cầu sửa chữa bằng RESTful API và SignalR. Dữ liệu lưu trong bộ nhớ, không sử dụng cơ sở dữ liệu.

## Thành phần
- `MaintenanceBoard.Api`: ASP.NET Core Minimal API + SignalR Hub.
- `MaintenanceBoard.Client`: Console Client dùng SignalR và HttpClient.
- `docker-compose.yml`: chạy API và client bằng Docker.

## REST API
| Method | Endpoint | Kết quả |
|---|---|---|
| GET | `/api/repairs` | Danh sách yêu cầu |
| GET | `/api/repairs/{id}` | Chi tiết hoặc 404 |
| POST | `/api/repairs` | Tạo mới, 201; Title không hợp lệ trả 400 |
| DELETE | `/api/repairs/{id}` | Xóa, 204 hoặc 404 |

POST body:
```json
{ "title": "Sửa máy in tầng 2" }
```

SignalR Hub: `/hubs/repairs`
- `RepairCreated`: gửi đối tượng vừa tạo.
- `RepairDeleted`: gửi `{ "id": 1 }` sau khi xóa thành công.

## Chạy không dùng Docker
Yêu cầu .NET 8 SDK.

Terminal 1 — API:
```bash
dotnet run --project MaintenanceBoard.Api --urls http://localhost:5000
```

Terminal 2 — Client:
```bash
dotnet run --project MaintenanceBoard.Client
```

## Chạy bằng Docker
Yêu cầu Docker Desktop đang chạy.

Build image:
```bash
docker compose build
```

Khởi động API:
```bash
docker compose up -d api
```

Kiểm tra API tại `http://localhost:5000/api/repairs`. Lần đầu sẽ trả về `[]`.

Chạy Console Client tương tác:
```bash
docker compose run --rm client
```

Trong client:
- Nhập nội dung bất kỳ để tạo yêu cầu.
- Nhập `/delete 1` để xóa yêu cầu có ID 1.
- Nhập `/exit` để thoát.

Dừng hệ thống:
```bash
docker compose down
```

## Lưu ý
- Dữ liệu nằm trong RAM; khởi động lại API sẽ làm mất danh sách.
- Client nhận sự kiện SignalR trực tiếp, không polling.
- Làm việc trên nhánh `develop`; chỉ đưa sang `main` sau khi kiểm tra.
