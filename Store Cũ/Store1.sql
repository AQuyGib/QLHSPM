
CREATE PROC sp_them_giaovien
(
    @MaGV CHAR(10),
    @HoTenGV NVARCHAR(50),
    @GioiTinh NVARCHAR(10),
    @NgaySinh DATE,
    @SDT VARCHAR(15),
    @Email VARCHAR(50),
    @MonDay NVARCHAR(30),
    @DiaChi NVARCHAR(100),
    @TrangThai NVARCHAR(20)
)
AS
INSERT INTO GIAOVIEN VALUES(@MaGV,@HoTenGV,@GioiTinh,@NgaySinh,@SDT,@Email,@MonDay,@DiaChi,@TrangThai)
GO
CREATE PROC sp_sua_giaovien
(
    @MaGV CHAR(10),
    @HoTenGV NVARCHAR(50),
    @GioiTinh NVARCHAR(10),
    @NgaySinh DATE,
    @SDT VARCHAR(15),
    @Email VARCHAR(50),
    @MonDay NVARCHAR(30),
    @DiaChi NVARCHAR(100),
    @TrangThai NVARCHAR(20)
)
AS
UPDATE GIAOVIEN
SET HoTenGV=@HoTenGV, GioiTinh=@GioiTinh, NgaySinh=@NgaySinh,
    SDT=@SDT, Email=@Email, MonDay=@MonDay, DiaChi=@DiaChi, TrangThai=@TrangThai
WHERE MaGV=@MaGV
GO

CREATE PROC sp_xoa_giaovien(@MaGV CHAR(10))
AS
DELETE FROM GIAOVIEN WHERE MaGV=@MaGV
GO

--========================

--============================
CREATE PROC sp_them_phuhuynh
(
    @MaPH CHAR(10),
    @HoTenPH NVARCHAR(50),
    @SDT VARCHAR(15),
    @Email VARCHAR(50),
    @DiaChi NVARCHAR(100),
    @MoiQuanHe NVARCHAR(20)
)
AS
INSERT INTO PHUHUYNH VALUES(@MaPH,@HoTenPH,@SDT,@Email,@DiaChi,@MoiQuanHe)
GO
CREATE PROC sp_sua_phuhuynh
(
    @MaPH CHAR(10),
    @HoTenPH NVARCHAR(50),
    @SDT VARCHAR(15),
    @Email VARCHAR(50),
    @DiaChi NVARCHAR(100),
    @MoiQuanHe NVARCHAR(20)
)
AS
UPDATE PHUHUYNH
SET HoTenPH=@HoTenPH, SDT=@SDT, Email=@Email, DiaChi=@DiaChi, MoiQuanHe=@MoiQuanHe
WHERE MaPH=@MaPH
GO
CREATE PROC sp_xoa_phuhuynh(@MaPH CHAR(10))
AS
DELETE FROM PHUHUYNH WHERE MaPH=@MaPH
GO

--==================================
CREATE PROC sp_them_hocsinh
(
    @MaHS CHAR(10),
    @HoTen NVARCHAR(50),
    @NgaySinh DATE,
    @GioiTinh NVARCHAR(10),
    @DiaChi NVARCHAR(100),
    @SDT VARCHAR(15),
    @Email VARCHAR(50),
    @MaLop CHAR(10),
    @MaPH CHAR(10),
    @TrangThai NVARCHAR(20)
)
AS
INSERT INTO HOCSINH VALUES(@MaHS,@HoTen,@NgaySinh,@GioiTinh,@DiaChi,@SDT,@Email,@MaLop,@MaPH,@TrangThai)
GO

CREATE PROC sp_sua_hocsinh
(
    @MaHS CHAR(10),
    @HoTen NVARCHAR(50),
    @NgaySinh DATE,
    @GioiTinh NVARCHAR(10),
    @DiaChi NVARCHAR(100),
    @SDT VARCHAR(15),
    @Email VARCHAR(50),
    @MaLop CHAR(10),
    @MaPH CHAR(10),
    @TrangThai NVARCHAR(20)
)
AS
UPDATE HOCSINH
SET HoTen=@HoTen, NgaySinh=@NgaySinh, GioiTinh=@GioiTinh,
    DiaChi=@DiaChi, SDT=@SDT, Email=@Email, MaLop=@MaLop,
    MaPH=@MaPH, TrangThai=@TrangThai
