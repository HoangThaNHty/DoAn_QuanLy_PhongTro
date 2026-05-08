# 🏠 Hệ thống Quản lý Phòng trọ

[![.NET](https://img.shields.io/badge/.NET-8.0-purple?style=flat-square&logo=.net)](https://dotnet.microsoft.com/)
[![EF Core](https://img.shields.io/badge/Entity%20Framework-8.0-blue?style=flat-square&logo=sql)](https://learn.microsoft.com/en-us/ef/)
[![License](https://img.shields.io/badge/License-MIT-green?style=flat-square)](LICENSE)

Ứng dụng Web quản lý phòng trọ cho phép tìm kiếm, đăng tin, quản lý hợp đồng thuê và thanh toán trực tuyến.

## Tính năng

- Tìm kiếm phòng trọ theo địa chỉ, quận/huyện, giá
- Xem bản đồ và tìm đường đi từ vị trí hiện tại đến phòng trọ
- Đăng phòng mới với hình ảnh, tọa độ GPS
- Quản lý người thuê, hóa đơn, phòng của chủ nhà
- Thông báo real-time (SignalR)
- Dashboard thống kê & phân tích

## Kiến trúc hệ thống

```
┌─────────────────────────────────────────────────────────────┐
│                      Client (Browser)                        │
│                    Razor Pages + HTML5                        │
└─────────────────────────┬───────────────────────────────────┘
                          │
┌─────────────────────────▼───────────────────────────────────┐
│                     Backend (ASP.NET Core 8)                 │
├─────────────────────────────────────────────────────────────┤
│  Controllers          │  Services Layer                     │
│  ├── Account           │  ├── RoomService                    │
│  ├── Home              │  ├── PaymentService                │
│  ├── Room              │  ├── NotificationService           │
│  ├── Rental            │  ├── AnalyticsService             │
│  ├── Manager           │  ├── MapService                   │
│  └── Api/              │  └── RecommendationService        │
├─────────────────────────────────────────────────────────────┤
│  Hubs (SignalR)        │  Data Layer                         │
│  ├── ChatHub           │  ├── EF Core DbContext             │
│  └── NotificationHub   │  └── Entities (16 bảng)            │
└─────────────────────────┬───────────────────────────────────┘
                          │
┌─────────────────────────▼───────────────────────────────────┐
│                   Infrastructure                              │
│            SQL Server │ Redis │ Elasticsearch                 │
└─────────────────────────────────────────────────────────────┘
```

## Cấu trúc dự án

```
DoAn_QuanLy_PhongTro/
├── Controllers/              # MVC Controllers & API
│   ├── AccountController.cs
│   ├── HomeController.cs
│   ├── RoomController.cs
│   ├── RentalController.cs
│   ├── ManagerController.cs
│   ├── Admin/
│   └── Api/
├── Models/
│   ├── Entities/             # 16 Entity classes (Room, User, Contract, Invoice...)
│   ├── DTOs/
│   └── ViewModels/
├── Services/
│   ├── Interfaces/           # Service contracts
│   └── Implementations/      # Business logic
├── Data/
│   └── ApplicationDbContext.cs
├── Hubs/                     # SignalR real-time
│   ├── ChatHub.cs
│   └── NotificationHub.cs
├── Helpers/                  # JwtHelper, FileHelper, DistanceHelper
├── Validators/               # FluentValidation
├── Filters/                  # Exception filter, Model validation
├── Areas/Admin/              # Admin dashboard
├── Migrations/               # EF Core migrations
└── docker-compose.yml        # Docker deployment
```

## Công nghệ sử dụng

- **Backend:** ASP.NET Core 8, Entity Framework Core
- **Database:** SQL Server
- **Frontend:** Razor Pages, Leaflet.js, OpenStreetMap
- **Real-time:** SignalR
- **Auth:** JWT Bearer Token
- **Validation:** FluentValidation
- **Deployment:** Docker, Docker Compose

## Yêu cầu hệ thống

- .NET 8 SDK hoặc cao hơn
- SQL Server LocalDB / SQL Server 2019 trở lên
- Visual Studio 2022 / VS Code

## Cài đặt

### 1. Cấu hình Database

Ứng dụng sử dụng Entity Framework Core với SQL Server.

Mở `appsettings.json` và kiểm tra connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=QL_PHONGTRO;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

### 2. Khởi tạo Database

Ứng dụng sử dụng Code First Migration.

Mở Package Manager Console trong Visual Studio.

Chạy lệnh tạo migration lần đầu:

```powershell
Add-Migration InitialCreate
```

Chạy lệnh tạo database và áp dụng migration:

```powershell
Update-Database
```

EF Core sẽ tự động tạo các bảng theo model trong dự án.

### 3. Chạy ứng dụng

Mở project trong Visual Studio.

Chọn IIS Express hoặc QLPhongTro làm project khởi chạy.

Nhấn **F5** để chạy.

Ứng dụng sẽ mở trên `http://localhost:5000/` (hoặc port mà IIS Express gán).

## Sử dụng chức năng chính

| Chức năng | Mô tả |
|---|---|
| Trang chủ | Xem danh sách phòng trọ |
| Tìm đường | Nhập địa chỉ xuất phát, chọn phòng → xem bản đồ + đường đi |
| Đăng phòng mới | Nhập thông tin phòng, chọn vị trí trên bản đồ bằng click → lưu tọa độ tự động |
| Quản lý | Đăng nhập với vai trò Landlord để quản lý phòng và người thuê |

## Docker Deployment

```bash
docker-compose up -d
```

Các services được deploy:
- App: `http://localhost:8080`
- Adminer (DB): `http://localhost:8082`
- Kibana (Logs): `http://localhost:5601`
- Portainer: `http://localhost:9000`

## Lưu ý

- Bản đồ sử dụng Leaflet + OpenStreetMap, cần kết nối Internet để hiển thị
- Tọa độ Latitude/Longitude được lưu trong database khi đăng phòng

Khi thay đổi model (thêm/cập nhật property), chạy lại:

```powershell
Add-Migration <TênMigration>
Update-Database
```

## License

[MIT License](LICENSE)