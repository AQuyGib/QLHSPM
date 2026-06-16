USE QuanLyHocSinhPTCap3
GO

-- =============================================
-- 1. QUẢN LÝ GIÁO VIÊN
-- =============================================

IF OBJECT_ID('sp_lay_ds_giaovien', 'P') IS NOT NULL DROP PROC sp_lay_ds_giaovien
GO
CREATE PROC sp_lay_ds_giaovien
AS
SELECT * FROM GIAOVIEN
GO

IF OBJECT_ID('sp_timkiem_giaovien', 'P') IS NOT NULL DROP PROC sp_timkiem_giaovien
GO
CREATE PROC sp_timkiem_giaovien(@TuKhoa NVARCHAR(50))
AS
SELECT * FROM GIAOVIEN
WHERE MaGV LIKE '%' + @TuKhoa + '%' 
   OR HoTenGV LIKE N'%' + @TuKhoa + '%'
   OR SDT LIKE '%' + @TuKhoa + '%'
GO

IF OBJECT_ID('sp_them_giaovien', 'P') IS NOT NULL DROP PROC sp_them_giaovien
GO
CREATE PROC sp_them_giaovien
(
    @MaGV CHAR(10), @HoTenGV NVARCHAR(50), @GioiTinh NVARCHAR(10),
    @NgaySinh DATE, @SDT VARCHAR(15), @Email VARCHAR(50),
    @MonDay NVARCHAR(30), @DiaChi NVARCHAR(100), @TrangThai NVARCHAR(20)
)
AS
INSERT INTO GIAOVIEN
VALUES(@MaGV, @HoTenGV, @GioiTinh, @NgaySinh, @SDT, @Email, @MonDay, @DiaChi, @TrangThai)
GO

IF OBJECT_ID('sp_sua_giaovien', 'P') IS NOT NULL DROP PROC sp_sua_giaovien
GO
CREATE PROC sp_sua_giaovien
(
    @MaGV CHAR(10), @HoTenGV NVARCHAR(50), @GioiTinh NVARCHAR(10),
    @NgaySinh DATE, @SDT VARCHAR(15), @Email VARCHAR(50),
    @MonDay NVARCHAR(30), @DiaChi NVARCHAR(100), @TrangThai NVARCHAR(20)
)
AS
UPDATE GIAOVIEN
SET HoTenGV=@HoTenGV, GioiTinh=@GioiTinh, NgaySinh=@NgaySinh,
    SDT=@SDT, Email=@Email, MonDay=@MonDay, DiaChi=@DiaChi, TrangThai=@TrangThai
WHERE MaGV=@MaGV
GO

IF OBJECT_ID('sp_xoa_giaovien', 'P') IS NOT NULL DROP PROC sp_xoa_giaovien
GO
CREATE PROC sp_xoa_giaovien(@MaGV CHAR(10))
AS
DELETE FROM GIAOVIEN WHERE MaGV=@MaGV
GO

-- =============================================
-- 2. QUẢN LÝ PHỤ HUYNH
-- =============================================

IF OBJECT_ID('sp_lay_phuhuynh_theo_sdt', 'P') IS NOT NULL DROP PROC sp_lay_phuhuynh_theo_sdt
GO
CREATE PROC sp_lay_phuhuynh_theo_sdt(@SDT VARCHAR(15))
AS
SELECT * FROM PHUHUYNH WHERE SDT = @SDT
GO

IF OBJECT_ID('sp_them_phuhuynh', 'P') IS NOT NULL DROP PROC sp_them_phuhuynh
GO
CREATE PROC sp_them_phuhuynh
(
    @MaPH CHAR(10), @HoTenPH NVARCHAR(50), @SDT VARCHAR(15), 
    @Email VARCHAR(50), @DiaChi NVARCHAR(100), @MoiQuanHe NVARCHAR(20),
    @NgheNghiep NVARCHAR(50)
)
AS
INSERT INTO PHUHUYNH(MaPH, HoTenPH, SDT, Email, DiaChi, MoiQuanHe, NgheNghiep)
VALUES(@MaPH, @HoTenPH, @SDT, @Email, @DiaChi, @MoiQuanHe, @NgheNghiep)
GO

IF OBJECT_ID('sp_sua_phuhuynh', 'P') IS NOT NULL DROP PROC sp_sua_phuhuynh
GO
CREATE PROC sp_sua_phuhuynh
(
    @MaPH CHAR(10), @HoTenPH NVARCHAR(50), @SDT VARCHAR(15), 
    @Email VARCHAR(50), @DiaChi NVARCHAR(100), @MoiQuanHe NVARCHAR(20),
    @NgheNghiep NVARCHAR(50)
)
AS
UPDATE PHUHUYNH
SET HoTenPH=@HoTenPH, SDT=@SDT, Email=@Email,
    DiaChi=@DiaChi, MoiQuanHe=@MoiQuanHe, NgheNghiep=@NgheNghiep
WHERE MaPH=@MaPH
GO

IF OBJECT_ID('sp_xoa_phuhuynh', 'P') IS NOT NULL DROP PROC sp_xoa_phuhuynh
GO
CREATE PROC sp_xoa_phuhuynh(@MaPH CHAR(10))
AS
DELETE FROM PHUHUYNH WHERE MaPH=@MaPH
GO

-- =============================================
-- 3. QUẢN LÝ HỌC SINH
-- =============================================

IF OBJECT_ID('sp_lay_ds_hocsinh', 'P') IS NOT NULL DROP PROC sp_lay_ds_hocsinh
GO
CREATE PROC sp_lay_ds_hocsinh
AS
SELECT 
    HS.MaHS, HS.HoTen, HS.NgaySinh, HS.GioiTinh, HS.DiaChi, HS.SDT, HS.Email, HS.TrangThai, 
    HS.MaLop, HS.MaPH,
    L.TenLop, 
    PH.HoTenPH, PH.SDT AS SDT_PH, PH.NgheNghiep, PH.MoiQuanHe, PH.DiaChi AS DiaChiPH
FROM HOCSINH HS
LEFT JOIN LOP L ON HS.MaLop = L.MaLop
LEFT JOIN PHUHUYNH PH ON HS.MaPH = PH.MaPH
GO

IF OBJECT_ID('sp_lay_ds_hocsinh_theo_lop', 'P') IS NOT NULL DROP PROC sp_lay_ds_hocsinh_theo_lop
GO
CREATE PROC sp_lay_ds_hocsinh_theo_lop(@MaLop CHAR(10))
AS
SELECT 
    HS.MaHS, HS.HoTen, HS.NgaySinh, HS.GioiTinh, HS.SDT, HS.TrangThai,
    PH.HoTenPH, PH.SDT AS SDT_PH
FROM HOCSINH HS
LEFT JOIN PHUHUYNH PH ON HS.MaPH = PH.MaPH
WHERE HS.MaLop = @MaLop
GO

IF OBJECT_ID('sp_timkiem_hocsinh', 'P') IS NOT NULL DROP PROC sp_timkiem_hocsinh
GO
CREATE PROC sp_timkiem_hocsinh(@TuKhoa NVARCHAR(50))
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
   OR L.TenLop LIKE '%' + @TuKhoa + '%'
GO

IF OBJECT_ID('sp_them_hocsinh', 'P') IS NOT NULL DROP PROC sp_them_hocsinh
GO
CREATE PROC sp_them_hocsinh
(
    @MaHS CHAR(10), @HoTen NVARCHAR(50), @NgaySinh DATE, @GioiTinh NVARCHAR(10),
    @DiaChi NVARCHAR(100), @SDT VARCHAR(15), @Email VARCHAR(50),
    @MaLop CHAR(10), @MaPH CHAR(10), @TrangThai NVARCHAR(20)
)
AS
INSERT INTO HOCSINH
VALUES(@MaHS, @HoTen, @NgaySinh, @GioiTinh, @DiaChi, @SDT, @Email, @MaLop, @MaPH, @TrangThai)
GO

IF OBJECT_ID('sp_sua_hocsinh', 'P') IS NOT NULL DROP PROC sp_sua_hocsinh
GO
CREATE PROC sp_sua_hocsinh
(
    @MaHS CHAR(10), @HoTen NVARCHAR(50), @NgaySinh DATE, @GioiTinh NVARCHAR(10),
    @DiaChi NVARCHAR(100), @SDT VARCHAR(15), @Email VARCHAR(50),
    @MaLop CHAR(10), @MaPH CHAR(10), @TrangThai NVARCHAR(20)
)
AS
UPDATE HOCSINH
SET HoTen=@HoTen, NgaySinh=@NgaySinh, GioiTinh=@GioiTinh,
    DiaChi=@DiaChi, SDT=@SDT, Email=@Email, 
    MaLop=@MaLop, MaPH=@MaPH, TrangThai=@TrangThai