WHERE MaHS=@MaHS
GO

CREATE PROC sp_xoa_hocsinh(@MaHS CHAR(10))
AS
DELETE FROM HOCSINH WHERE MaHS=@MaHS
GO

--==================
CREATE PROC sp_them_monhoc(@MaMH CHAR(10),@TenMH NVARCHAR(30),@HeSo FLOAT)
AS
INSERT INTO MONHOC VALUES(@MaMH,@TenMH,@HeSo)
GO

CREATE PROC sp_sua_monhoc(@MaMH CHAR(10),@TenMH NVARCHAR(30),@HeSo FLOAT)
AS
UPDATE MONHOC SET TenMH=@TenMH, HeSo=@HeSo WHERE MaMH=@MaMH
GO

CREATE PROC sp_xoa_monhoc(@MaMH CHAR(10))
AS
DELETE FROM MONHOC WHERE MaMH=@MaMH
GO

--=======================
CREATE PROC sp_them_phancong(@MaGV CHAR(10),@MaMH CHAR(10),@MaLop CHAR(10),@NamHoc NVARCHAR(20))
AS INSERT INTO PHANCONG VALUES(@MaGV,@MaMH,@MaLop,@NamHoc)
GO

CREATE PROC sp_xoa_phancong(@MaGV CHAR(10),@MaMH CHAR(10),@MaLop CHAR(10),@NamHoc NVARCHAR(20))
AS DELETE FROM PHANCONG WHERE MaGV=@MaGV AND MaMH=@MaMH AND MaLop=@MaLop AND NamHoc=@NamHoc
GO

--=====================
CREATE PROC sp_them_diem
(
    @MaHS CHAR(10), @MaMH CHAR(10), @HocKy TINYINT, @NamHoc NVARCHAR(20),
    @DiemMieng FLOAT, @Diem15 FLOAT, @Diem1Tiet FLOAT, @DiemThi FLOAT
)
AS
INSERT INTO DIEM VALUES(@MaHS,@MaMH,@HocKy,@NamHoc,@DiemMieng,@Diem15,@Diem1Tiet,@DiemThi,NULL)
GO

CREATE PROC sp_sua_diem
(
    @MaHS CHAR(10), @MaMH CHAR(10), @HocKy TINYINT, @NamHoc NVARCHAR(20),
    @DiemMieng FLOAT, @Diem15 FLOAT, @Diem1Tiet FLOAT, @DiemThi FLOAT
)
AS
UPDATE DIEM
SET DiemMieng=@DiemMieng, Diem15Phut=@Diem15, Diem1Tiet=@Diem1Tiet, DiemThi=@DiemThi
WHERE MaHS=@MaHS AND MaMH=@MaMH AND HocKy=@HocKy AND NamHoc=@NamHoc
GO

CREATE PROC sp_xoa_diem(@MaHS CHAR(10),@MaMH CHAR(10),@HocKy TINYINT,@NamHoc NVARCHAR(20))
AS
DELETE FROM DIEM WHERE MaHS=@MaHS AND MaMH=@MaMH AND HocKy=@HocKy AND NamHoc=@NamHoc
GO

--======================
CREATE PROC sp_them_hanhkiem(@MaHS CHAR(10),@HocKy TINYINT,@NamHoc NVARCHAR(20),
                             @XepLoai NVARCHAR(20),@NhanXet NVARCHAR(200))
AS
INSERT INTO HANHKIEM VALUES(@MaHS,@HocKy,@NamHoc,@XepLoai,@NhanXet)
GO

CREATE PROC sp_sua_hanhkiem(@MaHS CHAR(10),@HocKy TINYINT,@NamHoc NVARCHAR(20),
                             @XepLoai NVARCHAR(20),@NhanXet NVARCHAR(200))
AS
UPDATE HANHKIEM
SET XepLoai=@XepLoai, NhanXet=@NhanXet
WHERE MaHS=@MaHS AND HocKy=@HocKy AND NamHoc=@NamHoc
GO

CREATE PROC sp_xoa_hanhkiem(@MaHS CHAR(10),@HocKy TINYINT,@NamHoc NVARCHAR(20))
AS DELETE FROM HANHKIEM WHERE MaHS=@MaHS AND HocKy=@HocKy AND NamHoc=@NamHoc
GO

