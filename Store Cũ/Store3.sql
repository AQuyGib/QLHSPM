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