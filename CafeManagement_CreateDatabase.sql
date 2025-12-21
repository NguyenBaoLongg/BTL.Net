CREATE DATABASE CafeManagement;
GO

USE CafeManagement;
GO

DROP TABLE OrderDetails;
DROP TABLE Orders;
DROP TABLE Products;
DROP TABLE Categories;
DROP TABLE Accounts;
DROP TABLE Roles;
DROP TABLE TableCafe;
GO

CREATE TABLE TableCafe
(
	TableID INT IDENTITY(1,1) PRIMARY KEY,
	TableName NVARCHAR(100) NOT NULL DEFAULT N'Name is empty',
	Status BIT NOT NULL DEFAULT 1 -- 1 = available, 0 = unavailable
)
GO

CREATE TABLE Roles
(
	RoleID INT IDENTITY(1,1) PRIMARY KEY,
	RoleName NVARCHAR(50) NOT NULL
)
GO

CREATE TABLE Accounts
(
	UserName VARCHAR(100) PRIMARY KEY,
	DisplayName NVARCHAR(100) NOT NULL DEFAULT N'Name',
	Password VARCHAR(500) NOT NULL DEFAULT 0,
	RoleID INT NOT NULL

	FOREIGN KEY (RoleID) REFERENCES Roles(RoleID)
)
GO

CREATE TABLE Categories
(
	CategoryID INT IDENTITY(1,1) PRIMARY KEY,
	CategoryName NVARCHAR(100) NOT NULL DEFAULT N'Name is empty'
)
GO

CREATE TABLE Products
(
	ProductID INT IDENTITY(1,1) PRIMARY KEY,
	ProductName NVARCHAR(100) NOT NULL DEFAULT N'Name is empty',
	CategoryID INT NOT NULL,
	Status BIT NOT NULL DEFAULT 1, -- 1: available, 0: unavailable
	Price DECIMAL(10, 2) NOT NULL DEFAULT 0.00,
	ImageURL VARCHAR(MAX) NULL,
	QuantitySold INT NOT NULL DEFAULT 0

	FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
)
GO

CREATE TABLE Orders
(
	OrderID INT IDENTITY(1,1) PRIMARY KEY,
	CheckIn DATETIME NOT NULL DEFAULT GETDATE(),
	CheckOut DATETIME,
	TableID INT NOT NULL,
	Discount DECIMAL(10,2) NOT NULL DEFAULT 0.00,
	TotalPrice DECIMAL(18,2) NOT NULL DEFAULT 0.00,
	Status INT NOT NULL DEFAULT 0 -- 1: Da thanh toan, 0: Chua thanh toan

	FOREIGN KEY (TableID) REFERENCES TableCafe(TableID)
)
GO

create table OrderDetails
(
	OrderDetailID INT IDENTITY(1,1) PRIMARY KEY,
	OrderID INT NOT NULL,
	ProductID INT NOT NULL,
	Amount INT NOT NULL DEFAULT 0

	FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
	FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
)
GO

INSERT INTO Roles (RoleName)
VALUES 
(N'Admin'),
(N'Nhân viên');

INSERT INTO Accounts (UserName, DisplayName, Password, RoleID)
VALUES
(
    'admin',
    N'Administrator',
    CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '123456'), 2),
    1
);

INSERT INTO Categories (CategoryName)
VALUES 
(N'Cà phê'),
(N'Sinh tố'),
(N'Trà'),
(N'Nước ép'),
(N'Trà sữa'),
(N'Sữa chua');

INSERT INTO Products (ProductName, CategoryID, Status, Price, ImageURL)
VALUES 
(N'Capuccino', 1, 1, 30000, 'https://images.pexels.com/photos/312418/pexels-photo-312418.jpeg'),
(N'Sinh tố dâu', 2, 1, 30000, 'https://images.pexels.com/photos/3342301/pexels-photo-3342301.jpeg'),
(N'Trà dâu tây', 3, 1, 25000, 'https://images.pexels.com/photos/31578575/pexels-photo-31578575.jpeg'),
(N'Nước ép cam', 4, 1, 35000, 'https://images.pexels.com/photos/338713/pexels-photo-338713.jpeg'),
(N'Nước dưa hấu', 4, 1, 25000, 'https://i.pinimg.com/736x/64/d8/4a/64d84a620c8cb43d2ae655675f76c2c2.jpg'),
(N'Trà sữa matcha', 5, 1, 30000, 'https://i.pinimg.com/736x/fc/02/e5/fc02e58bf4fd0dc4d00128a1bd41e0c4.jpg'),
(N'Sữa chua hoa quả', 6, 1, 30000, 'https://i.pinimg.com/736x/8a/09/94/8a09948a8af59479db7e9b39df99bd4c.jpg');

INSERT INTO TableCafe (TableName, Status)
VALUES
(N'Bàn 1', 0),
(N'Bàn 2', 0),
(N'Bàn 3', 0),
(N'Bàn 4', 0),
(N'Bàn 5', 0),
(N'Bàn 6', 0),
(N'Bàn 7', 0),
(N'Bàn 8', 0),
(N'Bàn 9', 0),
(N'Bàn 10', 0);

-- Cho phép chèn giá trị cố định vào cột IDENTITY
SET IDENTITY_INSERT TableCafe ON;

-- Thêm bàn "Không có bàn" với TableID = 0
INSERT INTO TableCafe (TableID, TableName, Status)
VALUES (0, N'Mang đi', 0);

-- Tắt cho phép chèn giá trị cố định
SET IDENTITY_INSERT TableCafe OFF;