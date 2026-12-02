-- SCRIPT MYSQL (MySQL Workbench / phpMyAdmin) - THÀNH VIÊN 3: XUẤT KHO & THỐNG KÊ
CREATE DATABASE IF NOT EXISTS KhoBachHoaNgocBich
CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

USE KhoBachHoaNgocBich;

-- Bảng dùng chung (để chạy test độc lập trên MySQL)
CREATE TABLE IF NOT EXISTS DanhMuc (
    MaDM INT AUTO_INCREMENT PRIMARY KEY,
    TenDM VARCHAR(100) NOT NULL,
    MoTa VARCHAR(250)
);

CREATE TABLE IF NOT EXISTS SanPham (
    MaSP INT AUTO_INCREMENT PRIMARY KEY,
    TenSP VARCHAR(150) NOT NULL,
    MaDM INT,
    DonViTinh VARCHAR(30),
    GiaNhap DECIMAL(18,2) DEFAULT 0,
    GiaBan DECIMAL(18,2) DEFAULT 0,
    SoLuongTon INT DEFAULT 0 CHECK (SoLuongTon >= 0),
    TonToiThieu INT DEFAULT 10,
    FOREIGN KEY (MaDM) REFERENCES DanhMuc(MaDM)
);

-- Bảng chính của Thành viên 3
CREATE TABLE IF NOT EXISTS PhieuXuat (
    MaPX INT AUTO_INCREMENT PRIMARY KEY,
    NgayXuat DATETIME DEFAULT CURRENT_TIMESTAMP,
    NguoiLap VARCHAR(100) NOT NULL,
    LyDoXuat VARCHAR(200),
    TongTien DECIMAL(18,2) DEFAULT 0
);

CREATE TABLE IF NOT EXISTS ChiTietPhieuXuat (
    MaPX INT,
    MaSP INT,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGiaXuat DECIMAL(18,2) NOT NULL,
    PRIMARY KEY (MaPX, MaSP),
    FOREIGN KEY (MaPX) REFERENCES PhieuXuat(MaPX),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);

-- Dữ liệu mẫu
INSERT INTO DanhMuc (TenDM, MoTa) VALUES
('Đồ uống', 'Nước ngọt, nước suối'),
('Mì & Đồ khô', 'Mì gói, phở khô'),
('Gia vị', 'Nước mắm, dầu ăn');

INSERT INTO SanPham (TenSP, MaDM, DonViTinh, GiaNhap, GiaBan, SoLuongTon, TonToiThieu) VALUES
('Thùng mì Hảo Hảo Tôm Chua Cay', 2, 'Thùng', 105000, 120000, 25, 10),
('Nước ngọt Coca-Cola 1.5L', 1, 'Chai', 16000, 22000, 8, 15),
('Nước mắm Nam Ngư 750ml', 3, 'Chai', 32000, 42000, 40, 10),
('Dầu ăn Neptune 1L', 3, 'Chai', 48000, 58000, 5, 10);