--======================
CREATE PROC sp_them_ketqua(@MaHS CHAR(10),@NamHoc NVARCHAR(20),
                           @DTB FLOAT,@HocLuc NVARCHAR(20),@HK NVARCHAR(20),@KetQua NVARCHAR(30))
AS
INSERT INTO KETQUA VALUES(@MaHS,@NamHoc,@DTB,@HocLuc,@HK,@KetQua)
GO

CREATE PROC sp_sua_ketqua(@MaHS CHAR(10),@NamHoc NVARCHAR(20),
                           @DTB FLOAT,@HocLuc NVARCHAR(20),@HK NVARCHAR(20),@KetQua NVARCHAR(30))
AS
UPDATE KETQUA SET DTB_Nam=@DTB, XepLoaiHocLuc=@HocLuc, XepLoaiHanhKiem=@HK, KetQua=@KetQua
WHERE MaHS=@MaHS AND NamHoc=@NamHoc
GO

CREATE PROC sp_xoa_ketqua(@MaHS CHAR(10),@NamHoc NVARCHAR(20))
AS DELETE FROM KETQUA WHERE MaHS=@MaHS AND NamHoc=@NamHoc
GO
--+++++++++++++++++++++
CREATE PROC sp_them_taikhoan(@TK VARCHAR(30),@MK VARCHAR(255),@Role NVARCHAR(20),@MaGV CHAR(10),@MaHS CHAR(10))
AS INSERT INTO TAIKHOAN(TenDangNhap,MatKhau,VaiTro,MaGV,MaHS)
   VALUES(@TK,@MK,@Role,@MaGV,@MaHS)
GO

CREATE PROC sp_xoa_taikhoan(@TK VARCHAR(30))
AS DELETE FROM TAIKHOAN WHERE TenDangNhap=@TK
GO

drop proc sp_kiemtradangnhap
create PROC sp_kiemtradangnhap
(
    @TenDangNhap VARCHAR(30),
    @MatKhau VARCHAR(255),
    @VaiTro NVARCHAR(20) 
)
AS
    -- Kiểm tra đúng Tên đăng nhập + Mật khẩu + Vai trò đã chọn
    SELECT COUNT(*) FROM TAIKHOAN 
    WHERE TenDangNhap = @TenDangNhap 
      AND MatKhau = @MatKhau 
      AND VaiTro = @VaiTro
GO

ALTER PROCEDURE sp_kiemtradangnhap
(
    @TenDangNhap VARCHAR(30),
    @MatKhau VARCHAR(255),
    @VaiTro NVARCHAR(20) -- Đây là tham số còn thiếu gây ra lỗi
)
AS
    -- Kiểm tra khớp cả 3 thông tin
    SELECT COUNT(*) 
    FROM TAIKHOAN 
    WHERE TenDangNhap = @TenDangNhap 
      AND MatKhau = @MatKhau 
      AND VaiTro = @VaiTro
GO

CREATE PROC sp_ThongKeHocSinhTheoKhoi
AS
    -- Đếm số học sinh theo từng Khối
    SELECT L.Khoi, COUNT(H.MaHS) as SoLuong
    FROM LOP L
    JOIN HOCSINH H ON L.MaLop = H.MaLop
    GROUP BY L.Khoi
    ORDER BY L.Khoi ASC
GO

drop proc sp_ThongKeHocSinhTheoKhoi

go
CREATE PROC sp_ThongKeHocSinhTheoLop
AS
    -- Lấy tên lớp và đếm số lượng học sinh trong lớp đó
    -- Sử dụng LEFT JOIN để liệt kê cả những lớp chưa có học sinh (số lượng = 0)
    SELECT 
        L.TenLop, 
        COUNT(H.MaHS) AS SoLuong
    FROM LOP L	
    LEFT JOIN HOCSINH H ON L.MaLop = H.MaLop
    GROUP BY L.TenLop
    ORDER BY L.TenLop ASC;
GO


-- 1. Thủ tục Lấy danh sách giáo viên
CREATE PROC sp_lay_ds_giaovien
AS
    SELECT * FROM GIAOVIEN
GO

-- 2. Thủ tục Tìm kiếm giáo viên (Theo Mã hoặc Tên)
CREATE PROC sp_timkiem_giaovien
(
    @TuKhoa NVARCHAR(50)
)
AS
    SELECT * FROM GIAOVIEN
    WHERE MaGV LIKE '%' + @TuKhoa + '%' 
       OR HoTenGV LIKE N'%' + @TuKhoa + '%'
       OR SDT LIKE '%' + @TuKhoa + '%'
