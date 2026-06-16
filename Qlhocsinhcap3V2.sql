-- ================================
-- 1. TẠO CƠ SỞ DỮ LIỆU
-- ================================
CREATE DATABASE QuanLyHocSinhPTCap3;
GO
USE QuanLyHocSinhPTCap3;
GO

-- ================================
-- 2. BẢNG GIÁO VIÊN
-- ================================
CREATE TABLE GIAOVIEN (
    MaGV CHAR(10) PRIMARY KEY,
    HoTenGV NVARCHAR(50) NOT NULL,
    GioiTinh NVARCHAR(10),
    NgaySinh DATE,
    SDT VARCHAR(15),
    Email VARCHAR(50),
    MonDay NVARCHAR(30),
    DiaChi NVARCHAR(100),
    TrangThai NVARCHAR(20) DEFAULT N'Đang dạy'
);

-- ================================
-- 3. BẢNG LỚP
-- ================================
CREATE TABLE LOP (
    MaLop CHAR(10) PRIMARY KEY,
    TenLop NVARCHAR(20) NOT NULL,
    MaGV_CN CHAR(10) NULL,
    Khoi INT CHECK (Khoi IN (10, 11, 12)),
    NamHoc NVARCHAR(20),
    FOREIGN KEY (MaGV_CN) REFERENCES GIAOVIEN(MaGV)
        ON UPDATE CASCADE
        ON DELETE SET NULL
);

-- ================================
-- 4. BẢNG PHỤ HUYNH
-- ================================
CREATE TABLE PHUHUYNH (
    MaPH CHAR(10) PRIMARY KEY,
    HoTenPH NVARCHAR(50) NOT NULL,
    SDT VARCHAR(15),
    Email VARCHAR(50),
    DiaChi NVARCHAR(100),
    MoiQuanHe NVARCHAR(20)
);

-- ================================
-- 5. BẢNG HỌC SINH
-- ================================
CREATE TABLE HOCSINH (
    MaHS CHAR(10) PRIMARY KEY,
    HoTen NVARCHAR(50) NOT NULL,
    NgaySinh DATE,
    GioiTinh NVARCHAR(10),
    DiaChi NVARCHAR(100),
    SDT VARCHAR(15),
    Email VARCHAR(50),
    MaLop CHAR(10),
    MaPH CHAR(10),
    TrangThai NVARCHAR(20) DEFAULT N'Đang học',

    FOREIGN KEY (MaLop) REFERENCES LOP(MaLop)
        ON UPDATE CASCADE
        ON DELETE SET NULL,

    FOREIGN KEY (MaPH) REFERENCES PHUHUYNH(MaPH)
        ON UPDATE CASCADE
        ON DELETE SET NULL
);

-- ================================
-- 6. BẢNG MÔN HỌC
-- ================================
CREATE TABLE MONHOC (
    MaMH CHAR(10) PRIMARY KEY,
    TenMH NVARCHAR(30) NOT NULL,
    HeSo FLOAT DEFAULT 1.0
);

-- ================================
-- 7. BẢNG PHÂN CÔNG GIẢNG DẠY
-- ================================
CREATE TABLE PHANCONG (
    MaGV CHAR(10),
    MaMH CHAR(10),
    MaLop CHAR(10),
    NamHoc NVARCHAR(20),

    PRIMARY KEY (MaGV, MaMH, MaLop, NamHoc),

    FOREIGN KEY (MaGV) REFERENCES GIAOVIEN(MaGV)
        ON DELETE CASCADE,

    FOREIGN KEY (MaMH) REFERENCES MONHOC(MaMH)
        ON DELETE CASCADE,

    FOREIGN KEY (MaLop) REFERENCES LOP(MaLop)
        ON DELETE CASCADE
);

-- ================================
-- 8. BẢNG ĐIỂM
-- ================================
CREATE TABLE DIEM (
    MaHS CHAR(10),
    MaMH CHAR(10),
    HocKy TINYINT CHECK (HocKy IN (1, 2)),
    NamHoc NVARCHAR(20),

    DiemMieng FLOAT CHECK (DiemMieng BETWEEN 0 AND 10),
    Diem15Phut FLOAT CHECK (Diem15Phut BETWEEN 0 AND 10),
    Diem1Tiet FLOAT CHECK (Diem1Tiet BETWEEN 0 AND 10),
    DiemThi FLOAT CHECK (DiemThi BETWEEN 0 AND 10),

    DiemTB FLOAT,

    PRIMARY KEY (MaHS, MaMH, HocKy, NamHoc),

    FOREIGN KEY (MaHS) REFERENCES HOCSINH(MaHS)
        ON DELETE CASCADE,

    FOREIGN KEY (MaMH) REFERENCES MONHOC(MaMH)
        ON DELETE CASCADE
);

