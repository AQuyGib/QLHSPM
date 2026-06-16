USE QuanLyHocSinhPTCap3;
GO

-- 1. Lấy danh sách Hạnh kiểm theo Lớp, Học kỳ, Năm học
IF OBJECT_ID('sp_lay_ds_hanhkiem', 'P') IS NOT NULL
    DROP PROC sp_lay_ds_hanhkiem
GO

CREATE PROC sp_lay_ds_hanhkiem
    @MaLop CHAR(10),
    @HocKy TINYINT,
    @NamHoc NVARCHAR(20)
AS
    -- Lấy tất cả học sinh của lớp đó, nếu có hạnh kiểm thì hiện, chưa có thì NULL
    SELECT 
        HS.MaHS,
        HS.HoTen,
        HK.HocKy,
        HK.NamHoc,
        HK.XepLoai,
        HK.NhanXet
    FROM HOCSINH HS
    LEFT JOIN HANHKIEM HK ON HS.MaHS = HK.MaHS 
        AND HK.HocKy = @HocKy 
        AND HK.NamHoc = @NamHoc
    WHERE HS.MaLop = @MaLop
GO

-- 2. Thêm Hạnh kiểm
IF OBJECT_ID('sp_them_hanhkiem', 'P') IS NOT NULL
    DROP PROC sp_them_hanhkiem
GO

CREATE PROC sp_them_hanhkiem
    @MaHS CHAR(10),
    @HocKy TINYINT,
    @NamHoc NVARCHAR(20),
    @XepLoai NVARCHAR(20),
    @NhanXet NVARCHAR(200)
AS
    INSERT INTO HANHKIEM (MaHS, HocKy, NamHoc, XepLoai, NhanXet)
    VALUES (@MaHS, @HocKy, @NamHoc, @XepLoai, @NhanXet)
GO

-- 3. Sửa Hạnh kiểm
IF OBJECT_ID('sp_sua_hanhkiem', 'P') IS NOT NULL
    DROP PROC sp_sua_hanhkiem
GO

CREATE PROC sp_sua_hanhkiem
    @MaHS CHAR(10),
    @HocKy TINYINT,
    @NamHoc NVARCHAR(20),
    @XepLoai NVARCHAR(20),
    @NhanXet NVARCHAR(200)
AS
    UPDATE HANHKIEM
    SET XepLoai = @XepLoai, NhanXet = @NhanXet
    WHERE MaHS = @MaHS AND HocKy = @HocKy AND NamHoc = @NamHoc
GO

-- 4. Xóa Hạnh kiểm
IF OBJECT_ID('sp_xoa_hanhkiem', 'P') IS NOT NULL
    DROP PROC sp_xoa_hanhkiem
GO

CREATE PROC sp_xoa_hanhkiem
    @MaHS CHAR(10),
    @HocKy TINYINT,
    @NamHoc NVARCHAR(20)
AS
    DELETE FROM HANHKIEM
    WHERE MaHS = @MaHS AND HocKy = @HocKy AND NamHoc = @NamHoc
GO

USE QuanLyHocSinhPTCap3;
GO

-- 1. Thủ tục Lấy bảng tổng kết
IF OBJECT_ID('sp_lay_ds_tongket') IS NOT NULL
    DROP PROC sp_lay_ds_tongket
GO

CREATE PROC sp_lay_ds_tongket
    @MaLop CHAR(10),
    @NamHoc NVARCHAR(20)
