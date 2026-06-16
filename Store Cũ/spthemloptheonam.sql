USE QuanLyHocSinhPTCap3;
GO


-- =============================================================
-- BƯỚC 2: CHUYỂN DỮ LIỆU CŨ VÀO BẢNG MỚI
-- =============================================================
-- Giả sử dữ liệu hiện có trong bảng HOCSINH là của năm 2023-2024
-- Ta sao chép vào bảng PHANLOP
INSERT INTO PHANLOP (MaHS, MaLop, NamHoc)
SELECT MaHS, MaLop, '2023-2024'
FROM HOCSINH
WHERE MaLop IS NOT NULL 
  AND NOT EXISTS (SELECT 1 FROM PHANLOP WHERE MaHS = HOCSINH.MaHS AND NamHoc = '2023-2024');
GO

-- =============================================================
-- BƯỚC 3: CẬP NHẬT DỮ LIỆU CHO CÁC EM NĂM 2025-2026 (NHƯ BẠN MUỐN TEST)
-- =============================================================
-- Lấy các em HS mới (Mã bắt đầu HS25...) vừa thêm ở script trước, gán vào năm 2025-2026
INSERT INTO PHANLOP (MaHS, MaLop, NamHoc)
SELECT MaHS, MaLop, '2025-2026'
FROM HOCSINH
WHERE MaHS LIKE 'HS25%'
  AND NOT EXISTS (SELECT 1 FROM PHANLOP WHERE MaHS = HOCSINH.MaHS AND NamHoc = '2025-2026');
GO

-- =============================================================
-- BƯỚC 4: SỬA STORED PROCEDURE ĐỂ LẤY DANH SÁCH THEO NĂM
-- =============================================================
-- Đây là bước quan trọng nhất để Form hiển thị đúng người đúng năm
IF OBJECT_ID('sp_lay_ds_diem_lop', 'P') IS NOT NULL DROP PROC sp_lay_ds_diem_lop;
GO
CREATE PROC sp_lay_ds_diem_lop
    @MaLop CHAR(10),
    @MaMH CHAR(10),
    @HocKy INT,
    @NamHoc NVARCHAR(20)
AS
BEGIN
    -- Logic mới: Lấy học sinh từ bảng PHANLOP dựa vào @NamHoc và @MaLop
    SELECT 
        pl.MaHS,
        hs.HoTen,
        d.DiemMieng,
        d.Diem15Phut,
        d.Diem1Tiet,
        d.DiemThi,
        d.DiemTB
    FROM PHANLOP pl
    JOIN HOCSINH hs ON pl.MaHS = hs.MaHS
    -- Kết nối bảng điểm (LEFT JOIN để hiện cả những em chưa có điểm)
    LEFT JOIN DIEM d ON pl.MaHS = d.MaHS 
        AND d.MaMH = @MaMH 
        AND d.HocKy = @HocKy 
        AND d.NamHoc = @NamHoc -- Lấy đúng điểm của năm đó
    WHERE pl.MaLop = @MaLop 
      AND pl.NamHoc = @NamHoc -- CHỈ LẤY HỌC SINH CỦA NĂM ĐƯỢC CHỌN
    ORDER BY hs.HoTen;
END;
GO