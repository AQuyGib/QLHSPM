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

