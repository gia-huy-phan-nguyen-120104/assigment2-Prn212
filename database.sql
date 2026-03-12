-- Cải thiện Database SP26_PRN222
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'SP26_PRN222')
BEGIN
    CREATE DATABASE SP26_PRN222;
END
GO

USE SP26_PRN222;
GO

-- Xóa các bảng cũ nếu tồn tại để reset
IF OBJECT_ID('Sessions', 'U') IS NOT NULL DROP TABLE Sessions;
IF OBJECT_ID('BorrowRecords', 'U') IS NOT NULL DROP TABLE BorrowRecords;
IF OBJECT_ID('Books', 'U') IS NOT NULL DROP TABLE Books;
IF OBJECT_ID('Categories', 'U') IS NOT NULL DROP TABLE Categories;
IF OBJECT_ID('Users', 'U') IS NOT NULL DROP TABLE Users;
GO

-- 1. Tạo bảng Categories (Phân loại sách giúp quản lý tốt hơn)
CREATE TABLE Categories (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(500),
    IsDeleted BIT DEFAULT 0
);
GO

-- 2. Tạo bảng Users (Thêm cột trạng thái và avatar)
CREATE TABLE Users (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(255) NOT NULL, -- Sẽ lưu mật khẩu đã hash
    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'Student')),
    AvatarURL NVARCHAR(500) NULL,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL
);
GO

-- 3. Tạo bảng Books (Thêm CategoryID, Image và mô tả)
CREATE TABLE Books (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Author NVARCHAR(100) NOT NULL,
    CategoryID INT NULL,
    ISBN NVARCHAR(20) NOT NULL UNIQUE,
    Description NVARCHAR(MAX),
    ImageURL NVARCHAR(500) NULL,
    Quantity INT NOT NULL DEFAULT 0 CHECK (Quantity >= 0),
    Status NVARCHAR(20) DEFAULT 'Available' CHECK (Status IN ('Available', 'OutOfStock', 'Discontinued')),
    CreatedAt DATETIME DEFAULT GETDATE(),
    IsDeleted BIT DEFAULT 0,
    CONSTRAINT FK_Books_Categories FOREIGN KEY (CategoryID) REFERENCES Categories(ID) ON DELETE SET NULL
);
GO

-- 4. Tạo bảng BorrowRecords (Thêm ngày trả thực tế và ghi chú)
CREATE TABLE BorrowRecords (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL, 
    BookID INT NOT NULL,
    BorrowDate DATETIME DEFAULT GETDATE(),
    DueDate DATETIME DEFAULT DATEADD(DAY, 14, GETDATE()), -- Thời hạn mặc định 14 ngày
    ActualReturnDate DATETIME NULL, -- Ngày trả thực tế
    Returned BIT DEFAULT 0, -- 0: Chưa trả, 1: Đã trả
    Notes NVARCHAR(MAX), -- Ghi chú khi mượn/trả (tình trạng sách)
    CONSTRAINT FK_Borrow_Users FOREIGN KEY (UserID) REFERENCES Users(ID),
    CONSTRAINT FK_Borrow_Books FOREIGN KEY (BookID) REFERENCES Books(ID)
);
GO

-- 5. Tạo bảng Sessions (Quản lý phiên đăng nhập)
CREATE TABLE Sessions (
    SessionID NVARCHAR(50) PRIMARY KEY,
    UserID INT NOT NULL,
    Role NVARCHAR(20) NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    ExpiresAt DATETIME NOT NULL,
    CONSTRAINT FK_Session_Users FOREIGN KEY (UserID) REFERENCES Users(ID) ON DELETE CASCADE
);
GO

-- Chèn dữ liệu mẫu (Seeding)
INSERT INTO Categories (Name, Description) VALUES 
('Programming', 'Books about software development'),
('Literature', 'Classic and modern literature'),
('Science', 'Scientific research and education');

INSERT INTO Users (FullName, Email, Password, Role) VALUES 
('System Admin', 'admin@fpt.edu.vn', 'admin123', 'Admin'),
('Student One', 'student1@fpt.edu.vn', 'student123', 'Student');

INSERT INTO Books (Title, Author, CategoryID, ISBN, Quantity, Description) VALUES 
('C# in Depth', 'Jon Skeet', 1, '9781617294532', 5, 'The best book to learn C#'),
('Clean Code', 'Robert C. Martin', 1, '9780132350884', 3, 'A handbook of agile software craftsmanship');
GO