AS
    -- B1: Tính điểm trung bình các môn của từng học sinh trong năm
    WITH BangDiemTB AS (
        SELECT 
            MaHS,
            AVG(DiemTB) as DTB_Nam 
        FROM DIEM 
        WHERE NamHoc = @NamHoc
        GROUP BY MaHS
    ),
    -- B2: Lấy Hạnh kiểm (Ưu tiên lấy HK2, nếu không có lấy HK1)
    BangHanhKiem AS (
        SELECT MaHS, XepLoai 
        FROM HANHKIEM 
        WHERE NamHoc = @NamHoc AND HocKy = 2
        UNION
        SELECT MaHS, XepLoai 
        FROM HANHKIEM 
        WHERE NamHoc = @NamHoc AND HocKy = 1 
        AND MaHS NOT IN (SELECT MaHS FROM HANHKIEM WHERE NamHoc = @NamHoc AND HocKy = 2)
    )
    
    -- B3: Kết hợp và hiển thị
    SELECT 
        HS.MaHS,
        HS.HoTen,
        HS.NgaySinh,
        ROUND(ISNULL(D.DTB_Nam, 0), 2) AS DTB_Nam,
        ISNULL(HK.XepLoai, N'Chưa xếp') AS HanhKiem,
        -- Dự đoán Học lực
        CASE 
            WHEN D.DTB_Nam >= 8.0 THEN N'Giỏi'
            WHEN D.DTB_Nam >= 6.5 THEN N'Khá'
            WHEN D.DTB_Nam >= 5.0 THEN N'Trung Bình'
            WHEN D.DTB_Nam >= 3.5 THEN N'Yếu'
            ELSE N'Kém'
        END AS HocLuc,
        -- Lấy kết quả đã lưu (nếu có)
        KQ.KetQua AS KetQuaChinhThuc 
    FROM HOCSINH HS
    LEFT JOIN BangDiemTB D ON HS.MaHS = D.MaHS
    LEFT JOIN BangHanhKiem HK ON HS.MaHS = HK.MaHS
    LEFT JOIN KETQUA KQ ON HS.MaHS = KQ.MaHS AND KQ.NamHoc = @NamHoc
    WHERE HS.MaLop = @MaLop
GO

-- 2. Thủ tục Lưu Kết Quả cuối cùng
IF OBJECT_ID('sp_luu_ketqua') IS NOT NULL
    DROP PROC sp_luu_ketqua
GO

CREATE PROC sp_luu_ketqua
    @MaHS CHAR(10),
    @NamHoc NVARCHAR(20),
    @DTB_Nam FLOAT,
    @XepLoaiHocLuc NVARCHAR(20),
    @XepLoaiHanhKiem NVARCHAR(20),
    @KetQua NVARCHAR(30)
AS
    -- Nếu đã có thì Update, chưa có thì Insert
    IF EXISTS (SELECT 1 FROM KETQUA WHERE MaHS = @MaHS AND NamHoc = @NamHoc)
        UPDATE KETQUA
        SET DTB_Nam = @DTB_Nam,
            XepLoaiHocLuc = @XepLoaiHocLuc,
            XepLoaiHanhKiem = @XepLoaiHanhKiem,
            KetQua = @KetQua
        WHERE MaHS = @MaHS AND NamHoc = @NamHoc
    ELSE
        INSERT INTO KETQUA(MaHS, NamHoc, DTB_Nam, XepLoaiHocLuc, XepLoaiHanhKiem, KetQua)
        VALUES(@MaHS, @NamHoc, @DTB_Nam, @XepLoaiHocLuc, @XepLoaiHanhKiem, @KetQua)
GO

USE QuanLyHocSinhPTCap3;
GO

-- 1. Thống kê Học Lực theo Năm Học
IF OBJECT_ID('sp_thongke_hocluc') IS NOT NULL DROP PROC sp_thongke_hocluc
GO
CREATE PROC sp_thongke_hocluc
    @NamHoc NVARCHAR(20)
AS
    SELECT 
        ISNULL(XepLoaiHocLuc, N'Chưa xếp') as Nhan, 
        COUNT(*) as SoLuong
    FROM KETQUA
    WHERE NamHoc = @NamHoc
    GROUP BY XepLoaiHocLuc
GO

-- 2. Thống kê Hạnh Kiểm theo Năm Học
IF OBJECT_ID('sp_thongke_hanhkiem') IS NOT NULL DROP PROC sp_thongke_hanhkiem
GO
CREATE PROC sp_thongke_hanhkiem
    @NamHoc NVARCHAR(20)
AS
    SELECT 
        ISNULL(XepLoaiHanhKiem, N'Chưa xếp') as Nhan, 
        COUNT(*) as SoLuong
    FROM KETQUA
    WHERE NamHoc = @NamHoc
    GROUP BY XepLoaiHanhKiem
GO