WHERE MaHS=@MaHS
GO

IF OBJECT_ID('sp_xoa_hocsinh', 'P') IS NOT NULL DROP PROC sp_xoa_hocsinh
GO
CREATE PROC sp_xoa_hocsinh(@MaHS CHAR(10))
AS
DELETE FROM HOCSINH WHERE MaHS=@MaHS
GO

IF OBJECT_ID('sp_ThongKeHocSinhTheoKhoi', 'P') IS NOT NULL DROP PROC sp_ThongKeHocSinhTheoKhoi
GO
CREATE PROC sp_ThongKeHocSinhTheoKhoi
AS
SELECT L.Khoi, COUNT(H.MaHS) as SoLuong
FROM LOP L
JOIN HOCSINH H ON L.MaLop = H.MaLop
GROUP BY L.Khoi
ORDER BY L.Khoi ASC
GO

IF OBJECT_ID('sp_ThongKeHocSinhTheoLop', 'P') IS NOT NULL DROP PROC sp_ThongKeHocSinhTheoLop
GO
CREATE PROC sp_ThongKeHocSinhTheoLop
AS
SELECT L.TenLop, COUNT(H.MaHS) AS SoLuong
FROM LOP L      
LEFT JOIN HOCSINH H ON L.MaLop = H.MaLop
GROUP BY L.TenLop
ORDER BY L.TenLop ASC
GO

-- =============================================
-- 4. QUẢN LÝ MÔN HỌC
-- =============================================

IF OBJECT_ID('sp_timkiem_monhoc', 'P') IS NOT NULL DROP PROC sp_timkiem_monhoc
GO
CREATE PROC sp_timkiem_monhoc(@TuKhoa NVARCHAR(50))
AS
SELECT * FROM MONHOC 
WHERE MaMH LIKE '%' + @TuKhoa + '%' 
   OR TenMH LIKE N'%' + @TuKhoa + '%'
GO

IF OBJECT_ID('sp_them_monhoc', 'P') IS NOT NULL DROP PROC sp_them_monhoc
GO
CREATE PROC sp_them_monhoc(@MaMH CHAR(10), @TenMH NVARCHAR(30), @HeSo FLOAT)
AS
INSERT INTO MONHOC VALUES(@MaMH, @TenMH, @HeSo)
GO

IF OBJECT_ID('sp_sua_monhoc', 'P') IS NOT NULL DROP PROC sp_sua_monhoc
GO
CREATE PROC sp_sua_monhoc(@MaMH CHAR(10), @TenMH NVARCHAR(30), @HeSo FLOAT)
AS
UPDATE MONHOC SET TenMH=@TenMH, HeSo=@HeSo WHERE MaMH=@MaMH
GO

IF OBJECT_ID('sp_xoa_monhoc', 'P') IS NOT NULL DROP PROC sp_xoa_monhoc
GO
CREATE PROC sp_xoa_monhoc(@MaMH CHAR(10))
AS
DELETE FROM MONHOC WHERE MaMH=@MaMH
GO

-- =============================================
-- 5. QUẢN LÝ LỚP HỌC
-- =============================================

IF OBJECT_ID('sp_lay_ds_lop', 'P') IS NOT NULL DROP PROC sp_lay_ds_lop
GO
CREATE PROC sp_lay_ds_lop
AS
SELECT 
    L.MaLop, L.TenLop, L.Khoi, L.NamHoc, L.MaGV_CN, L.SiSoToiDa,
    GV.HoTenGV,
    (SELECT COUNT(*) FROM HOCSINH H WHERE H.MaLop = L.MaLop) AS SiSo
FROM LOP L
LEFT JOIN GIAOVIEN GV ON L.MaGV_CN = GV.MaGV
GO

IF OBJECT_ID('sp_timkiem_lop', 'P') IS NOT NULL DROP PROC sp_timkiem_lop
GO
CREATE PROC sp_timkiem_lop(@TuKhoa NVARCHAR(50))
AS
SELECT L.*, GV.HoTenGV 
FROM LOP L
LEFT JOIN GIAOVIEN GV ON L.MaGV_CN = GV.MaGV
WHERE L.MaLop LIKE '%' + @TuKhoa + '%' 
   OR L.TenLop LIKE N'%' + @TuKhoa + '%'
   OR GV.HoTenGV LIKE N'%' + @TuKhoa + '%'
GO

IF OBJECT_ID('sp_them_lop', 'P') IS NOT NULL DROP PROC sp_them_lop
GO
CREATE PROC sp_them_lop
(
    @MaLop CHAR(10), @TenLop NVARCHAR(20), @MaGV_CN CHAR(10), 
    @Khoi INT, @NamHoc NVARCHAR(20), @SiSoToiDa INT
)
AS
INSERT INTO LOP(MaLop, TenLop, MaGV_CN, Khoi, NamHoc, SiSoToiDa) 
VALUES(@MaLop, @TenLop, @MaGV_CN, @Khoi, @NamHoc, @SiSoToiDa)
GO

IF OBJECT_ID('sp_sua_lop', 'P') IS NOT NULL DROP PROC sp_sua_lop
GO
CREATE PROC sp_sua_lop
(
    @MaLop CHAR(10), @TenLop NVARCHAR(20), @MaGV_CN CHAR(10), 
    @Khoi INT, @NamHoc NVARCHAR(20), @SiSoToiDa INT
)
AS
UPDATE LOP 
SET TenLop=@TenLop, MaGV_CN=@MaGV_CN, Khoi=@Khoi, NamHoc=@NamHoc, SiSoToiDa=@SiSoToiDa
WHERE MaLop=@MaLop
GO

-- =============================================
-- 6. PHÂN CÔNG GIẢNG DẠY
-- =============================================

IF OBJECT_ID('sp_lay_ds_phancong', 'P') IS NOT NULL DROP PROC sp_lay_ds_phancong
GO
CREATE PROC sp_lay_ds_phancong
AS
SELECT PC.MaGV, GV.HoTenGV, PC.MaMH, MH.TenMH, PC.MaLop, L.TenLop, PC.NamHoc
FROM PHANCONG PC
JOIN GIAOVIEN GV ON PC.MaGV = GV.MaGV
JOIN MONHOC MH ON PC.MaMH = MH.MaMH
JOIN LOP L ON PC.MaLop = L.MaLop
GO

IF OBJECT_ID('sp_timkiem_phancong', 'P') IS NOT NULL DROP PROC sp_timkiem_phancong
GO
CREATE PROC sp_timkiem_phancong(@TuKhoa NVARCHAR(50))
AS
SELECT PC.MaGV, GV.HoTenGV, PC.MaMH, MH.TenMH, PC.MaLop, L.TenLop, PC.NamHoc
FROM PHANCONG PC
JOIN GIAOVIEN GV ON PC.MaGV = GV.MaGV
JOIN MONHOC MH ON PC.MaMH = MH.MaMH
JOIN LOP L ON PC.MaLop = L.MaLop
WHERE GV.HoTenGV LIKE N'%' + @TuKhoa + '%' 
   OR L.TenLop LIKE N'%' + @TuKhoa + '%'
   OR MH.TenMH LIKE N'%' + @TuKhoa + '%'
GO

IF OBJECT_ID('sp_kiemtra_phancong_trung', 'P') IS NOT NULL DROP PROC sp_kiemtra_phancong_trung
GO
CREATE PROC sp_kiemtra_phancong_trung(@MaMH CHAR(10), @MaLop CHAR(10), @NamHoc NVARCHAR(20))
AS
SELECT COUNT(*) FROM PHANCONG 
WHERE MaMH = @MaMH AND MaLop = @MaLop AND NamHoc = @NamHoc
GO

IF OBJECT_ID('sp_them_phancong', 'P') IS NOT NULL DROP PROC sp_them_phancong
GO
CREATE PROC sp_them_phancong
(@MaGV CHAR(10), @MaMH CHAR(10), @MaLop CHAR(10), @NamHoc NVARCHAR(20))
AS
INSERT INTO PHANCONG(MaGV, MaMH, MaLop, NamHoc) VALUES(@MaGV, @MaMH, @MaLop, @NamHoc)
GO

IF OBJECT_ID('sp_xoa_phancong', 'P') IS NOT NULL DROP PROC sp_xoa_phancong
GO
CREATE PROC sp_xoa_phancong
(@MaGV CHAR(10), @MaMH CHAR(10), @MaLop CHAR(10), @NamHoc NVARCHAR(20))
AS
DELETE FROM PHANCONG 
WHERE MaGV=@MaGV AND MaMH=@MaMH AND MaLop=@MaLop AND NamHoc=@NamHoc
GO

