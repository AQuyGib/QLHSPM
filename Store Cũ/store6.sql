USE QuanLyHocSinhPTCap3;
GO

-- Xóa SP cũ nếu tồn tại
IF OBJECT_ID('sp_lay_ds_diem_lop') IS NOT NULL
    DROP PROC sp_lay_ds_diem_lop
GO

-- 1. Lấy bảng điểm của lớp theo môn và học kỳ
USE QuanLyHocSinhPTCap3;
GO

Create PROC sp_lay_ds_diem_lop
(
    @MaLop CHAR(10),
    @MaMH CHAR(10),
    @HocKy TINYINT,
    @NamHoc NVARCHAR(20)
)
AS
BEGIN
    SELECT 
        HS.MaHS, 
        HS.HoTen, 
        D.DiemMieng, 
        D.Diem15Phut, 
        D.Diem1Tiet, 
        D.DiemThi,
        -- LOGIC TÍNH ĐIỂM TRUNG BÌNH (Công thức: (M + 15p + 2*1T + 3*Thi) / 7)
        CASE 
            WHEN D.DiemMieng IS NOT NULL 
                 AND D.Diem15Phut IS NOT NULL 
                 AND D.Diem1Tiet IS NOT NULL 
                 AND D.DiemThi IS NOT NULL
            THEN ROUND((D.DiemMieng + D.Diem15Phut + (D.Diem1Tiet * 2) + (D.DiemThi * 3)) / 7, 2)
            ELSE NULL 
        END AS DiemTB
    FROM HOCSINH HS
    LEFT JOIN DIEM D ON HS.MaHS = D.MaHS 
        AND D.MaMH = @MaMH 
        AND D.HocKy = @HocKy 
        AND D.NamHoc = @NamHoc
    WHERE HS.MaLop = @MaLop
    ORDER BY HS.HoTen ASC
END
GO
-- Xóa SP cũ nếu tồn tại
IF OBJECT_ID('sp_luu_diem') IS NOT NULL
    DROP PROC sp_luu_diem
GO

-- 2. Thủ tục Lưu điểm (CÓ KIỂM TRA PHÂN QUYỀN)
-- Đã thêm tham số @MaGV_DangNhap để kiểm tra quyền
CREATE PROC sp_luu_diem
(
    @MaHS CHAR(10), 
    @MaMH CHAR(10), 
    @HocKy TINYINT, 
    @NamHoc NVARCHAR(20),
    @DiemMieng FLOAT, 
    @Diem15 FLOAT, 
    @Diem1Tiet FLOAT, 
    @DiemThi FLOAT,
    @MaGV_DangNhap CHAR(10) = NULL -- Mặc định NULL (nếu là Admin thì không cần truyền, hoặc truyền NULL để bỏ qua check)
)
AS
BEGIN
    -- --- BƯỚC 1: KIỂM TRA PHÂN QUYỀN (Nếu có truyền Mã GV) ---
    IF @MaGV_DangNhap IS NOT NULL
    BEGIN
        -- Lấy Mã Lớp của học sinh này để kiểm tra phân công
        DECLARE @MaLopHocSinh CHAR(10)
        SELECT @MaLopHocSinh = MaLop FROM HOCSINH WHERE MaHS = @MaHS

        -- Kiểm tra trong bảng PHANCONG xem GV này có dạy Môn này, Lớp này, Năm này không
        IF NOT EXISTS (SELECT * FROM PHANCONG 
                       WHERE MaGV = @MaGV_DangNhap 
                         AND MaMH = @MaMH 
                         AND MaLop = @MaLopHocSinh 
                         AND NamHoc = @NamHoc)
        BEGIN
            -- Nếu không có phân công -> Báo lỗi và Dừng lại
            RAISERROR(N'Lỗi bảo mật: Bạn chưa được phân công dạy môn này ở lớp của học sinh này!', 16, 1)
            RETURN
        END
    END

    -- --- BƯỚC 2: XỬ LÝ LƯU ĐIỂM (Như cũ) ---
    -- Kiểm tra xem đã có dòng điểm này chưa
    IF EXISTS (SELECT * FROM DIEM WHERE MaHS=@MaHS AND MaMH=@MaMH AND HocKy=@HocKy AND NamHoc=@NamHoc)
    BEGIN
        -- Có rồi thì UPDATE
        UPDATE DIEM 
        SET DiemMieng=@DiemMieng, Diem15Phut=@Diem15, Diem1Tiet=@Diem1Tiet, DiemThi=@DiemThi
        WHERE MaHS=@MaHS AND MaMH=@MaMH AND HocKy=@HocKy AND NamHoc=@NamHoc
    END
    ELSE
    BEGIN
        -- Chưa có thì INSERT
        INSERT INTO DIEM(MaHS, MaMH, HocKy, NamHoc, DiemMieng, Diem15Phut, Diem1Tiet, DiemThi)
        VALUES(@MaHS, @MaMH, @HocKy, @NamHoc, @DiemMieng, @Diem15, @Diem1Tiet, @DiemThi)
    END
