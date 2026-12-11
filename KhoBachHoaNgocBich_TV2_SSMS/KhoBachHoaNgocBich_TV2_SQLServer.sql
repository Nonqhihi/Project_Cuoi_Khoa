-- SCRIPT SQL SERVER (SSMS) - THÀNH VIÊN 2: NHÀ CUNG CẤP & NHẬP KHO
IF DB_ID('KhoBachHoaNgocBich') IS NULL
    CREATE DATABASE KhoBachHoaNgocBich;
GO
USE KhoBachHoaNgocBich;
GO

-- Bảng dùng chung (tạo nếu chưa có để chạy độc lập)
IF OBJECT_ID('DanhMuc', 'U') IS NULL
CREATE TABLE DanhMuc (
    MaDM INT IDENTITY(1,1) PRIMARY KEY,
    TenDM NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(250)
);

IF OBJECT_ID('SanPham', 'U') IS NULL
CREATE TABLE SanPham (
    MaSP INT IDENTITY(1,1) PRIMARY KEY,
    TenSP NVARCHAR(150) NOT NULL,
    MaDM INT FOREIGN KEY REFERENCES DanhMuc(MaDM),
    DonViTinh NVARCHAR(30),
    GiaNhap DECIMAL(18,2) DEFAULT 0,
    GiaBan DECIMAL(18,2) DEFAULT 0,
    SoLuongTon INT CHECK (SoLuongTon >= 0) DEFAULT 0,
    TonToiThieu INT DEFAULT 10
);

-- Bảng chính của Thành viên 2
IF OBJECT_ID('NhaCungCap', 'U') IS NULL
CREATE TABLE NhaCungCap (
    MaNCC INT IDENTITY(1,1) PRIMARY KEY,
    TenNCC NVARCHAR(150) NOT NULL,
    DienThoai VARCHAR(20),
    DiaChi NVARCHAR(250)
);

IF OBJECT_ID('PhieuNhap', 'U') IS NULL
CREATE TABLE PhieuNhap (
    MaPN INT IDENTITY(1,1) PRIMARY KEY,
    MaNCC INT FOREIGN KEY REFERENCES NhaCungCap(MaNCC),
    NgayNhap DATETIME DEFAULT GETDATE(),
    NguoiLap NVARCHAR(100) NOT NULL,
    TongTien DECIMAL(18,2) DEFAULT 0
);

IF OBJECT_ID('ChiTietPhieuNhap', 'U') IS NULL
CREATE TABLE ChiTietPhieuNhap (
    MaPN INT FOREIGN KEY REFERENCES PhieuNhap(MaPN),
    MaSP INT FOREIGN KEY REFERENCES SanPham(MaSP),
    SoLuong INT CHECK (SoLuong > 0),
    DonGiaNhap DECIMAL(18,2) NOT NULL,
    PRIMARY KEY (MaPN, MaSP)
);
GO

-- Dữ liệu mẫu
IF NOT EXISTS (SELECT 1 FROM DanhMuc)
INSERT INTO DanhMuc (TenDM) VALUES (N'Đồ uống'), (N'Mì & Đồ khô'), (N'Gia vị');

IF NOT EXISTS (SELECT 1 FROM SanPham)
INSERT INTO SanPham (TenSP, MaDM, DonViTinh, GiaNhap, GiaBan, SoLuongTon, TonToiThieu) VALUES
(N'Thùng mì Hảo Hảo Tôm Chua Cay', 2, N'Thùng', 105000, 120000, 25, 10),
(N'Nước ngọt Coca-Cola 1.5L', 1, N'Chai', 16000, 22000, 8, 15),
(N'Nước mắm Nam Ngư 750ml', 3, N'Chai', 32000, 42000, 40, 10),
(N'Dầu ăn Neptune 1L', 3, N'Chai', 48000, 58000, 5, 10);

IF NOT EXISTS (SELECT 1 FROM NhaCungCap)
INSERT INTO NhaCungCap (TenNCC, DienThoai, DiaChi) VALUES
(N'Công ty TNHH Acecook Việt Nam', '02438881111', N'Hà Nội'),
(N'Nhà phân phối Coca-Cola Miền Bắc', '02439992222', N'Long Biên, Hà Nội'),
(N'Đại lý Tổng hợp Masan', '0912345678', N'Cầu Giấy, Hà Nội');
GO