-- =============================================
-- 7. QUẢN LÝ ĐIỂM (LOGIC CHÍNH)
-- =============================================

IF OBJECT_ID('sp_lay_ds_diem_lop', 'P') IS NOT NULL DROP PROC sp_lay_ds_diem_lop
GO
CREATE PROC sp_lay_ds_diem_lop
(
    @MaLop CHAR(10), @MaMH CHAR(10), @HocKy TINYINT, @NamHoc NVARCHAR(20)
)
AS
SELECT 
    HS.MaHS, HS.HoTen, D.DiemMieng, D.Diem15Phut, D.Diem1Tiet, D.DiemThi,
    CASE 
        WHEN D.DiemMieng IS NOT NULL AND D.Diem15Phut IS NOT NULL AND D.Diem1Tiet IS NOT NULL AND D.DiemThi IS NOT NULL
        THEN ROUND((D.DiemMieng + D.Diem15Phut + (D.Diem1Tiet * 2) + (D.DiemThi * 3)) / 7, 2)
        ELSE NULL 
    END AS DiemTB
FROM HOCSINH HS
LEFT JOIN DIEM D ON HS.MaHS = D.MaHS AND D.MaMH = @MaMH AND D.HocKy = @HocKy AND D.NamHoc = @NamHoc
WHERE HS.MaLop = @MaLop
ORDER BY HS.HoTen ASC
GO

IF OBJECT_ID('sp_luu_diem', 'P') IS NOT NULL DROP PROC sp_luu_diem
GO
CREATE PROC sp_luu_diem
(
    @MaHS CHAR(10), @MaMH CHAR(10), @HocKy TINYINT, @NamHoc NVARCHAR(20),
    @DiemMieng FLOAT, @Diem15 FLOAT, @Diem1Tiet FLOAT, @DiemThi FLOAT,
    @MaGV_DangNhap VARCHAR(50) = NULL
)
AS
BEGIN
    -- B1: Xác định Mã Giáo Viên
    DECLARE @RealMaGV CHAR(10) = NULL;

    IF @MaGV_DangNhap IS NOT NULL
    BEGIN
        -- Nếu là Quản trị viên thì bỏ qua check
        IF EXISTS (SELECT * FROM TAIKHOAN WHERE TenDangNhap = @MaGV_DangNhap AND VaiTro = 'QuanTri')
        BEGIN
            SET @RealMaGV = NULL; 
        END
        ELSE
        BEGIN
            -- Lấy MaGV từ tài khoản
            SELECT @RealMaGV = MaGV FROM TAIKHOAN WHERE TenDangNhap = @MaGV_DangNhap
            -- Nếu nhập trực tiếp mã GV
            IF @RealMaGV IS NULL SET @RealMaGV = @MaGV_DangNhap 
        END
    END

    -- B2: Kiểm tra phân quyền (Nếu không phải Admin)
    IF @RealMaGV IS NOT NULL
    BEGIN
        DECLARE @MaLopHocSinh CHAR(10)
        SELECT @MaLopHocSinh = MaLop FROM HOCSINH WHERE MaHS = @MaHS

        IF NOT EXISTS (SELECT * FROM PHANCONG WHERE MaGV = @RealMaGV AND MaMH = @MaMH AND MaLop = @MaLopHocSinh AND NamHoc = @NamHoc)
        BEGIN
            RAISERROR(N'Lỗi bảo mật: Bạn chưa được phân công dạy môn này cho lớp này!', 16, 1)
            RETURN
        END
    END

    -- B3: Lưu hoặc Cập nhật điểm
    IF EXISTS (SELECT * FROM DIEM WHERE MaHS=@MaHS AND MaMH=@MaMH AND HocKy=@HocKy AND NamHoc=@NamHoc)
    BEGIN
        UPDATE DIEM 
        SET DiemMieng=@DiemMieng, Diem15Phut=@Diem15, Diem1Tiet=@Diem1Tiet, DiemThi=@DiemThi
        WHERE MaHS=@MaHS AND MaMH=@MaMH AND HocKy=@HocKy AND NamHoc=@NamHoc
    END
    ELSE
    BEGIN
        INSERT INTO DIEM(MaHS, MaMH, HocKy, NamHoc, DiemMieng, Diem15Phut, Diem1Tiet, DiemThi)
        VALUES(@MaHS, @MaMH, @HocKy, @NamHoc, @DiemMieng, @Diem15, @Diem1Tiet, @DiemThi)
    END
END
GO

IF OBJECT_ID('sp_xoa_diem', 'P') IS NOT NULL DROP PROC sp_xoa_diem
GO
CREATE PROC sp_xoa_diem(@MaHS CHAR(10),@MaMH CHAR(10),@HocKy TINYINT,@NamHoc NVARCHAR(20))
AS
DELETE FROM DIEM WHERE MaHS=@MaHS AND MaMH=@MaMH AND HocKy=@HocKy AND NamHoc=@NamHoc
GO

-- =============================================
-- 8. HẠNH KIỂM & KẾT QUẢ
-- =============================================

IF OBJECT_ID('sp_lay_ds_hanhkiem', 'P') IS NOT NULL DROP PROC sp_lay_ds_hanhkiem
GO
CREATE PROC sp_lay_ds_hanhkiem(@MaLop CHAR(10), @HocKy TINYINT, @NamHoc NVARCHAR(20))
AS
SELECT 
    HS.MaHS, HS.HoTen, HK.HocKy, HK.NamHoc, HK.XepLoai, HK.NhanXet
FROM HOCSINH HS
LEFT JOIN HANHKIEM HK ON HS.MaHS = HK.MaHS AND HK.HocKy = @HocKy AND HK.NamHoc = @NamHoc
WHERE HS.MaLop = @MaLop
GO

IF OBJECT_ID('sp_them_hanhkiem', 'P') IS NOT NULL DROP PROC sp_them_hanhkiem
GO
CREATE PROC sp_them_hanhkiem
(@MaHS CHAR(10), @HocKy TINYINT, @NamHoc NVARCHAR(20), @XepLoai NVARCHAR(20), @NhanXet NVARCHAR(200))
AS
INSERT INTO HANHKIEM (MaHS, HocKy, NamHoc, XepLoai, NhanXet)
VALUES (@MaHS, @HocKy, @NamHoc, @XepLoai, @NhanXet)
GO

IF OBJECT_ID('sp_sua_hanhkiem', 'P') IS NOT NULL DROP PROC sp_sua_hanhkiem
GO
CREATE PROC sp_sua_hanhkiem
(@MaHS CHAR(10), @HocKy TINYINT, @NamHoc NVARCHAR(20), @XepLoai NVARCHAR(20), @NhanXet NVARCHAR(200))
AS
UPDATE HANHKIEM SET XepLoai = @XepLoai, NhanXet = @NhanXet
WHERE MaHS = @MaHS AND HocKy = @HocKy AND NamHoc = @NamHoc
GO

IF OBJECT_ID('sp_xoa_hanhkiem', 'P') IS NOT NULL DROP PROC sp_xoa_hanhkiem
GO
CREATE PROC sp_xoa_hanhkiem(@MaHS CHAR(10), @HocKy TINYINT, @NamHoc NVARCHAR(20))
AS
DELETE FROM HANHKIEM WHERE MaHS = @MaHS AND HocKy = @HocKy AND NamHoc = @NamHoc
GO

IF OBJECT_ID('sp_lay_ds_tongket', 'P') IS NOT NULL DROP PROC sp_lay_ds_tongket
GO
CREATE PROC sp_lay_ds_tongket(@MaLop CHAR(10), @NamHoc NVARCHAR(20))
AS
BEGIN
    WITH BangDiemTB AS (
        SELECT MaHS, AVG(DiemTB) as DTB_Nam FROM DIEM WHERE NamHoc = @NamHoc GROUP BY MaHS
    ),
    BangHanhKiem AS (
        SELECT MaHS, XepLoai FROM HANHKIEM WHERE NamHoc = @NamHoc AND HocKy = 2
        UNION
        SELECT MaHS, XepLoai FROM HANHKIEM 
        WHERE NamHoc = @NamHoc AND HocKy = 1 AND MaHS NOT IN (SELECT MaHS FROM HANHKIEM WHERE NamHoc = @NamHoc AND HocKy = 2)
    )
    SELECT 
        HS.MaHS, HS.HoTen, HS.NgaySinh,
        ROUND(ISNULL(D.DTB_Nam, 0), 2) AS DTB_Nam,
        ISNULL(HK.XepLoai, N'Chưa xếp') AS HanhKiem,
        CASE 
            WHEN D.DTB_Nam >= 8.0 THEN N'Giỏi'
            WHEN D.DTB_Nam >= 6.5 THEN N'Khá'
            WHEN D.DTB_Nam >= 5.0 THEN N'Trung Bình'
            WHEN D.DTB_Nam >= 3.5 THEN N'Yếu'
            ELSE N'Kém'
        END AS HocLuc,
        KQ.KetQua AS KetQuaChinhThuc 
    FROM HOCSINH HS
    LEFT JOIN BangDiemTB D ON HS.MaHS = D.MaHS
    LEFT JOIN BangHanhKiem HK ON HS.MaHS = HK.MaHS
    LEFT JOIN KETQUA KQ ON HS.MaHS = KQ.MaHS AND KQ.NamHoc = @NamHoc
    WHERE HS.MaLop = @MaLop
