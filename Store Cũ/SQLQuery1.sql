USE QuanLyHocSinhPTCap3;
GO

IF OBJECT_ID('sp_report_danhsachlop') IS NOT NULL
    DROP PROC sp_report_danhsachlop
GO

CREATE PROC sp_report_danhsachlop
    @MaLop CHAR(10)
AS
BEGIN
    SELECT 
        HS.MaHS,
        HS.HoTen,
        HS.GioiTinh,
        HS.NgaySinh,
        HS.SDT,
        HS.DiaChi,
        L.TenLop -- Lấy thêm tên lớp để hiện lên tiêu đề
    FROM HOCSINH HS
    JOIN LOP L ON HS.MaLop = L.MaLop
    WHERE HS.MaLop = @MaLop
END
GO

USE QuanLyHocSinhPTCap3;
GO

-- 1. Lấy danh sách tài khoản (Kèm tên người sở hữu để dễ nhìn)
IF OBJECT_ID('sp_lay_ds_taikhoan') IS NOT NULL DROP PROC sp_lay_ds_taikhoan
GO
CREATE PROC sp_lay_ds_taikhoan
AS
    SELECT 
        TK.TenDangNhap,
        TK.MatKhau,
        TK.VaiTro,
        TK.MaGV,
        GV.HoTenGV, -- Hiển thị tên GV nếu có
        TK.MaHS,
        HS.HoTen AS TenHS -- Hiển thị tên HS nếu có
    FROM TAIKHOAN TK
    LEFT JOIN GIAOVIEN GV ON TK.MaGV = GV.MaGV
    LEFT JOIN HOCSINH HS ON TK.MaHS = HS.MaHS
GO

-- 2. Thêm tài khoản
IF OBJECT_ID('sp_them_taikhoan') IS NOT NULL DROP PROC sp_them_taikhoan
GO
CREATE PROC sp_them_taikhoan
    @TenDangNhap VARCHAR(30),
    @MatKhau VARCHAR(255),
    @VaiTro NVARCHAR(20),
    @MaGV CHAR(10) = NULL,
    @MaHS CHAR(10) = NULL
AS
    INSERT INTO TAIKHOAN(TenDangNhap, MatKhau, VaiTro, MaGV, MaHS)
    VALUES(@TenDangNhap, @MatKhau, @VaiTro, @MaGV, @MaHS)
GO

-- 3. Sửa tài khoản (Reset mật khẩu hoặc đổi quyền)
IF OBJECT_ID('sp_sua_taikhoan') IS NOT NULL DROP PROC sp_sua_taikhoan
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

-- 4. Xóa tài khoản
IF OBJECT_ID('sp_xoa_taikhoan') IS NOT NULL DROP PROC sp_xoa_taikhoan
GO
CREATE PROC sp_xoa_taikhoan
    @TenDangNhap VARCHAR(30)
AS
    DELETE FROM TAIKHOAN WHERE TenDangNhap = @TenDangNhap
GO

USE QuanLyHocSinhPTCap3;
GO

-- Kiểm tra nếu có rồi thì xóa đi tạo lại
IF OBJECT_ID('sp_report_danhsachlop') IS NOT NULL
    DROP PROC sp_report_danhsachlop
GO

CREATE PROC sp_report_danhsachlop
    @MaLop CHAR(10)
AS
BEGIN
    SELECT 
        HS.MaHS,
        HS.HoTen,
        HS.GioiTinh,
        HS.NgaySinh,
        HS.SDT,
        HS.DiaChi,
        L.TenLop -- Lấy thêm tên lớp để hiện lên tiêu đề báo cáo
    FROM HOCSINH HS
    INNER JOIN LOP L ON HS.MaLop = L.MaLop
    WHERE HS.MaLop = @MaLop
END
GO
USE QuanLyHocSinhPTCap3;
GO

IF OBJECT_ID('sp_report_bangdiemmon') IS NOT NULL
    DROP PROC sp_report_bangdiemmon
GO

CREATE PROC sp_report_bangdiemmon
    @MaLop CHAR(10),
    @MaMH CHAR(10),
    @HocKy TINYINT,
    @NamHoc NVARCHAR(20)
