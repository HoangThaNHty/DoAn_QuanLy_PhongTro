QLPhongTro

Ứng dụng quản lý phòng trọ cho phép:

Tìm kiếm phòng trọ theo địa chỉ, quận/huyện, giá.

Xem bản đồ và tìm đường đi từ vị trí hiện tại đến phòng trọ.

Đăng phòng mới với hình ảnh, tọa độ trên bản đồ.

Quản lý người thuê, hóa đơn, phòng của chủ nhà.

Yêu cầu hệ thống

.NET 8 SDK
 hoặc cao hơn

SQL Server LocalDB / SQL Server 2019 trở lên

Visual Studio 2022 / VS Code

1. Cấu hình Database

Ứng dụng sử dụng Entity Framework Core với SQL Server.

Mở appsettings.json và kiểm tra connection string:

"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=QL_PHONGTRO;Trusted_Connection=True;MultipleActiveResultSets=true"
}


Nếu muốn đổi tên database, chỉ cần sửa "Database=QL_PHONGTRO" thành tên bạn muốn.

2. Khởi tạo Database

Ứng dụng sử dụng Code First Migration:

Mở Package Manager Console trong Visual Studio.

Chạy lệnh tạo migration lần đầu:

Add-Migration InitialCreate


Chạy lệnh tạo database và áp dụng migration:

Update-Database


EF Core sẽ tự động tạo các bảng theo model trong dự án.

3. Chạy ứng dụng

Mở project trong Visual Studio.

Chọn IIS Express hoặc QLPhongTro làm project khởi chạy.

Nhấn F5 để chạy.

Ứng dụng sẽ mở trên http://localhost:5000/
 (hoặc port mà IIS Express gán).

4. Sử dụng chức năng chính

Trang chủ: xem danh sách phòng trọ.

Tìm đường đi: nhập địa chỉ xuất phát, chọn phòng làm điểm đến → xem bản đồ + đường đi.

Đăng phòng mới: nhập thông tin phòng, chọn vị trí trên bản đồ bằng click → lưu tọa độ tự động.

Quản lý: đăng nhập với vai trò Landlord để quản lý phòng và người thuê.

5. Lưu ý

Bản đồ sử dụng Leaflet + OpenStreetMap, cần kết nối Internet để hiển thị.

Tọa độ Latitude/Longitude được lưu trong database khi đăng phòng.

Khi thay đổi model (thêm/cập nhật property), chạy lại:

Add-Migration <TênMigration>
Update-Database

6. Phát triển thêm

Thêm tính năng lọc phòng theo bán kính trên bản đồ.

Cải thiện UI mobile.

Thêm xác thực Google Maps API để hỗ trợ geocoding tốt hơn.