END
GO

IF OBJECT_ID('sp_luu_ketqua', 'P') IS NOT NULL DROP PROC sp_luu_ketqua
GO
CREATE PROC sp_luu_ketqua
(@MaHS CHAR(10), @NamHoc NVARCHAR(20), @DTB_Nam FLOAT, @XepLoaiHocLuc NVARCHAR(20), @XepLoaiHanhKiem NVARCHAR(20), @KetQua NVARCHAR(30))
AS
BEGIN
    IF EXISTS (SELECT 1 FROM KETQUA WHERE MaHS = @MaHS AND NamHoc = @NamHoc)
        UPDATE KETQUA
        SET DTB_Nam = @DTB_Nam, XepLoaiHocLuc = @XepLoaiHocLuc, XepLoaiHanhKiem = @XepLoaiHanhKiem, KetQua = @KetQua
        WHERE MaHS = @MaHS AND NamHoc = @NamHoc
    ELSE
        INSERT INTO KETQUA(MaHS, NamHoc, DTB_Nam, XepLoaiHocLuc, XepLoaiHanhKiem, KetQua)
        VALUES(@MaHS, @NamHoc, @DTB_Nam, @XepLoaiHocLuc, @XepLoaiHanhKiem, @KetQua)
END
GO

IF OBJECT_ID('sp_thongke_hocluc', 'P') IS NOT NULL DROP PROC sp_thongke_hocluc
GO
CREATE PROC sp_thongke_hocluc(@NamHoc NVARCHAR(20))
AS
SELECT ISNULL(XepLoaiHocLuc, N'Chưa xếp') as Nhan, COUNT(*) as SoLuong
FROM KETQUA WHERE NamHoc = @NamHoc GROUP BY XepLoaiHocLuc
GO

IF OBJECT_ID('sp_thongke_hanhkiem', 'P') IS NOT NULL DROP PROC sp_thongke_hanhkiem
GO
CREATE PROC sp_thongke_hanhkiem(@NamHoc NVARCHAR(20))
AS
SELECT ISNULL(XepLoaiHanhKiem, N'Chưa xếp') as Nhan, COUNT(*) as SoLuong
FROM KETQUA WHERE NamHoc = @NamHoc GROUP BY XepLoaiHanhKiem
GO

-- =============================================
-- 9. QUẢN LÝ TÀI KHOẢN
-- =============================================

IF OBJECT_ID('sp_kiemtradangnhap', 'P') IS NOT NULL DROP PROC sp_kiemtradangnhap
GO
CREATE PROC sp_kiemtradangnhap
(@TenDangNhap VARCHAR(30), @MatKhau VARCHAR(255), @VaiTro NVARCHAR(20))
AS
SELECT COUNT(*) FROM TAIKHOAN 
WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhau AND VaiTro = @VaiTro
GO

IF OBJECT_ID('sp_lay_ds_taikhoan', 'P') IS NOT NULL DROP PROC sp_lay_ds_taikhoan
GO
CREATE PROC sp_lay_ds_taikhoan
AS
SELECT 
    TK.TenDangNhap, TK.MatKhau, TK.VaiTro, TK.MaGV, GV.HoTenGV, TK.MaHS, HS.HoTen AS TenHS
FROM TAIKHOAN TK
LEFT JOIN GIAOVIEN GV ON TK.MaGV = GV.MaGV
LEFT JOIN HOCSINH HS ON TK.MaHS = HS.MaHS
GO

IF OBJECT_ID('sp_timkiem_taikhoan', 'P') IS NOT NULL DROP PROC sp_timkiem_taikhoan
GO
CREATE PROC sp_timkiem_taikhoan(@TuKhoa NVARCHAR(50))
AS
SELECT 
    TK.TenDangNhap, TK.MatKhau, TK.VaiTro, TK.MaGV, GV.HoTenGV, TK.MaHS, HS.HoTen AS TenHS
FROM TAIKHOAN TK
LEFT JOIN GIAOVIEN GV ON TK.MaGV = GV.MaGV
LEFT JOIN HOCSINH HS ON TK.MaHS = HS.MaHS
WHERE TK.TenDangNhap LIKE '%' + @TuKhoa + '%'
   OR GV.HoTenGV LIKE N'%' + @TuKhoa + '%'
   OR HS.HoTen LIKE N'%' + @TuKhoa + '%'
GO

IF OBJECT_ID('sp_them_taikhoan', 'P') IS NOT NULL DROP PROC sp_them_taikhoan
GO
CREATE PROC sp_them_taikhoan
(@TenDangNhap VARCHAR(30), @MatKhau VARCHAR(255), @VaiTro NVARCHAR(20), @MaGV CHAR(10) = NULL, @MaHS CHAR(10) = NULL)
AS
INSERT INTO TAIKHOAN(TenDangNhap, MatKhau, VaiTro, MaGV, MaHS)
VALUES(@TenDangNhap, @MatKhau, @VaiTro, @MaGV, @MaHS)
GO

IF OBJECT_ID('sp_sua_taikhoan', 'P') IS NOT NULL DROP PROC sp_sua_taikhoan
GO
CREATE PROC sp_sua_taikhoan
(@TenDangNhap VARCHAR(30), @MatKhau VARCHAR(255), @VaiTro NVARCHAR(20), @MaGV CHAR(10) = NULL, @MaHS CHAR(10) = NULL)
AS
UPDATE TAIKHOAN
SET MatKhau = @MatKhau, VaiTro = @VaiTro, MaGV = @MaGV, MaHS = @MaHS
WHERE TenDangNhap = @TenDangNhap
GO

IF OBJECT_ID('sp_xoa_taikhoan', 'P') IS NOT NULL DROP PROC sp_xoa_taikhoan
GO
CREATE PROC sp_xoa_taikhoan(@TenDangNhap VARCHAR(30))
AS
DELETE FROM TAIKHOAN WHERE TenDangNhap = @TenDangNhap
GO

-- =============================================
-- 10. BÁO CÁO (CRYSTAL REPORT)
-- =============================================

IF OBJECT_ID('sp_report_danhsachlop', 'P') IS NOT NULL DROP PROC sp_report_danhsachlop
GO
CREATE PROC sp_report_danhsachlop(@MaLop CHAR(10))
AS
SELECT 
    HS.MaHS, HS.HoTen, HS.GioiTinh, HS.NgaySinh, HS.SDT, HS.DiaChi, L.TenLop 
FROM HOCSINH HS
INNER JOIN LOP L ON HS.MaLop = L.MaLop
WHERE HS.MaLop = @MaLop
GO

IF OBJECT_ID('sp_report_bangdiemmon', 'P') IS NOT NULL DROP PROC sp_report_bangdiemmon
GO
CREATE PROC sp_report_bangdiemmon(@MaLop CHAR(10), @MaMH CHAR(10), @HocKy TINYINT, @NamHoc NVARCHAR(20))
AS
SELECT 
    HS.MaHS, HS.HoTen, L.TenLop, MH.TenMH, D.HocKy, D.NamHoc,
    D.DiemMieng, D.Diem15Phut, D.Diem1Tiet, D.DiemThi, D.DiemTB
FROM HOCSINH HS
JOIN DIEM D ON HS.MaHS = D.MaHS
JOIN LOP L ON HS.MaLop = L.MaLop
JOIN MONHOC MH ON D.MaMH = MH.MaMH
WHERE HS.MaLop = @MaLop AND D.MaMH = @MaMH AND D.HocKy = @HocKy AND D.NamHoc = @NamHoc
GO