GO


-- 2. Cập nhật SP Lấy danh sách (Lấy thêm cột SiSoToiDa)
CREATE PROC sp_lay_ds_lop
AS
BEGIN
    SELECT 
        L.MaLop, L.TenLop, L.Khoi, L.NamHoc, L.MaGV_CN, L.SiSoToiDa, -- Lấy thêm cột này
        GV.HoTenGV,
        (SELECT COUNT(*) FROM HOCSINH H WHERE H.MaLop = L.MaLop) AS SiSo
    FROM LOP L
    LEFT JOIN GIAOVIEN GV ON L.MaGV_CN = GV.MaGV
END
GO

-- 3. Cập nhật SP Thêm Lớp
CREATE PROC sp_them_lop
(
    @MaLop CHAR(10), @TenLop NVARCHAR(20), @MaGV_CN CHAR(10), 
    @Khoi INT, @NamHoc NVARCHAR(20), @SiSoToiDa INT -- Thêm tham số
)
AS
INSERT INTO LOP(MaLop, TenLop, MaGV_CN, Khoi, NamHoc, SiSoToiDa) 
VALUES(@MaLop, @TenLop, @MaGV_CN, @Khoi, @NamHoc, @SiSoToiDa)
GO

-- 4. Cập nhật SP Sửa Lớp
CREATE PROC sp_sua_lop
(
    @MaLop CHAR(10), @TenLop NVARCHAR(20), @MaGV_CN CHAR(10), 
    @Khoi INT, @NamHoc NVARCHAR(20), @SiSoToiDa INT -- Thêm tham số
)
AS
UPDATE LOP 
SET TenLop=@TenLop, MaGV_CN=@MaGV_CN, Khoi=@Khoi, NamHoc=@NamHoc, SiSoToiDa=@SiSoToiDa
WHERE MaLop=@MaLop
GO

-- Xóa nếu đã tồn tại để tạo mới
IF OBJECT_ID('sp_timkiem_monhoc') IS NOT NULL
    DROP PROC sp_timkiem_monhoc
GO

CREATE PROC sp_timkiem_monhoc
(
    @TuKhoa NVARCHAR(50) -- Từ khóa tìm kiếm
)
AS
    -- Tìm gần đúng theo Mã hoặc Tên (ví dụ nhập "Toán" sẽ ra cả "Toán Đại Số", "Toán Hình")
    SELECT * FROM MONHOC 
    WHERE MaMH LIKE '%' + @TuKhoa + '%' 
       OR TenMH LIKE N'%' + @TuKhoa + '%'
GO

-- 1. Lấy danh sách lớp (Kèm tên giáo viên để hiển thị cho đẹp)
CREATE PROC sp_lay_ds_lop
AS
    SELECT 
        L.MaLop, 
        L.TenLop, 
        L.Khoi, 
        L.NamHoc, 
        L.MaGV_CN, 
        GV.HoTenGV -- Lấy thêm tên giáo viên để hiển thị
    FROM LOP L
    LEFT JOIN GIAOVIEN GV ON L.MaGV_CN = GV.MaGV
GO

-- 2. Tìm kiếm lớp
CREATE PROC sp_timkiem_lop
(
    @TuKhoa NVARCHAR(50)
)
AS
    SELECT L.*, GV.HoTenGV 
    FROM LOP L
    LEFT JOIN GIAOVIEN GV ON L.MaGV_CN = GV.MaGV
    WHERE L.MaLop LIKE '%' + @TuKhoa + '%' 
       OR L.TenLop LIKE N'%' + @TuKhoa + '%'
       OR GV.HoTenGV LIKE N'%' + @TuKhoa + '%'
GO

USE QuanLyHocSinhPTCap3;
GO

-- 1. Lấy danh sách phân công (Kèm tên GV, Tên Môn, Tên Lớp để hiển thị)
CREATE PROC sp_lay_ds_phancong
AS
BEGIN
    SELECT 
        PC.MaGV, GV.HoTenGV,
        PC.MaMH, MH.TenMH,
        PC.MaLop, L.TenLop,
        PC.NamHoc
    FROM PHANCONG PC
    JOIN GIAOVIEN GV ON PC.MaGV = GV.MaGV
    JOIN MONHOC MH ON PC.MaMH = MH.MaMH
    JOIN LOP L ON PC.MaLop = L.MaLop
