------------------------------------------------------------
-- TẠO DATABASE


------------------------------------------------------------
-- PHẦN 1: TẠO BẢNG (KHÔNG CÓ KHÓA NGOẠI)
------------------------------------------------------------

-- 1. BẢNG Identity (Lưu ý: Bảng này thường do EF Core tự sinh)
-- Nếu bạn chạy script này trên DB mới tinh chưa chạy Code First, 
-- lệnh tạo khóa ngoại bên dưới sẽ lỗi vì chưa có bảng AspNetUsers.

-- 2. Rooms
CREATE TABLE Rooms (
    RoomID INT PRIMARY KEY IDENTITY(1,1),
    OwnerId NVARCHAR(450) NOT NULL,        
    Title NVARCHAR(200) NOT NULL,
    Address NVARCHAR(250) NOT NULL,
    DistrictName NVARCHAR(100),
    Area DECIMAL(18,2),
    BasePrice DECIMAL(18,2) NOT NULL,
    Description NVARCHAR(MAX),
    Status NVARCHAR(20) DEFAULT 'Available',
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

-- 3. RoomImages
CREATE TABLE RoomImages (
    ImageID INT PRIMARY KEY IDENTITY(1,1),
    RoomID INT NOT NULL,
    ImageUrl NVARCHAR(500) NOT NULL,          
    IsThumbnail BIT DEFAULT 0
);
GO

-- 4. RentalContracts (Hợp đồng thuê)
CREATE TABLE RentalContracts (
    ContractID INT PRIMARY KEY IDENTITY(1,1),
    RoomID INT NOT NULL,
    TenantID NVARCHAR(450) NOT NULL,     -- Sẽ link tới AspNetUsers.Id
    AgreedPrice DECIMAL(18,2) NOT NULL,
    Status INT DEFAULT 0,                -- 0: chờ duyệt, 1: duyệt
    StartDate DATETIME NOT NULL
);
GO

-- 5. ServiceConfig (Dịch vụ)
CREATE TABLE ServiceConfig (
    ConfigID INT PRIMARY KEY IDENTITY(1,1),
    RoomID INT NOT NULL,
    ServiceName NVARCHAR(50),
    UnitPrice DECIMAL(18,2),
    UnitType NVARCHAR(20)
);
GO

-- 6. MonthlyUsage (Chỉ số điện nước)
CREATE TABLE MonthlyUsage (
    UsageID INT PRIMARY KEY IDENTITY(1,1),
    RoomID INT NOT NULL,
    Month INT NOT NULL,
    Year INT NOT NULL,
    ServiceConfigID INT NOT NULL,
    OldIndex FLOAT DEFAULT 0,
    NewIndex FLOAT DEFAULT 0
);
GO

-- 7. Invoices (Hóa đơn)
CREATE TABLE Invoices (
    InvoiceID INT PRIMARY KEY IDENTITY(1,1),
    RoomID INT NOT NULL,
    TenantID NVARCHAR(450),
    Month INT,
    Year INT,
    RoomCharge DECIMAL(18,2),
    ServiceCharge DECIMAL(18,2),
    TotalAmount DECIMAL(18,2),
    PaymentStatus NVARCHAR(20) DEFAULT 'Unpaid',
    CreatedDate DATETIME DEFAULT GETDATE()
);
GO

-- 8. Reviews (Đánh giá phòng)
CREATE TABLE Reviews (
    ReviewID INT PRIMARY KEY IDENTITY(1,1),
    RoomID INT NOT NULL,
    TenantID NVARCHAR(450) NOT NULL,
    Rating INT CHECK (Rating BETWEEN 1 AND 5),
    Comment NVARCHAR(500),
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

------------------------------------------------------------
-- PHẦN 2: TẠO KHÓA NGOẠI (ALTER TABLE)
------------------------------------------------------------

-- Lưu ý quan trọng: 
-- Các lệnh liên quan đến AspNetUsers chỉ chạy thành công 
-- NẾU bảng AspNetUsers ĐÃ TỒN TẠI trong Database.

-- 1. Rooms
ALTER TABLE Rooms
ADD CONSTRAINT FK_Rooms_AspNetUsers 
FOREIGN KEY (OwnerId) REFERENCES AspNetUsers(Id) 
ON DELETE CASCADE; -- Hoặc NO ACTION tùy logic
GO

ALTER TABLE Users
ADD IdentityUserId nvarchar(450) NULL;

-- 2. RoomImages
ALTER TABLE RoomImages
ADD CONSTRAINT FK_RoomImages_Rooms 
FOREIGN KEY (RoomID) REFERENCES Rooms(RoomID)
ON DELETE CASCADE;
GO

-- 3. RentalContracts
ALTER TABLE RentalContracts
ADD CONSTRAINT FK_RentalContracts_Rooms 
FOREIGN KEY (RoomID) REFERENCES Rooms(RoomID);

ALTER TABLE RentalContracts
ADD CONSTRAINT FK_RentalContracts_AspNetUsers 
FOREIGN KEY (TenantID) REFERENCES AspNetUsers(Id);
GO

-- 4. ServiceConfig
ALTER TABLE ServiceConfig
ADD CONSTRAINT FK_ServiceConfig_Rooms 
FOREIGN KEY (RoomID) REFERENCES Rooms(RoomID)
ON DELETE CASCADE;
GO

-- 5. MonthlyUsage
ALTER TABLE MonthlyUsage
ADD CONSTRAINT FK_MonthlyUsage_Rooms 
FOREIGN KEY (RoomID) REFERENCES Rooms(RoomID);

ALTER TABLE MonthlyUsage
ADD CONSTRAINT FK_MonthlyUsage_ServiceConfig 
FOREIGN KEY (ServiceConfigID) REFERENCES ServiceConfig(ConfigID);
GO

-- 6. Invoices
ALTER TABLE Invoices
ADD CONSTRAINT FK_Invoices_Rooms 
FOREIGN KEY (RoomID) REFERENCES Rooms(RoomID);

ALTER TABLE Invoices
ADD CONSTRAINT FK_Invoices_AspNetUsers 
FOREIGN KEY (TenantID) REFERENCES AspNetUsers(Id);
GO

-- 7. Reviews
ALTER TABLE Reviews
ADD CONSTRAINT FK_Reviews_Rooms 
FOREIGN KEY (RoomID) REFERENCES Rooms(RoomID);

ALTER TABLE Reviews
ADD CONSTRAINT FK_Reviews_AspNetUsers 
FOREIGN KEY (TenantID) REFERENCES AspNetUsers(Id);
GO

------------------------------------------------------------
-- PHẦN 3: DATA MẪU
------------------------------------------------------------

-- Chỉ chạy phần này khi đã có User trong bảng AspNetUsers

DECLARE @admin NVARCHAR(450) = 'GUID-ADMIN';
DECLARE @land NVARCHAR(450) = 'GUID-LANDLORD';
DECLARE @user NVARCHAR(450) = 'GUID-USER';

-- Một phòng mẫu
INSERT INTO Rooms (OwnerId, Title, Address, DistrictName, Area, BasePrice, Description)
VALUES 
(@land,
 N'Phòng trọ cao cấp Bách Khoa',
 N'123 Trần Đại Nghĩa',
 N'Hai Bà Trưng',
 25.5,
 3000000,
 N'Gần trường ĐHBK, có nóng lạnh.');

-- Lấy ID phòng vừa tạo (Giả sử là 1)
DECLARE @NewRoomID INT = SCOPE_IDENTITY();

-- Ảnh mẫu
INSERT INTO RoomImages (RoomID, ImageUrl, IsThumbnail) VALUES
(@NewRoomID, '/images/rooms/room1_1.jpg', 1),
(@NewRoomID, '/images/rooms/room1_2.jpg', 0);