IF OBJECT_ID('sp_report_phieulienlac', 'P') IS NOT NULL DROP PROC sp_report_phieulienlac
GO
CREATE PROC sp_report_phieulienlac(@MaHS CHAR(10), @HocKy TINYINT, @NamHoc NVARCHAR(20))
AS
SELECT 
    HS.MaHS, HS.HoTen AS TenHS, HS.NgaySinh, L.TenLop, GV.HoTenGV AS TenGVCN,
    MH.TenMH, D.DiemMieng, D.Diem15Phut, D.Diem1Tiet, D.DiemThi, D.DiemTB,
    ISNULL(HK.XepLoai, N'Chưa xếp') AS HanhKiem,
    ISNULL(HK.NhanXet, N'Chưa có nhận xét') AS NhanXet
FROM HOCSINH HS
INNER JOIN LOP L ON HS.MaLop = L.MaLop
INNER JOIN GIAOVIEN GV ON L.MaGV_CN = GV.MaGV
INNER JOIN DIEM D ON HS.MaHS = D.MaHS
INNER JOIN MONHOC MH ON D.MaMH = MH.MaMH
LEFT JOIN HANHKIEM HK ON HS.MaHS = HK.MaHS AND HK.HocKy = @HocKy AND HK.NamHoc = @NamHoc
WHERE HS.MaHS = @MaHS AND D.HocKy = @HocKy AND D.NamHoc = @NamHoc
GO

IF OBJECT_ID('sp_report_phieulienlac') IS NOT NULL DROP PROC sp_report_phieulienlac
GO
USE QuanLyHocSinhPTCap3;
GO
EXEC sp_report_phieulienlac 
    @MaHS = 'A1', 
    @NamHoc = '2025-2026';
GO
CREATE PROC sp_report_phieulienlac
    @MaHS CHAR(10),
    @NamHoc NVARCHAR(20)
AS
BEGIN
    SELECT 
        -- 1. Thêm cột Năm học để hiển thị lên tiêu đề Report
        @NamHoc AS NamHoc,

        -- 2. Thông tin chung
        HS.MaHS, 
        HS.HoTen, 
        HS.NgaySinh, -- Thêm ngày sinh nếu cần
        L.TenLop, 
        GV.HoTenGV AS GVCN,

        -- 3. Thông tin Môn học
        MH.TenMH,
        
        -- 4. Lấy điểm TB Học kỳ 1
        (SELECT DiemTB FROM DIEM d1 
         WHERE d1.MaHS = HS.MaHS 
           AND d1.MaMH = MH.MaMH 
           AND d1.HocKy = 1 
           AND d1.NamHoc = @NamHoc) AS DiemHK1,
        
        -- 5. Lấy điểm TB Học kỳ 2
        (SELECT DiemTB FROM DIEM d2 
         WHERE d2.MaHS = HS.MaHS 
           AND d2.MaMH = MH.MaMH 
           AND d2.HocKy = 2 
           AND d2.NamHoc = @NamHoc) AS DiemHK2,
        
        -- 6. Tính điểm Cả năm: (HK1 + HK2*2) / 3
        ROUND(
            (
                ISNULL((SELECT DiemTB FROM DIEM d1 WHERE d1.MaHS = HS.MaHS AND d1.MaMH = MH.MaMH AND d1.HocKy = 1 AND d1.NamHoc = @NamHoc), 0) 
                + 
                ISNULL((SELECT DiemTB FROM DIEM d2 WHERE d2.MaHS = HS.MaHS AND d2.MaMH = MH.MaMH AND d2.HocKy = 2 AND d2.NamHoc = @NamHoc), 0) * 2
            ) / 3.0, 1
        ) AS DiemCaNam,

        -- 7. Thông tin Xếp loại cuối năm
        KQ.XepLoaiHocLuc, 
        KQ.XepLoaiHanhKiem,
        KQ.KetQua AS NhanXet -- Lấy cột Kết quả làm nhận xét (Lên lớp/Ở lại)

    FROM HOCSINH HS
    JOIN LOP L ON HS.MaLop = L.MaLop
    LEFT JOIN GIAOVIEN GV ON L.MaGV_CN = GV.MaGV
    -- Cross Join để lấy danh sách tất cả môn học (tránh trường hợp HS chưa có điểm môn đó thì k hiện)
    CROSS JOIN MONHOC MH 
    LEFT JOIN KETQUA KQ ON HS.MaHS = KQ.MaHS AND KQ.NamHoc = @NamHoc
    
    WHERE HS.MaHS = @MaHS
END
GO

USE QuanLyHocSinhPTCap3;
GO

-- =============================================
-- PHẦN 1: THỦ TỤC CHO TRANG CHỦ (DASHBOARD)
-- =============================================

-- 1. Đếm tổng số giáo viên
IF OBJECT_ID('sp_LayTongGiaoVien', 'P') IS NOT NULL DROP PROC sp_LayTongGiaoVien;
GO
CREATE PROC sp_LayTongGiaoVien
AS
    SELECT COUNT(*) FROM GIAOVIEN
    -- Có thể thêm điều kiện: WHERE TrangThai = N'Đang dạy'
GO

-- 2. Đếm tổng số học sinh
IF OBJECT_ID('sp_LayTongHocSinh', 'P') IS NOT NULL DROP PROC sp_LayTongHocSinh;
GO
CREATE PROC sp_LayTongHocSinh
AS
    SELECT COUNT(*) FROM HOCSINH
    -- Có thể thêm điều kiện: WHERE TrangThai = N'Đang học'
GO

-- 3. Đếm tổng số lớp học
IF OBJECT_ID('sp_LayTongLop', 'P') IS NOT NULL DROP PROC sp_LayTongLop;
GO
CREATE PROC sp_LayTongLop
AS
    SELECT COUNT(*) FROM LOP
GO

-- 4. Lấy sĩ số từng lớp để vẽ biểu đồ
IF OBJECT_ID('sp_LaySiSoLop', 'P') IS NOT NULL DROP PROC sp_LaySiSoLop;
GO
CREATE PROC sp_LaySiSoLop
AS
    SELECT 
        l.TenLop, 
        SUM(CASE WHEN hs.GioiTinh = N'Nam' THEN 1 ELSE 0 END) AS SoNam,
        SUM(CASE WHEN hs.GioiTinh = N'Nữ' THEN 1 ELSE 0 END) AS SoNu
    FROM LOP l
    LEFT JOIN HOCSINH hs ON l.MaLop = hs.MaLop
    GROUP BY l.TenLop, l.Khoi
    ORDER BY l.Khoi ASC, l.TenLop ASC
GO

-- =============================================
-- PHẦN 2: THỦ TỤC CHO QUẢN LÝ TÀI KHOẢN (Theo code bạn cung cấp)
-- =============================================

-- 1. Kiểm tra đăng nhập
IF OBJECT_ID('sp_kiemtradangnhap', 'P') IS NOT NULL DROP PROC sp_kiemtradangnhap;
GO
CREATE PROC sp_kiemtradangnhap
    @TenDangNhap VARCHAR(30),
    @MatKhau VARCHAR(255),
    @VaiTro NVARCHAR(20)
AS
    SELECT COUNT(*) FROM TAIKHOAN 
    WHERE TenDangNhap = @TenDangNhap 
      AND MatKhau = @MatKhau 
      AND VaiTro = @VaiTro
GO

-- 2. Lấy danh sách tài khoản
IF OBJECT_ID('sp_lay_ds_taikhoan', 'P') IS NOT NULL DROP PROC sp_lay_ds_taikhoan;
GO
CREATE PROC sp_lay_ds_taikhoan
AS
    SELECT * FROM TAIKHOAN
GO

-- 3. Thêm tài khoản
IF OBJECT_ID('sp_them_taikhoan', 'P') IS NOT NULL DROP PROC sp_them_taikhoan;
GO
CREATE PROC sp_them_taikhoan
    @TenDangNhap VARCHAR(30),
    @MatKhau VARCHAR(255),
    @VaiTro NVARCHAR(20),
    @MaGV CHAR(10) = NULL,
    @MaHS CHAR(10) = NULL
AS
    INSERT INTO TAIKHOAN (TenDangNhap, MatKhau, VaiTro, MaGV, MaHS)
    VALUES (@TenDangNhap, @MatKhau, @VaiTro, @MaGV, @MaHS)
GO

-- 4. Sửa tài khoản (Cập nhật mật khẩu hoặc vai trò)
IF OBJECT_ID('sp_sua_taikhoan', 'P') IS NOT NULL DROP PROC sp_sua_taikhoan;
GO
CREATE PROC sp_sua_taikhoan
    @TenDangNhap VARCHAR(30),
    @MatKhau VARCHAR(255),
    @VaiTro NVARCHAR(20),
    @MaGV CHAR(10) = NULL,
    @MaHS CHAR(10) = NULL