END
GO

-- 2. Thêm Phân công
CREATE PROC sp_them_phancong
(
    @MaGV CHAR(10), @MaMH CHAR(10), @MaLop CHAR(10), @NamHoc NVARCHAR(20)
)
AS
INSERT INTO PHANCONG(MaGV, MaMH, MaLop, NamHoc) VALUES(@MaGV, @MaMH, @MaLop, @NamHoc)
GO

-- 3. Xóa Phân công (Phải đúng cả 4 thông tin)
CREATE PROC sp_xoa_phancong
(
    @MaGV CHAR(10), @MaMH CHAR(10), @MaLop CHAR(10), @NamHoc NVARCHAR(20)
)
AS
DELETE FROM PHANCONG 
WHERE MaGV=@MaGV AND MaMH=@MaMH AND MaLop=@MaLop AND NamHoc=@NamHoc
GO

-- 4. Tìm kiếm Phân công
CREATE PROC sp_timkiem_phancong
(
    @TuKhoa NVARCHAR(50)
)
AS
BEGIN
    SELECT PC.MaGV, GV.HoTenGV, PC.MaMH, MH.TenMH, PC.MaLop, L.TenLop, PC.NamHoc
    FROM PHANCONG PC
    JOIN GIAOVIEN GV ON PC.MaGV = GV.MaGV
    JOIN MONHOC MH ON PC.MaMH = MH.MaMH
    JOIN LOP L ON PC.MaLop = L.MaLop
    WHERE GV.HoTenGV LIKE N'%' + @TuKhoa + '%' 
       OR L.TenLop LIKE N'%' + @TuKhoa + '%'
       OR MH.TenMH LIKE N'%' + @TuKhoa + '%'
END
GO

USE QuanLyHocSinhPTCap3;
GO

-- 2. Cập nhật SP Lấy danh sách (Lấy thêm Nghề nghiệp và Quan hệ)

USE QuanLyHocSinhPTCap3;
GO

-- 1. Lấy danh sách Học sinh kèm thông tin Lớp và Phụ huynh
CREATE PROC sp_lay_ds_hocsinh
AS
    SELECT 
        HS.MaHS, HS.HoTen, HS.NgaySinh, HS.GioiTinh, HS.DiaChi, HS.SDT, HS.Email, HS.TrangThai,
        L.TenLop, 
        PH.HoTenPH, PH.SDT AS SDT_PH
    FROM HOCSINH HS
    LEFT JOIN LOP L ON HS.MaLop = L.MaLop
    LEFT JOIN PHUHUYNH PH ON HS.MaPH = PH.MaPH
GO

-- 2. Tìm kiếm Học sinh
CREATE PROC sp_timkiem_hocsinh
(
    @TuKhoa NVARCHAR(50)
)
AS
    SELECT HS.*, L.TenLop, PH.HoTenPH, PH.SDT AS SDT_PH
    FROM HOCSINH HS
    LEFT JOIN LOP L ON HS.MaLop = L.MaLop
    LEFT JOIN PHUHUYNH PH ON HS.MaPH = PH.MaPH
    WHERE HS.MaHS LIKE '%' + @TuKhoa + '%' 
       OR HS.HoTen LIKE N'%' + @TuKhoa + '%'
       OR L.TenLop LIKE '%' + @TuKhoa + '%'
GO

-- 3. Lấy thông tin Phụ huynh theo SĐT (Để kiểm tra xem PH đã tồn tại chưa)
CREATE PROC sp_lay_phuhuynh_theo_sdt
(
    @SDT VARCHAR(15)
)
AS
    SELECT * FROM PHUHUYNH WHERE SDT = @SDT
GO

ALTER PROC sp_lay_ds_hocsinh
AS
 
    SELECT 
        HS.MaHS, HS.HoTen, HS.NgaySinh, HS.GioiTinh, HS.DiaChi, HS.SDT, HS.Email, HS.TrangThai, HS.MaLop, HS.MaPH,
        L.TenLop, 
        PH.HoTenPH, PH.SDT AS SDT_PH, PH.NgheNghiep, PH.MoiQuanHe, PH.DiaChi AS DiaChiPH
    FROM HOCSINH HS
    LEFT JOIN LOP L ON HS.MaLop = L.MaLop
    LEFT JOIN PHUHUYNH PH ON HS.MaPH = PH.MaPH
 
