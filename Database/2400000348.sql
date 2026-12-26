-- =====================================================================
-- CSDL: 2400000348 (Tương thích SQL Server 2019 trở lên)
-- Đề tài: Ứng dụng Web bán trà sữa sử dụng ASP.NET MVC và Entity Framework
-- =====================================================================

IF DB_ID(N'2400000348') IS NULL
BEGIN
    CREATE DATABASE [2400000348];
END
GO

USE [2400000348];
GO

IF OBJECT_ID(N'dbo.OrderDetails', N'U') IS NOT NULL DROP TABLE dbo.OrderDetails;
IF OBJECT_ID(N'dbo.Orders', N'U') IS NOT NULL DROP TABLE dbo.Orders;
IF OBJECT_ID(N'dbo.Products', N'U') IS NOT NULL DROP TABLE dbo.Products;
IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL DROP TABLE dbo.Users;
GO

-- Bảng tài khoản người dùng
CREATE TABLE dbo.Users (
    UserID   INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Username NVARCHAR(50)      NOT NULL UNIQUE,
    Password NVARCHAR(100)     NOT NULL,
    FullName NVARCHAR(100)     NULL,
    Role     NVARCHAR(20)      NOT NULL DEFAULT N'Customer'
);
GO

-- Bảng sản phẩm trà sữa
CREATE TABLE dbo.Products (
    ProductID   INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name        NVARCHAR(150)     NOT NULL,
    Price       DECIMAL(18, 0)    NOT NULL,
    Description NVARCHAR(500)     NULL,
    Category    NVARCHAR(100)     NULL,
    Badge       NVARCHAR(50)      NULL,
    ImageUrl    NVARCHAR(500)     NULL,
    Ingredients NVARCHAR(300)     NULL,
    Recommend   NVARCHAR(100)     NULL
);
GO

-- Bảng đơn hàng
CREATE TABLE dbo.Orders (
    OrderID     INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    UserID      INT               NOT NULL,
    OrderDate   DATETIME          NOT NULL DEFAULT GETDATE(),
    TotalAmount DECIMAL(18, 0)    NOT NULL,
    CONSTRAINT FK_Orders_Users FOREIGN KEY (UserID) REFERENCES dbo.Users(UserID)
);
GO

-- Bảng chi tiết đơn hàng
CREATE TABLE dbo.OrderDetails (
    OrderDetailID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    OrderID       INT               NOT NULL,
    ProductID     INT               NOT NULL,
    Quantity      INT               NOT NULL,
    Price         DECIMAL(18, 0)    NOT NULL,
    CONSTRAINT FK_OrderDetails_Orders   FOREIGN KEY (OrderID)   REFERENCES dbo.Orders(OrderID) ON DELETE CASCADE,
    CONSTRAINT FK_OrderDetails_Products FOREIGN KEY (ProductID) REFERENCES dbo.Products(ProductID)
);
GO

-- Dữ liệu mẫu: Tài khoản
INSERT INTO dbo.Users (Username, Password, FullName, Role)
VALUES
    (N'admin',     N'admin', N'Quản trị viên LyLy', N'Admin'),
    (N'khachhang', N'123',   N'Khách hàng LyLy',    N'Customer');
GO

-- Dữ liệu mẫu: Sản phẩm trà sữa
INSERT INTO dbo.Products (Name, Price, Description, Category, Badge, ImageUrl, Ingredients, Recommend)
VALUES
(
    N'Trà Sữa Trân Châu Đường Đen',
    35000,
    N'Hồng trà thượng hạng ủ lạnh kết hợp sữa tươi thanh trùng béo dịu và trân châu đen nấu cùng đường đen Hàn Quốc dẻo mềm, tạo vân đường đen caramel đẹp mắt và thơm lừng.',
    N'Best Seller',
    N'Best Seller',
    N'https://images.unsplash.com/photo-1558857563-b371033873b8?auto=format&fit=crop&w=700&q=85',
    N'Hồng trà Assam, Sữa tươi thanh trùng, Trân châu đường đen Hàn Quốc',
    N'70% Đường • 50% Đá'
),
(
    N'Trà Sữa Dâu Tây Kem Phô Mai',
    45000,
    N'Sắc hồng ngọt ngào từ dâu tây Đà Lạt nghiền tươi hòa quyện cùng cốt trà sữa Ô Long thanh nhẹ, phủ lớp kem phô mai béo mịn và thạch dâu giòn tan.',
    N'Trà Sữa Kem Cheese',
    N'Yêu Thích',
    N'https://images.unsplash.com/photo-1579954115545-a95591f28bfc?auto=format&fit=crop&w=700&q=85',
    N'Trà Ô Long trắng, Mứt dâu tây Đà Lạt tươi, Sữa tươi, Kem phô mai hồng',
    N'50% Đường • 50% Đá'
),
(
    N'Trà Sữa Matcha Kem Cheese',
    42000,
    N'Bột trà xanh Matcha Uji Nhật Bản nguyên chất đánh bông cùng sữa tươi thanh trùng, phủ bên trên lớp kem phô mai (Macchiato Cheese) mặn nhẹ, béo ngậy.',
    N'Trà Sữa Kem Cheese',
    N'Best Seller',
    N'https://images.unsplash.com/photo-1536256263959-770b48d82b0a?auto=format&fit=crop&w=700&q=85',
    N'Bột Matcha Uji Nhật Bản, Sữa tươi, Kem phô mai Hokkaido, Trân châu đen',
    N'50% Đường • 70% Đá'
),
(
    N'Trà Sữa Socola Trân Châu Hoàng Kim',
    40000,
    N'Sự kết hợp quyến rũ giữa trà sữa đậm vị và sốt Socola Bỉ đắng nhẹ, dùng kèm trân châu hoàng kim ngâm mật ong dai giòn sần sật.',
    N'Best Seller',
    N'Đậm Đà',
    N'https://images.unsplash.com/photo-1572490122747-3968b75cc699?auto=format&fit=crop&w=700&q=85',
    N'Hồng trà sữa, Sốt Socola Bỉ nguyên chất, Trân châu hoàng kim mật ong',
    N'50% Đường • 70% Đá'
),
(
    N'Hồng Trà Sữa Truyền Thống LyLy',
    28000,
    N'Hương vị trà sữa truyền thống chuẩn vị của Trà Sữa LyLy với hậu trà đậm đà, thơm dịu, kết hợp sẵn trân châu đen dẻo dai và pudding trứng mềm mịn.',
    N'Best Seller',
    N'Kinh Điển',
    N'https://images.unsplash.com/photo-1541658016709-82535e94bc69?auto=format&fit=crop&w=700&q=85',
    N'Hồng trà Ceylon, Sữa đặc & Kem béo, Trân châu đen, Pudding trứng',
    N'70% Đường • 70% Đá'
),
(
    N'Trà Ô Long Đào Hồng Hạt Chia',
    38000,
    N'Trà Ô Long ủ lạnh thanh mát kết hợp miếng đào vàng giòn ngọt và hương đào hồng tự nhiên, thêm hạt chia giàu dinh dưỡng giúp giải nhiệt tức thì.',
    N'Trà Sữa Kem Cheese',
    N'Thanh Mát',
    N'https://images.unsplash.com/photo-1556679343-c7306c1976bc?auto=format&fit=crop&w=700&q=85',
    N'Trà Ô Long cao sơn, Đào ngâm giòn, Siro hoa hồng, Hạt chia hữu cơ',
    N'50% Đường • 70% Đá'
);
GO