AS
    UPDATE TAIKHOAN
    SET MatKhau = @MatKhau,
        VaiTro = @VaiTro,
        MaGV = @MaGV,
        MaHS = @MaHS
    WHERE TenDangNhap = @TenDangNhap
GO

-- 5. Xóa tài khoản
IF OBJECT_ID('sp_xoa_taikhoan', 'P') IS NOT NULL DROP PROC sp_xoa_taikhoan;
GO
CREATE PROC sp_xoa_taikhoan
    @TenDangNhap VARCHAR(30)
AS
    DELETE FROM TAIKHOAN WHERE TenDangNhap = @TenDangNhap
GO

-- 6. Tìm kiếm tài khoản
IF OBJECT_ID('sp_timkiem_taikhoan', 'P') IS NOT NULL DROP PROC sp_timkiem_taikhoan;
GO
CREATE PROC sp_timkiem_taikhoan
    @TuKhoa NVARCHAR(50)
AS
    SELECT * FROM TAIKHOAN
    WHERE TenDangNhap LIKE '%' + @TuKhoa + '%' 
       OR VaiTro LIKE '%' + @TuKhoa + '%'
GO



-- 1. PROC LẤY DANH SÁCH LỚP THEO NĂM HỌC
IF OBJECT_ID('sp_lay_ds_lop_theo_nam', 'P') IS NOT NULL DROP PROC sp_lay_ds_lop_theo_nam
GO
CREATE PROC sp_lay_ds_lop_theo_nam
    @NamHoc NVARCHAR(20)
AS
    SELECT MaLop, TenLop 
    FROM LOP 
    WHERE NamHoc = @NamHoc
    ORDER BY TenLop ASC
GO

-- 2. PROC LẤY THÔNG TIN HỌC SINH TỪ TÀI KHOẢN (USER)
IF OBJECT_ID('sp_lay_thongtin_hs_tu_user', 'P') IS NOT NULL DROP PROC sp_lay_thongtin_hs_tu_user
GO
CREATE PROC sp_lay_thongtin_hs_tu_user
    @TenDangNhap VARCHAR(30)
AS
    SELECT HS.*, L.TenLop, PH.HoTenPH, PH.SDT AS SDT_PH
    FROM TAIKHOAN TK
    JOIN HOCSINH HS ON TK.MaHS = HS.MaHS
    LEFT JOIN LOP L ON HS.MaLop = L.MaLop
    LEFT JOIN PHUHUYNH PH ON HS.MaPH = PH.MaPH
    WHERE TK.TenDangNhap = @TenDangNhap
GO

-- 3. PROC TRA CỨU ĐIỂM CÁ NHÂN
IF OBJECT_ID('sp_tracuu_diem_canhan', 'P') IS NOT NULL DROP PROC sp_tracuu_diem_canhan
GO
CREATE PROC sp_tracuu_diem_canhan
    @TenDangNhap VARCHAR(30),
    @HocKy TINYINT,
    @NamHoc NVARCHAR(20)
AS
    SELECT 
        MH.TenMH,
        D.DiemMieng, 
        D.Diem15Phut, 
        D.Diem1Tiet, 
        D.DiemThi,
        -- Tự tính điểm TB
        ROUND((D.DiemMieng + D.Diem15Phut + D.Diem1Tiet * 2 + D.DiemThi * 3) / 7, 2) AS DiemTB
    FROM TAIKHOAN TK
    JOIN HOCSINH HS ON TK.MaHS = HS.MaHS
    JOIN DIEM D ON HS.MaHS = D.MaHS
    JOIN MONHOC MH ON D.MaMH = MH.MaMH
    WHERE TK.TenDangNhap = @TenDangNhap
      AND D.HocKy = @HocKy
      AND D.NamHoc = @NamHoc
GO


USE QuanLyHocSinhPTCap3;
GO

-- Xóa thủ tục cũ nếu tồn tại để tạo mới
IF OBJECT_ID('sp_lay_ds_diem_lop', 'P') IS NOT NULL 
    DROP PROC sp_lay_ds_diem_lop
GO

-- Tạo lại thủ tục với LEFT JOIN chuẩn và xử lý khoảng trắng
CREATE PROC sp_lay_ds_diem_lop
(
    @MaLop CHAR(10), 
    @MaMH CHAR(10), 
    @HocKy TINYINT, 
    @NamHoc NVARCHAR(20)
)
AS
BEGIN
    -- Dùng LTRIM(RTRIM()) để cắt khoảng trắng thừa nếu có
    SET @NamHoc = LTRIM(RTRIM(@NamHoc));
    SET @MaMH = LTRIM(RTRIM(@MaMH));

    SELECT 
        HS.MaHS, 
        HS.HoTen, 
        D.DiemMieng, 
        D.Diem15Phut, 
        D.Diem1Tiet, 
        D.DiemThi,
        -- Tính điểm trung bình (Chỉ tính khi có đủ các đầu điểm, tránh lỗi chia null)
        CASE 
            WHEN D.DiemMieng IS NOT NULL 
                 AND D.Diem15Phut IS NOT NULL 
                 AND D.Diem1Tiet IS NOT NULL 
                 AND D.DiemThi IS NOT NULL
            THEN ROUND((D.DiemMieng + D.Diem15Phut + (D.Diem1Tiet * 2) + (D.DiemThi * 3)) / 7, 2)
            ELSE NULL 
        END AS DiemTB
    FROM HOCSINH HS
    -- LEFT JOIN: Lấy tất cả học sinh của lớp, dù chưa có điểm vẫn hiện tên
    LEFT JOIN DIEM D 
        ON HS.MaHS = D.MaHS 
        AND D.MaMH = @MaMH 
        AND D.HocKy = @HocKy 
        AND LTRIM(RTRIM(D.NamHoc)) = @NamHoc -- Quan trọng: Khớp chuỗi năm học chính xác
    WHERE HS.MaLop = @MaLop
    ORDER BY HS.HoTen ASC;
END
GO


-- 1. Thủ tục lấy danh sách phân công THEO NĂM (Mới)
IF OBJECT_ID('sp_lay_ds_phancong_theo_nam', 'P') IS NOT NULL DROP PROC sp_lay_ds_phancong_theo_nam
GO
CREATE PROC sp_lay_ds_phancong_theo_nam
    @NamHoc NVARCHAR(20)
AS
BEGIN
    SET @NamHoc = LTRIM(RTRIM(@NamHoc)); -- Xử lý khoảng trắng thừa
    SELECT PC.MaGV, GV.HoTenGV, PC.MaMH, MH.TenMH, PC.MaLop, L.TenLop, PC.NamHoc
    FROM PHANCONG PC
    JOIN GIAOVIEN GV ON PC.MaGV = GV.MaGV
    JOIN MONHOC MH ON PC.MaMH = MH.MaMH
    JOIN LOP L ON PC.MaLop = L.MaLop
    WHERE PC.NamHoc = @NamHoc
END
GO

-- 2. Thủ tục lấy danh sách Lớp THEO NĂM (Để đổ vào ComboBox Lớp)
-- Nếu bạn chưa có thủ tục này ở bài trước thì chạy đoạn này
IF OBJECT_ID('sp_lay_ds_lop_theo_nam', 'P') IS NOT NULL DROP PROC sp_lay_ds_lop_theo_nam
GO
CREATE PROC sp_lay_ds_lop_theo_nam
    @NamHoc NVARCHAR(20)
AS
    SET @NamHoc = LTRIM(RTRIM(@NamHoc));
    SELECT MaLop, TenLop 
    FROM LOP 
    WHERE NamHoc = @NamHoc
GO