END
GO

USE QuanLyHocSinhPTCap3;
GO

-- Xóa SP cũ nếu tồn tại để tạo mới hoàn toàn
IF OBJECT_ID('sp_luu_diem') IS NOT NULL
    DROP PROC sp_luu_diem
GO

CREATE PROC sp_luu_diem
(
    @MaHS CHAR(10), 
    @MaMH CHAR(10), 
    @HocKy TINYINT, 
    @NamHoc NVARCHAR(20),
    @DiemMieng FLOAT, 
    @Diem15 FLOAT, 
    @Diem1Tiet FLOAT, 
    @DiemThi FLOAT,
    @MaGV_DangNhap VARCHAR(50) = NULL -- Nhận vào Tên Đăng Nhập hoặc Mã GV
)
AS
BEGIN
    -- --- BƯỚC 1: XÁC ĐỊNH MÃ GIÁO VIÊN TỪ TÀI KHOẢN ---
    DECLARE @RealMaGV CHAR(10) = NULL;

    IF @MaGV_DangNhap IS NOT NULL
    BEGIN
        -- Kiểm tra xem đây có phải là Admin không? (Nếu là QuanTri thì bỏ qua check)
        IF EXISTS (SELECT * FROM TAIKHOAN WHERE TenDangNhap = @MaGV_DangNhap AND VaiTro = 'QuanTri')
        BEGIN
            SET @RealMaGV = NULL; -- Là Admin, set NULL để bỏ qua kiểm tra bên dưới
        END
        ELSE
        BEGIN
            -- Nếu không phải Admin, tìm Mã GV trong bảng TAIKHOAN
            SELECT @RealMaGV = MaGV FROM TAIKHOAN WHERE TenDangNhap = @MaGV_DangNhap
            
            -- Nếu tìm không thấy trong bảng TAIKHOAN, có thể người dùng truyền trực tiếp Mã GV
            IF @RealMaGV IS NULL 
                SET @RealMaGV = @MaGV_DangNhap 
        END
    END

    -- --- BƯỚC 2: KIỂM TRA PHÂN QUYỀN (CHỈ KHI CÓ MÃ GV CỤ THỂ) ---
    IF @RealMaGV IS NOT NULL
    BEGIN
        -- Lấy Mã Lớp của học sinh này
        DECLARE @MaLopHocSinh CHAR(10)
        SELECT @MaLopHocSinh = MaLop FROM HOCSINH WHERE MaHS = @MaHS

        -- Kiểm tra bảng PHANCONG
        IF NOT EXISTS (SELECT * FROM PHANCONG 
                       WHERE MaGV = @RealMaGV 
                         AND MaMH = @MaMH 
                         AND MaLop = @MaLopHocSinh 
                         AND NamHoc = @NamHoc)
        BEGIN
            RAISERROR(N'Lỗi bảo mật: Bạn chưa được phân công dạy môn này cho lớp này!', 16, 1)
            RETURN
        END
    END

    -- --- BƯỚC 3: LƯU ĐIỂM (Code cũ) ---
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

USE QuanLyHocSinhPTCap3;
GO

IF OBJECT_ID('sp_timkiem_taikhoan') IS NOT NULL DROP PROC sp_timkiem_taikhoan
GO

CREATE PROC sp_timkiem_taikhoan
    @TuKhoa NVARCHAR(50)
AS
BEGIN
    SELECT 
        TK.TenDangNhap,
        TK.MatKhau,
        TK.VaiTro,
        TK.MaGV,
        GV.HoTenGV, 
        TK.MaHS,
        HS.HoTen AS TenHS
    FROM TAIKHOAN TK
    LEFT JOIN GIAOVIEN GV ON TK.MaGV = GV.MaGV
    LEFT JOIN HOCSINH HS ON TK.MaHS = HS.MaHS
    WHERE TK.TenDangNhap LIKE '%' + @TuKhoa + '%'
       OR GV.HoTenGV LIKE N'%' + @TuKhoa + '%'
       OR HS.HoTen LIKE N'%' + @TuKhoa + '%'
END
GO