-- ================================
-- 9. BẢNG HẠNH KIỂM (THEO HỌC KỲ)
-- ================================
CREATE TABLE HANHKIEM (
    MaHS CHAR(10),
    HocKy TINYINT CHECK (HocKy IN (1, 2)),
    NamHoc NVARCHAR(20),
    XepLoai NVARCHAR(20),
    NhanXet NVARCHAR(200),

    PRIMARY KEY (MaHS, HocKy, NamHoc),

    FOREIGN KEY (MaHS) REFERENCES HOCSINH(MaHS)
        ON DELETE CASCADE
);

-- ================================
-- 10. BẢNG KẾT QUẢ CUỐI NĂM
-- ================================
CREATE TABLE KETQUA (
    MaHS CHAR(10),
    NamHoc NVARCHAR(20),
    DTB_Nam FLOAT,
    XepLoaiHocLuc NVARCHAR(20),
    XepLoaiHanhKiem NVARCHAR(20),
    KetQua NVARCHAR(30),

    PRIMARY KEY (MaHS, NamHoc),

    FOREIGN KEY (MaHS) REFERENCES HOCSINH(MaHS)
        ON DELETE CASCADE
);

-- ================================
-- 11. BẢNG TÀI KHOẢN (ĐÃ TÁCH MaGV/ MaHS)
-- ================================
CREATE TABLE TAIKHOAN (
    TenDangNhap VARCHAR(30) PRIMARY KEY,
    MatKhau VARCHAR(255) NOT NULL,
    VaiTro NVARCHAR(20) CHECK (VaiTro IN ('HocSinh', 'GiaoVien', 'QuanTri')),
    MaGV CHAR(10) NULL,
    MaHS CHAR(10) NULL,
    NgayTao DATE DEFAULT GETDATE(),

    FOREIGN KEY (MaGV) REFERENCES GIAOVIEN(MaGV)
        ON DELETE SET NULL,

    FOREIGN KEY (MaHS) REFERENCES HOCSINH(MaHS)
        ON DELETE CASCADE
);

-- ================================
-- 12. VIEW TÍNH ĐIỂM TRUNG BÌNH
-- ================================
/*
CREATE VIEW V_DiemTrungBinh AS
SELECT 
    MaHS,
    MaMH,
    HocKy,
    NamHoc,
    ROUND((DiemMieng + Diem15Phut + 2*Diem1Tiet + 3*DiemThi) / 7.0, 2) AS DiemTB
FROM DIEM;
GO
*/
USE QuanLyHocSinhPTCap3;
GO

-- 1. Thêm cột Sĩ Số Tối Đa vào bảng LOP (Mặc định 40 em)
ALTER TABLE LOP ADD SiSoToiDa INT DEFAULT 40;
GO


-- 1. Thêm cột Nghề Nghiệp vào bảng PHUHUYNH
ALTER TABLE PHUHUYNH ADD NgheNghiep NVARCHAR(50);
GO

USE QuanLyHocSinhPTCap3;
GO

-- =============================================================
--  TẠO THÊM BẢNG LƯU LỊCH SỬ PHÂN LỚP
-- =============================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[PHANLOP]') AND type in (N'U'))
    CREATE TABLE PHANLOP (
        MaHS CHAR(10),
        MaLop CHAR(10),
        NamHoc NVARCHAR(20), -- Ví dụ: '2023-2024', '2025-2026'
        
        PRIMARY KEY (MaHS, MaLop, NamHoc),
        
        FOREIGN KEY (MaHS) REFERENCES HOCSINH(MaHS) ON DELETE CASCADE,
        FOREIGN KEY (MaLop) REFERENCES LOP(MaLop) ON DELETE CASCADE
    );
GO

-- Chạy lệnh này để tính lại DiemTB cho các dòng đang bị NULL trong CSDL
-- ================================================================
UPDATE DIEM
SET DiemTB = ROUND((DiemMieng + Diem15Phut + Diem1Tiet * 2 + DiemThi * 3) / 7, 2)
WHERE DiemTB IS NULL 
  AND DiemMieng IS NOT NULL 
  AND Diem15Phut IS NOT NULL 
  AND Diem1Tiet IS NOT NULL 
  AND DiemThi IS NOT NULL;
GO


USE QuanLyHocSinhPTCap3;
GO

-- Bước 1: Xóa cột DiemTB cũ (đang là cột thường phải nhập tay)
ALTER TABLE DIEM
DROP COLUMN DiemTB;
GO

-- Bước 2: Thêm lại cột DiemTB với dạng "Cột tính toán"
-- Công thức sẽ tự động tính và làm tròn 2 chữ số
ALTER TABLE DIEM
ADD DiemTB AS ROUND((DiemMieng + Diem15Phut + Diem1Tiet * 2 + DiemThi * 3) / 7.0, 2) PERSISTED;
GO