-- 1. Cập nhật thủ tục tính Kết Quả Cuối Năm (Quan trọng: Sửa công thức tính điểm)
IF OBJECT_ID('sp_lay_ds_tongket', 'P') IS NOT NULL DROP PROC sp_lay_ds_tongket
GO
CREATE PROC sp_lay_ds_tongket(@MaLop CHAR(10), @NamHoc NVARCHAR(20))
AS
BEGIN
    SET @NamHoc = LTRIM(RTRIM(@NamHoc)); -- Xử lý khoảng trắng thừa

    -- B1: Tính ĐTB Môn Cả Năm cho từng môn (HK2 hệ số 2)
    WITH DiemTheoMon AS (
        SELECT 
            MaHS, MaMH,
            MAX(CASE WHEN HocKy = 1 THEN DiemTB END) AS HK1,
            MAX(CASE WHEN HocKy = 2 THEN DiemTB END) AS HK2
        FROM DIEM
        WHERE NamHoc = @NamHoc
        GROUP BY MaHS, MaMH
    ),
    DiemTBMonCaNam AS (
        SELECT 
            MaHS,
            CASE 
                -- Nếu có đủ 2 học kỳ: (HK1 + HK2*2) / 3
                WHEN HK1 IS NOT NULL AND HK2 IS NOT NULL THEN (HK1 + HK2 * 2) / 3
                -- Nếu chỉ có HK2 (hiếm): Lấy HK2
                WHEN HK2 IS NOT NULL THEN HK2 
                -- Nếu chỉ có HK1: Tạm tính bằng HK1
                ELSE HK1 
            END AS TB_Mon
        FROM DiemTheoMon
    ),
    -- B2: Tính ĐTB Tổng Kết Năm (Trung bình cộng của các môn)
    DiemTongKetNam AS (
        SELECT MaHS, AVG(TB_Mon) as DTB_Nam
        FROM DiemTBMonCaNam
        GROUP BY MaHS
    ),
    -- B3: Lấy Hạnh kiểm (Ưu tiên HK2, nếu chưa có lấy HK1)
    BangHanhKiem AS (
        SELECT MaHS, XepLoai FROM HANHKIEM WHERE NamHoc = @NamHoc AND HocKy = 2
        UNION
        SELECT MaHS, XepLoai FROM HANHKIEM 
        WHERE NamHoc = @NamHoc AND HocKy = 1 
        AND MaHS NOT IN (SELECT MaHS FROM HANHKIEM WHERE NamHoc = @NamHoc AND HocKy = 2)
    )

    -- B4: Kết hợp thông tin hiển thị
    SELECT 
        HS.MaHS, HS.HoTen, HS.NgaySinh,
        ROUND(ISNULL(D.DTB_Nam, 0), 2) AS DTB_Nam,
        ISNULL(HK.XepLoai, N'Chưa xếp') AS HanhKiem,
        -- Xếp loại học lực tự động dựa trên ĐTB Năm
        CASE 
            WHEN D.DTB_Nam >= 8.0 THEN N'Giỏi'
            WHEN D.DTB_Nam >= 6.5 THEN N'Khá'
            WHEN D.DTB_Nam >= 5.0 THEN N'Trung Bình'
            WHEN D.DTB_Nam >= 3.5 THEN N'Yếu'
            ELSE N'Kém'
        END AS HocLuc,
        KQ.KetQua AS KetQuaChinhThuc 
    FROM HOCSINH HS
    LEFT JOIN DiemTongKetNam D ON HS.MaHS = D.MaHS
    LEFT JOIN BangHanhKiem HK ON HS.MaHS = HK.MaHS
    LEFT JOIN KETQUA KQ ON HS.MaHS = KQ.MaHS AND KQ.NamHoc = @NamHoc
    WHERE HS.MaLop = @MaLop
END
GO



-- Cập nhật thủ tục tính Kết Quả Cuối Năm chuẩn
IF OBJECT_ID('sp_lay_ds_tongket', 'P') IS NOT NULL DROP PROC sp_lay_ds_tongket
GO
CREATE PROC sp_lay_ds_tongket(@MaLop CHAR(10), @NamHoc NVARCHAR(20))
AS
BEGIN
    -- 1. Xử lý khoảng trắng thừa ở Năm Học để tránh lỗi không tìm thấy điểm
    SET @NamHoc = LTRIM(RTRIM(@NamHoc));

    -- 2. Tính ĐTB Môn Cả Năm cho từng môn (HK2 nhân hệ số 2)
    WITH DiemTheoMon AS (
        SELECT 
            MaHS, MaMH,
            MAX(CASE WHEN HocKy = 1 THEN DiemTB END) AS HK1,
            MAX(CASE WHEN HocKy = 2 THEN DiemTB END) AS HK2
        FROM DIEM
        WHERE LTRIM(RTRIM(NamHoc)) = @NamHoc -- Fix lỗi so sánh chuỗi
        GROUP BY MaHS, MaMH
    ),
    DiemTBMonCaNam AS (
        SELECT 
            MaHS,
            CASE 
                -- Nếu có đủ 2 học kỳ: (HK1 + HK2*2) / 3
                WHEN HK1 IS NOT NULL AND HK2 IS NOT NULL THEN (HK1 + HK2 * 2) / 3
                -- Nếu chỉ có HK2: Lấy HK2 (trường hợp hiếm)
                WHEN HK2 IS NOT NULL THEN HK2 
                -- Nếu chỉ có HK1: Tạm tính bằng HK1 (để hiển thị tạm thời)
                ELSE HK1 
            END AS TB_Mon
        FROM DiemTheoMon
    ),
    -- 3. Tính ĐTB Tổng Kết Năm (Trung bình cộng của các môn đã tính ở trên)
    DiemTongKetNam AS (
        SELECT MaHS, AVG(TB_Mon) as DTB_Nam
        FROM DiemTBMonCaNam
        GROUP BY MaHS
    ),
    -- 4. Lấy Hạnh kiểm (Ưu tiên HK2, nếu chưa có lấy HK1)
    BangHanhKiem AS (
        SELECT MaHS, XepLoai FROM HANHKIEM WHERE LTRIM(RTRIM(NamHoc)) = @NamHoc AND HocKy = 2
        UNION
        SELECT MaHS, XepLoai FROM HANHKIEM 
        WHERE LTRIM(RTRIM(NamHoc)) = @NamHoc AND HocKy = 1 
        AND MaHS NOT IN (SELECT MaHS FROM HANHKIEM WHERE LTRIM(RTRIM(NamHoc)) = @NamHoc AND HocKy = 2)
    )

    -- 5. Kết hợp thông tin hiển thị ra GridView
    SELECT 
        HS.MaHS, HS.HoTen, HS.NgaySinh,
        ROUND(ISNULL(D.DTB_Nam, 0), 2) AS DTB_Nam,
        ISNULL(HK.XepLoai, N'Chưa xếp') AS HanhKiem,
        -- Xếp loại học lực tự động dựa trên ĐTB Năm
        CASE 
            WHEN D.DTB_Nam >= 8.0 THEN N'Giỏi'
            WHEN D.DTB_Nam >= 6.5 THEN N'Khá'
            WHEN D.DTB_Nam >= 5.0 THEN N'Trung Bình'
            WHEN D.DTB_Nam >= 3.5 THEN N'Yếu'
            ELSE N'Kém'
        END AS HocLuc,
        KQ.KetQua AS KetQuaChinhThuc 
    FROM HOCSINH HS
    LEFT JOIN DiemTongKetNam D ON HS.MaHS = D.MaHS
    LEFT JOIN BangHanhKiem HK ON HS.MaHS = HK.MaHS
    LEFT JOIN KETQUA KQ ON HS.MaHS = KQ.MaHS AND KQ.NamHoc = @NamHoc
    WHERE HS.MaLop = @MaLop
END
GO



-- Để lần sau lưu điểm là tự động tính DiemTB luôn
-- ================================================================
IF OBJECT_ID('sp_luu_diem', 'P') IS NOT NULL DROP PROC sp_luu_diem
GO
CREATE PROC sp_luu_diem
(
    @MaHS CHAR(10), @MaMH CHAR(10), @HocKy TINYINT, @NamHoc NVARCHAR(20),
    @DiemMieng FLOAT, @Diem15 FLOAT, @Diem1Tiet FLOAT, @DiemThi FLOAT,
    @MaGV_DangNhap VARCHAR(50) = NULL
)
AS
BEGIN
    -- 1. Tính điểm trung bình ngay lập tức
    DECLARE @DiemTB FLOAT;
    SET @DiemTB = ROUND((@DiemMieng + @Diem15 + @Diem1Tiet * 2 + @DiemThi * 3) / 7, 2);

    -- 2. Xử lý lưu vào bảng DIEM
    IF EXISTS (SELECT * FROM DIEM WHERE MaHS=@MaHS AND MaMH=@MaMH AND HocKy=@HocKy AND NamHoc=@NamHoc)
    BEGIN
        UPDATE DIEM 
        SET DiemMieng=@DiemMieng, Diem15Phut=@Diem15, Diem1Tiet=@Diem1Tiet, DiemThi=@DiemThi,
            DiemTB = @DiemTB -- Cập nhật luôn cột này
        WHERE MaHS=@MaHS AND MaMH=@MaMH AND HocKy=@HocKy AND NamHoc=@NamHoc
    END
    ELSE
    BEGIN
        INSERT INTO DIEM(MaHS, MaMH, HocKy, NamHoc, DiemMieng, Diem15Phut, Diem1Tiet, DiemThi, DiemTB)
        VALUES(@MaHS, @MaMH, @HocKy, @NamHoc, @DiemMieng, @Diem15, @Diem1Tiet, @DiemThi, @DiemTB)
    END