AS
BEGIN
    SELECT 
        HS.MaHS,
        HS.HoTen,
        -- Lấy thông tin tiêu đề
        L.TenLop,
        MH.TenMH,
        D.HocKy,
        D.NamHoc,
        -- Các cột điểm
        D.DiemMieng,
        D.Diem15Phut,
        D.Diem1Tiet,
        D.DiemThi,
        D.DiemTB
    FROM HOCSINH HS
    JOIN DIEM D ON HS.MaHS = D.MaHS
    JOIN LOP L ON HS.MaLop = L.MaLop
    JOIN MONHOC MH ON D.MaMH = MH.MaMH
    WHERE HS.MaLop = @MaLop 
      AND D.MaMH = @MaMH 
      AND D.HocKy = @HocKy
      AND D.NamHoc = @NamHoc
END
GO
USE QuanLyHocSinhPTCap3;
GO

IF OBJECT_ID('sp_report_bangdiemmon') IS NOT NULL
    DROP PROC sp_report_bangdiemmon
GO

CREATE PROC sp_report_bangdiemmon
    @MaLop CHAR(10),
    @MaMH CHAR(10),
    @HocKy TINYINT,
    @NamHoc NVARCHAR(20)
AS
BEGIN
    SELECT 
        HS.MaHS,
        HS.HoTen,
        -- Lấy thông tin tiêu đề
        L.TenLop,
        MH.TenMH,
        D.HocKy,
        D.NamHoc,
        -- Các cột điểm
        D.DiemMieng,
        D.Diem15Phut,
        D.Diem1Tiet,
        D.DiemThi,
        D.DiemTB
    FROM HOCSINH HS
    JOIN DIEM D ON HS.MaHS = D.MaHS
    JOIN LOP L ON HS.MaLop = L.MaLop
    JOIN MONHOC MH ON D.MaMH = MH.MaMH
    WHERE HS.MaLop = @MaLop 
      AND D.MaMH = @MaMH 
      AND D.HocKy = @HocKy
      AND D.NamHoc = @NamHoc
END
GO
USE QuanLyHocSinhPTCap3;
GO

IF OBJECT_ID('sp_report_phieulienlac') IS NOT NULL
    DROP PROC sp_report_phieulienlac
GO

CREATE PROC sp_report_phieulienlac
    @MaHS CHAR(10),
    @HocKy TINYINT,
    @NamHoc NVARCHAR(20)
AS
BEGIN
    SELECT 
        -- Thông tin Học sinh & Lớp & GVCN
        HS.MaHS,
        HS.HoTen AS TenHS,
        HS.NgaySinh,
        L.TenLop,
        GV.HoTenGV AS TenGVCN,
        
        -- Thông tin Môn học & Điểm
        MH.TenMH,
        D.DiemMieng,
        D.Diem15Phut,
        D.Diem1Tiet,
        D.DiemThi,
        D.DiemTB,
        
        -- Thông tin Hạnh kiểm (Lấy cái mới nhất hoặc theo kỳ)
        ISNULL(HK.XepLoai, N'Chưa xếp') AS HanhKiem,
        ISNULL(HK.NhanXet, N'Chưa có nhận xét') AS NhanXet
        
    FROM HOCSINH HS
    INNER JOIN LOP L ON HS.MaLop = L.MaLop
    INNER JOIN GIAOVIEN GV ON L.MaGV_CN = GV.MaGV
    INNER JOIN DIEM D ON HS.MaHS = D.MaHS
    INNER JOIN MONHOC MH ON D.MaMH = MH.MaMH
    -- Left Join Hạnh kiểm (vì có thể chưa nhập nhưng vẫn cần in bảng điểm)
    LEFT JOIN HANHKIEM HK ON HS.MaHS = HK.MaHS 
                          AND HK.HocKy = @HocKy 
                          AND HK.NamHoc = @NamHoc
    WHERE HS.MaHS = @MaHS 
      AND D.HocKy = @HocKy 
      AND D.NamHoc = @NamHoc
END
GO