GO

-- 3. Cập nhật SP Thêm Phụ Huynh (Thêm NgheNghiep)
ALTER PROC sp_them_phuhuynh
(
    @MaPH CHAR(10), @HoTenPH NVARCHAR(50), @SDT VARCHAR(15), 
    @Email VARCHAR(50), @DiaChi NVARCHAR(100), @MoiQuanHe NVARCHAR(20), 
    @NgheNghiep NVARCHAR(50) -- Mới thêm
)
AS
INSERT INTO PHUHUYNH(MaPH, HoTenPH, SDT, Email, DiaChi, MoiQuanHe, NgheNghiep)
VALUES(@MaPH, @HoTenPH, @SDT, @Email, @DiaChi, @MoiQuanHe, @NgheNghiep)
GO

-- 4. Tạo SP Sửa Phụ Huynh
CREATE PROC sp_sua_phuhuynh
(
    @MaPH CHAR(10), @HoTenPH NVARCHAR(50), @SDT VARCHAR(15), 
    @Email VARCHAR(50), @DiaChi NVARCHAR(100), @MoiQuanHe NVARCHAR(20), 
    @NgheNghiep NVARCHAR(50)
)
AS
UPDATE PHUHUYNH 
SET HoTenPH=@HoTenPH, SDT=@SDT, Email=@Email, DiaChi=@DiaChi, MoiQuanHe=@MoiQuanHe, NgheNghiep=@NgheNghiep
WHERE MaPH=@MaPH
GO

-- 5. Tạo SP Sửa Học Sinh
CREATE PROC sp_sua_hocsinh_full
(
    @MaHS CHAR(10), @HoTen NVARCHAR(50), @NgaySinh DATE, @GioiTinh NVARCHAR(10),
    @DiaChi NVARCHAR(100), @SDT VARCHAR(15), @Email VARCHAR(50),
    @MaLop CHAR(10), @MaPH CHAR(10), @TrangThai NVARCHAR(20)
)
AS
UPDATE HOCSINH
SET HoTen=@HoTen, NgaySinh=@NgaySinh, GioiTinh=@GioiTinh, DiaChi=@DiaChi, 
    SDT=@SDT, Email=@Email, MaLop=@MaLop, MaPH=@MaPH, TrangThai=@TrangThai
WHERE MaHS=@MaHS
GO

-- 6. Tạo SP Tìm Kiếm Học Sinh
CREATE PROC sp_timkiem_hocsinh_full
(
    @TuKhoa NVARCHAR(50)
)
AS
SELECT 
    HS.MaHS, HS.HoTen, HS.NgaySinh, HS.GioiTinh, HS.DiaChi, HS.SDT, HS.Email, HS.TrangThai, HS.MaLop, HS.MaPH,
    L.TenLop, 
    PH.HoTenPH, PH.SDT AS SDT_PH, PH.NgheNghiep, PH.MoiQuanHe, PH.DiaChi AS DiaChiPH
FROM HOCSINH HS
LEFT JOIN LOP L ON HS.MaLop = L.MaLop
LEFT JOIN PHUHUYNH PH ON HS.MaPH = PH.MaPH
WHERE HS.MaHS LIKE '%' + @TuKhoa + '%' 
   OR HS.HoTen LIKE N'%' + @TuKhoa + '%'
   OR PH.HoTenPH LIKE N'%' + @TuKhoa + '%'
GO

USE QuanLyHocSinhPTCap3;
GO

-- Tạo thủ tục lấy danh sách học sinh theo Mã Lớp
CREATE PROC sp_lay_ds_hocsinh_theo_lop
(
    @MaLop CHAR(10)
)
AS
    SELECT 
        HS.MaHS, 
        HS.HoTen, 
        HS.NgaySinh, 
        HS.GioiTinh, 
        HS.SDT, 
        HS.TrangThai,
        PH.HoTenPH, -- Lấy thêm tên phụ huynh để liên lạc nếu cần
        PH.SDT AS SDT_PH
    FROM HOCSINH HS
    LEFT JOIN PHUHUYNH PH ON HS.MaPH = PH.MaPH
    WHERE HS.MaLop = @MaLop

GO

