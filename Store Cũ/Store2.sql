USE QuanLyHocSinhPTCap3;
GO

-- Kiểm tra xem Môn + Lớp + Năm học này đã có người dạy chưa
CREATE PROC sp_kiemtra_phancong_trung
(
    @MaMH CHAR(10),
    @MaLop CHAR(10),
    @NamHoc NVARCHAR(20)
)
AS
    -- Đếm số lượng bản ghi trùng khớp
    SELECT COUNT(*) FROM PHANCONG 
    WHERE MaMH = @MaMH AND MaLop = @MaLop AND NamHoc = @NamHoc
GO