END
GO

-- ================================================================
-- BƯỚC 3: CẬP NHẬT THỦ TỤC TỔNG KẾT (sp_lay_ds_tongket)
-- Đã thêm logic tính nóng (fallback) nếu DiemTB trong bảng lỡ bị NULL
-- ================================================================
IF OBJECT_ID('sp_lay_ds_tongket', 'P') IS NOT NULL DROP PROC sp_lay_ds_tongket
GO
CREATE PROC sp_lay_ds_tongket(@MaLop CHAR(10), @NamHoc NVARCHAR(20))
AS
BEGIN
    -- 1. Xử lý khoảng trắng thừa ở Năm Học để tránh lỗi không tìm thấy điểm
    SET @NamHoc = LTRIM(RTRIM(@NamHoc));

    -- 2. Tính ĐTB Môn Cả Năm cho từng môn (HK2 nhân hệ số 2)
    WITH DiemTheoMon AS (
        SELECT 
            MaHS, MaMH,
            -- Lấy DiemTB, nếu DiemTB trong CSDL bị NULL thì tự tính lại từ điểm thành phần
            MAX(CASE WHEN HocKy = 1 THEN ISNULL(DiemTB, (DiemMieng + Diem15Phut + Diem1Tiet*2 + DiemThi*3)/7.0) END) AS HK1,
            MAX(CASE WHEN HocKy = 2 THEN ISNULL(DiemTB, (DiemMieng + Diem15Phut + Diem1Tiet*2 + DiemThi*3)/7.0) END) AS HK2
        FROM DIEM
        WHERE LTRIM(RTRIM(NamHoc)) = @NamHoc
        GROUP BY MaHS, MaMH
    ),
    DiemTBMonCaNam AS (
        SELECT 
            MaHS,
            CASE 
                -- Nếu có đủ 2 học kỳ: (HK1 + HK2*2) / 3
                WHEN HK1 IS NOT NULL AND HK2 IS NOT NULL THEN (HK1 + HK2 * 2) / 3
                -- Nếu chỉ có HK2: Lấy HK2 (trường hợp hiếm)
                WHEN HK2 IS NOT NULL THEN HK2 
                -- Nếu chỉ có HK1: Tạm tính bằng HK1
                ELSE HK1 
            END AS TB_Mon
        FROM DiemTheoMon
    ),
    -- 3. Tính ĐTB Tổng Kết Năm
    DiemTongKetNam AS (
        SELECT MaHS, AVG(TB_Mon) as DTB_Nam
        FROM DiemTBMonCaNam
        GROUP BY MaHS
    ),
    -- 4. Lấy Hạnh kiểm
    BangHanhKiem AS (
        SELECT MaHS, XepLoai FROM HANHKIEM WHERE LTRIM(RTRIM(NamHoc)) = @NamHoc AND HocKy = 2
        UNION
        SELECT MaHS, XepLoai FROM HANHKIEM 
        WHERE LTRIM(RTRIM(NamHoc)) = @NamHoc AND HocKy = 1 
        AND MaHS NOT IN (SELECT MaHS FROM HANHKIEM WHERE LTRIM(RTRIM(NamHoc)) = @NamHoc AND HocKy = 2)
    )

    -- 5. Kết hợp hiển thị
    SELECT 
        HS.MaHS, HS.HoTen, HS.NgaySinh,
        ROUND(ISNULL(D.DTB_Nam, 0), 2) AS DTB_Nam,
        ISNULL(HK.XepLoai, N'Chưa xếp') AS HanhKiem,
        CASE 
            WHEN D.DTB_Nam >= 8.0 THEN N'Giỏi'
            WHEN D.DTB_Nam >= 6.5 THEN N'Khá'
            WHEN D.DTB_Nam >= 5.0 THEN N'Trung Bình'
            WHEN D.DTB_Nam >= 3.5 THEN N'Yếu'
            ELSE N'Kém'
        END AS HocLuc,
        KQ.KetQua AS KetQuaChinhThuc 
    FROM HOCSINH HS
    LEFT JOIN DiemTongKetNam D ON HS.MaHS = D.MaHS
    LEFT JOIN BangHanhKiem HK ON HS.MaHS = HK.MaHS
    LEFT JOIN KETQUA KQ ON HS.MaHS = KQ.MaHS AND KQ.NamHoc = @NamHoc
    WHERE HS.MaLop = @MaLop
END
GO



IF OBJECT_ID('sp_tracuu_diem_canhan', 'P') IS NOT NULL DROP PROC sp_tracuu_diem_canhan
GO

CREATE PROC sp_tracuu_diem_canhan
(
    @TenDangNhap VARCHAR(30),
    @HocKy TINYINT,
    @NamHoc NVARCHAR(20)
)
AS
BEGIN
    SET @NamHoc = LTRIM(RTRIM(@NamHoc)); -- Xử lý khoảng trắng

    -- 1. Tìm MaHS từ TênDangNhap
    DECLARE @MaHS CHAR(10);
    SELECT @MaHS = MaHS FROM TAIKHOAN WHERE TenDangNhap = @TenDangNhap;

    -- 2. Lấy danh sách TẤT CẢ môn học, ghép với điểm (nếu có)
    SELECT 
        MH.TenMH,
        D.DiemMieng, 
        D.Diem15Phut, 
        D.Diem1Tiet, 
        D.DiemThi, 
        D.DiemTB
    FROM MONHOC MH
    -- LEFT JOIN: Giữ tất cả Môn Học, chỉ lấy Điểm nếu khớp điều kiện
    LEFT JOIN DIEM D ON MH.MaMH = D.MaMH 
                     AND D.MaHS = @MaHS 
                     AND D.HocKy = @HocKy 
                     AND LTRIM(RTRIM(D.NamHoc)) = @NamHoc
    ORDER BY MH.TenMH ASC;
END
GO




-- Thủ tục: Kiểm tra Username + Email. Nếu đúng -> Reset pass về '123456'
IF OBJECT_ID('sp_reset_matkhau', 'P') IS NOT NULL DROP PROC sp_reset_matkhau
GO
CREATE PROC sp_reset_matkhau
    @TenDangNhap VARCHAR(30),
    @Email VARCHAR(50)
AS
BEGIN
    DECLARE @MaGV CHAR(10)
    DECLARE @MaHS CHAR(10)
    
    -- 1. Lấy mã GV/HS từ tài khoản
    SELECT @MaGV = MaGV, @MaHS = MaHS FROM TAIKHOAN WHERE TenDangNhap = @TenDangNhap
    
    DECLARE @EmailDb VARCHAR(50) = NULL
    
    -- 2. Tìm Email tương ứng trong bảng GIAOVIEN hoặc HOCSINH
    IF @MaGV IS NOT NULL
        SELECT @EmailDb = Email FROM GIAOVIEN WHERE MaGV = @MaGV
    ELSE IF @MaHS IS NOT NULL
        SELECT @EmailDb = Email FROM HOCSINH WHERE MaHS = @MaHS
        
    -- 3. So sánh Email nhập vào và Email trong CSDL
    IF @EmailDb IS NOT NULL AND @EmailDb = @Email
    BEGIN
        -- Nếu khớp: Reset mật khẩu về mặc định '123456'
        UPDATE TAIKHOAN SET MatKhau = '123456' WHERE TenDangNhap = @TenDangNhap
        SELECT 1 AS KetQua -- Thành công
    END
    ELSE
    BEGIN
        SELECT 0 AS KetQua -- Thất bại (Sai email hoặc user)
    END
END
GO




-- Thủ tục lấy danh sách lớp ĐẦY ĐỦ THÔNG TIN (có sĩ số, tên GV) nhưng LỌC THEO NĂM
IF OBJECT_ID('sp_lay_ds_lop_full_theo_nam', 'P') IS NOT NULL DROP PROC sp_lay_ds_lop_full_theo_nam
GO
CREATE PROC sp_lay_ds_lop_full_theo_nam
    @NamHoc NVARCHAR(20)
AS
BEGIN
    SELECT 
        L.MaLop, L.TenLop, L.Khoi, L.NamHoc, L.MaGV_CN, L.SiSoToiDa,
        GV.HoTenGV,
        (SELECT COUNT(*) FROM HOCSINH H WHERE H.MaLop = L.MaLop) AS SiSo
    FROM LOP L
    LEFT JOIN GIAOVIEN GV ON L.MaGV_CN = GV.MaGV
    WHERE L.NamHoc = @NamHoc
    ORDER BY L.TenLop
END
GO