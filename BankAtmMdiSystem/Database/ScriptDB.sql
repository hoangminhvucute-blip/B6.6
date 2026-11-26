IF DB_ID('BankAtmDB') IS NULL
BEGIN
    CREATE DATABASE BankAtmDB;
END
GO

USE BankAtmDB;
GO

IF OBJECT_ID('dbo.ReconciliationLogs', 'U') IS NOT NULL DROP TABLE dbo.ReconciliationLogs;
IF OBJECT_ID('dbo.AtmTransactions', 'U') IS NOT NULL DROP TABLE dbo.AtmTransactions;
IF OBJECT_ID('dbo.AtmStations', 'U') IS NOT NULL DROP TABLE dbo.AtmStations;
GO

-- 1. Bảng Trạm ATM & Tồn quỹ
CREATE TABLE dbo.AtmStations (
    MaTram VARCHAR(20) PRIMARY KEY,
    DiaChi NVARCHAR(250) NOT NULL,
    TonQuyHienTai DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (TonQuyHienTai >= 0),
    TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Hoạt động bình thường',
    DuongDanAnh NVARCHAR(500) NULL
);
GO

-- 2. Bảng Giao dịch ATM tại trạm
CREATE TABLE dbo.AtmTransactions (
    MaGiaoDich VARCHAR(30) PRIMARY KEY,
    MaTram VARCHAR(20) NOT NULL,
    LoaiGiaoDich NVARCHAR(80) NOT NULL,
    SoTien DECIMAL(18,2) NOT NULL CHECK (SoTien >= 0),
    ThoiGian DATETIME NOT NULL DEFAULT GETDATE(),
    TrangThaiCore NVARCHAR(50) NOT NULL DEFAULT N'Khớp đúng Core Banking',
    CONSTRAINT FK_AtmTransactions_Stations FOREIGN KEY (MaTram)
        REFERENCES dbo.AtmStations(MaTram) ON DELETE CASCADE
);
GO

-- 3. Bảng Nhật ký Đối soát Cuối ngày
CREATE TABLE dbo.ReconciliationLogs (
    MaPhienDoiSoat INT IDENTITY(1,1) PRIMARY KEY,
    NgayDoiSoat DATE NOT NULL,
    ThoiDiemChay DATETIME NOT NULL DEFAULT GETDATE(),
    TongGiaoDichQuet INT NOT NULL,
    SoGiaoDichSaiLech INT NOT NULL,
    TrangThai NVARCHAR(50) NOT NULL
);
GO

-- Dữ liệu mẫu Trạm ATM
INSERT INTO dbo.AtmStations (MaTram, DiaChi, TonQuyHienTai, TrangThai, DuongDanAnh) VALUES
('ATM-HN-001', N'235 Hoàng Quốc Việt, Cổ Nhuế, Bắc Từ Liêm, Hà Nội', 1450000000, N'Hoạt động bình thường', N''),
('ATM-HN-002', N'Số 18 Trần Thái Tông, Cầu Giấy, Hà Nội', 180000000, N'Sắp hết tiền quỹ', N''),
('ATM-NB-003', N'Trần Hưng Đạo, TP. Ninh Bình', 920000000, N'Hoạt động bình thường', N''),
('ATM-HCM-004', N'72 Lê Thánh Tôn, Quận 1, TP. Hồ Chí Minh', 0, N'Bảo trì kỹ thuật', N'');

-- Dữ liệu mẫu Giao dịch ATM
INSERT INTO dbo.AtmTransactions (MaGiaoDich, MaTram, LoaiGiaoDich, SoTien, ThoiGian, TrangThaiCore) VALUES
('TXN20261126-0001', 'ATM-HN-001', N'Rút tiền mặt', 3000000, GETDATE(), N'Khớp đúng Core Banking'),
('TXN20261126-0002', 'ATM-HN-002', N'Chuyển khoản Napas 247', 12500000, GETDATE(), N'Khớp đúng Core Banking'),
('TXN20261126-0003', 'ATM-NB-003', N'Rút tiền mặt', 2000000, GETDATE(), N'Lệch trạng thái - Cần tra soát'),
('TXN20261126-0004', 'ATM-HN-001', N'Vấn tin số dư', 0, GETDATE(), N'Khớp đúng Core Banking');
GO
