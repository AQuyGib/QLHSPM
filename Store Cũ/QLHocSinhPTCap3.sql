-- ================================
-- 1️ TẠO CƠ SỞ DỮ LIỆU
-- ================================

CREATE DATABASE QuanLyHocSinhPTCap3;
USE QuanLyHocSinhPTCap3;

-- ================================
-- 2 BẢNG GIÁO VIÊN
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
    TrangThai NVARCHAR(20)
);

-- (Lưu ý: vì LOP có khóa ngoại tới GIAOVIEN, nên có thể phải tạo GIAOVIEN trước hoặc tạm bỏ ràng buộc FOREIGN KEY ở trên, rồi thêm sau.)

-- ================================
-- 3 BẢNG LỚP
-- ================================
CREATE TABLE LOP (
    MaLop CHAR(10) PRIMARY KEY,
    TenLop NVARCHAR(20) NOT NULL,
    MaGV_CN CHAR(10),
    Khoi INT CHECK (Khoi IN (10, 11, 12)),
    NamHoc NVARCHAR(20),
    FOREIGN KEY (MaGV_CN) REFERENCES GIAOVIEN(MaGV)
);



-- ================================
-- 4️ BẢNG PHỤ HUYNH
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
-- 5️ BẢNG HỌC SINH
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
    TrangThai NVARCHAR(20),
    FOREIGN KEY (MaLop) REFERENCES LOP(MaLop),
    FOREIGN KEY (MaPH) REFERENCES PHUHUYNH(MaPH)
);

-- ================================
-- 6️ BẢNG MÔN HỌC
-- ================================
CREATE TABLE MONHOC (
    MaMH CHAR(10) PRIMARY KEY,
    TenMH NVARCHAR(30) NOT NULL,
    HeSo FLOAT DEFAULT 1.0
);

-- ================================
-- 7️ BẢNG ĐIỂM
-- ================================
CREATE TABLE DIEM (
    MaHS CHAR(10),
    MaMH CHAR(10),
    HocKy TINYINT CHECK (HocKy IN (1, 2)),
    NamHoc NVARCHAR(20),
    DiemMieng FLOAT,
    Diem15Phut FLOAT,
    Diem1Tiet FLOAT,
    DiemThi FLOAT,
    DiemTB FLOAT,
    PRIMARY KEY (MaHS, MaMH, HocKy, NamHoc),
    FOREIGN KEY (MaHS) REFERENCES HOCSINH(MaHS),
    FOREIGN KEY (MaMH) REFERENCES MONHOC(MaMH)
);

-- ================================
-- 8️ BẢNG HẠNH KIỂM
-- ================================
CREATE TABLE HANHKIEM (
    MaHS CHAR(10),
    HocKy TINYINT CHECK (HocKy IN (1, 2)),
    NamHoc NVARCHAR(20),
    XepLoai NVARCHAR(20),
    NhanXet NVARCHAR(200),
    PRIMARY KEY (MaHS, HocKy, NamHoc),
    FOREIGN KEY (MaHS) REFERENCES HOCSINH(MaHS)
);

-- ================================
-- 9️ BẢNG KẾT QUẢ CUỐI NĂM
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
);

-- ================================
-- 10 BẢNG TÀI KHOẢN ĐĂNG NHẬP
-- ================================
CREATE TABLE TAIKHOAN (
    TenDangNhap VARCHAR(30) PRIMARY KEY,
    MatKhau VARCHAR(255) NOT NULL,
    VaiTro NVARCHAR(20) CHECK (VaiTro IN ('HocSinh', 'GiaoVien', 'QuanTri')),
    MaLienKet CHAR(10),
    FOREIGN KEY (MaLienKet) REFERENCES HOCSINH(MaHS)
);

ALTER TABLE TAIKHOAN
ADD CONSTRAINT FK_TAIKHOAN_GIAOVIEN
FOREIGN KEY (MaLienKet) REFERENCES GIAOVIEN(MaGV);


ALTER TABLE LOP
ADD CONSTRAINT FK_Lop_GVCN FOREIGN KEY (MaGV_CN) REFERENCES GIAOVIEN(MaGV);


SELECT 
    MaHS, MaMH, HocKy, NamHoc,
    ROUND((DiemMieng + Diem15Phut + 2*Diem1Tiet + 3*DiemThi)/7, 2) AS DiemTB
FROM DIEM;

