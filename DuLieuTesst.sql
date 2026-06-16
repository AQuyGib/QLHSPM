USE QuanLyHocSinhPTCap3;
GO

-- =============================================
-- 1. CHUẨN BỊ DỮ LIỆU NỀN (NẾU CHƯA CÓ)
-- =============================================
-- Đảm bảo có đủ môn học
IF NOT EXISTS (SELECT * FROM MONHOC WHERE MaMH = 'MH01')
BEGIN
    INSERT INTO MONHOC (MaMH, TenMH, HeSo) VALUES
    ('MH01', N'Toán học', 2.0), ('MH02', N'Vật lý', 1.0), ('MH03', N'Hóa học', 1.0),
    ('MH04', N'Sinh học', 1.0), ('MH05', N'Tin học', 1.0), ('MH06', N'Ngữ văn', 2.0),
    ('MH07', N'Lịch sử', 1.0), ('MH08', N'Địa lý', 1.0), ('MH09', N'Tiếng Anh', 2.0),
    ('MH10', N'GDCD', 1.0);
END

-- Thêm Lớp học cho năm 2024-2025
INSERT INTO LOP (MaLop, TenLop, MaGV_CN, Khoi, NamHoc, SiSoToiDa) VALUES
('L10A5', N'10A5', 'GV01', 10, '2024-2025', 40),
('L11B5', N'11B5', 'GV02', 11, '2024-2025', 40),
('L12C5', N'12C5', 'GV03', 12, '2024-2025', 45);

-- Thêm Học sinh mới cho năm 2024-2025
INSERT INTO HOCSINH (MaHS, HoTen, NgaySinh, GioiTinh, DiaChi, SDT, MaLop, TrangThai) VALUES
('HS2401', N'Lê Văn Tý', '2009-01-01', N'Nam', N'Hà Nội', '0999000001', 'L10A5', N'Đang học'),
('HS2402', N'Nguyễn Thị Sửu', '2009-05-05', N'Nữ', N'Hà Nội', '0999000002', 'L10A5', N'Đang học'),
('HS2403', N'Trần Văn Dần', '2008-03-10', N'Nam', N'Hà Nội', '0999000003', 'L11B5', N'Đang học'),
('HS2404', N'Phạm Thị Mão', '2007-12-20', N'Nữ', N'Hà Nội', '0999000004', 'L12C5', N'Đang học');

-- Phân lớp (Lịch sử)
INSERT INTO PHANLOP (MaHS, MaLop, NamHoc) VALUES
('HS2401', 'L10A5', '2024-2025'),
('HS2402', 'L10A5', '2024-2025'),
('HS2403', 'L11B5', '2024-2025'),
('HS2404', 'L12C5', '2024-2025');
GO

-- =============================================================
-- 2. TỰ ĐỘNG SINH ĐIỂM (AUTO-GENERATE) CHO NĂM 2024-2025
-- =============================================================
-- Logic: Tạo điểm cho TẤT CẢ Học sinh thuộc niên khóa 2024-2025
--        với TẤT CẢ Môn học và TẤT CẢ Học kỳ (1, 2)
-- =============================================================

INSERT INTO DIEM (MaHS, MaMH, HocKy, NamHoc, DiemMieng, Diem15Phut, Diem1Tiet, DiemThi)
SELECT 
    HS.MaHS, 
    MH.MaMH, 
    HK.HocKy, 
    '2024-2025' AS NamHoc,
    
    -- Sinh điểm Miệng & 15p: Random từ 5.0 đến 10.0 (Học sinh khá giỏi)
    CAST(5 + (ABS(CHECKSUM(NEWID())) % 51) / 10.0 AS FLOAT) AS DiemMieng,
    CAST(5 + (ABS(CHECKSUM(NEWID())) % 51) / 10.0 AS FLOAT) AS Diem15Phut,
    
    -- Sinh điểm 1 Tiết: Random từ 4.0 đến 9.0 (Khó hơn chút)
    CAST(4 + (ABS(CHECKSUM(NEWID())) % 51) / 10.0 AS FLOAT) AS Diem1Tiet,
    
    -- Sinh điểm Thi: Random từ 3.0 đến 10.0 (Phân loại học sinh)
    CAST(3 + (ABS(CHECKSUM(NEWID())) % 71) / 10.0 AS FLOAT) AS DiemThi

    -- LƯU Ý: KHÔNG INSERT DiemTB VÌ ĐÃ LÀ COMPUTED COLUMN
FROM 
    HOCSINH HS
CROSS JOIN 
    MONHOC MH
CROSS JOIN 
    (SELECT 1 AS HocKy UNION SELECT 2 AS HocKy) HK
WHERE 
    -- Chỉ sinh dữ liệu cho các học sinh mới thêm hoặc liên quan đến năm 2024-2025
    HS.MaHS IN ('HS2401', 'HS2402', 'HS2403', 'HS2404') 
    AND NOT EXISTS (
        SELECT 1 
        FROM DIEM D 
        WHERE D.MaHS = HS.MaHS 
          AND D.MaMH = MH.MaMH 
          AND D.HocKy = HK.HocKy 
          AND D.NamHoc = '2024-2025'
    );
GO

-- =============================================
-- 3. INSERT HẠNH KIỂM VÀ KẾT QUẢ CUỐI NĂM
-- =============================================
INSERT INTO HANHKIEM (MaHS, HocKy, NamHoc, XepLoai, NhanXet)
SELECT MaHS, 1, '2024-2025', N'Tốt', N'Ngoan' FROM HOCSINH WHERE MaHS LIKE 'HS24%'
UNION ALL
SELECT MaHS, 2, '2024-2025', N'Tốt', N'Có cố gắng' FROM HOCSINH WHERE MaHS LIKE 'HS24%';

-- Tạo kết quả giả định (Vì chưa có script tự động tính tổng kết năm)
INSERT INTO KETQUA (MaHS, NamHoc, DTB_Nam, XepLoaiHocLuc, XepLoaiHanhKiem, KetQua) VALUES
('HS2401', '2024-2025', 8.2, N'Giỏi', N'Tốt', N'Lên lớp'),
('HS2402', '2024-2025', 7.5, N'Khá', N'Tốt', N'Lên lớp'),
('HS2403', '2024-2025', 6.8, N'Khá', N'Khá', N'Lên lớp'),
('HS2404', '2024-2025', 9.0, N'Giỏi', N'Tốt', N'Lên lớp');
GO

-- =============================================================
-- 4. KIỂM TRA KẾT QUẢ
-- =============================================================
SELECT 
    H.HoTen,
    M.TenMH,
    D.HocKy,
    D.DiemMieng, D.Diem15Phut, D.Diem1Tiet, D.DiemThi,
    D.DiemTB -- Cột này sẽ tự động hiện số do SQL tự tính
FROM DIEM D
JOIN HOCSINH H ON D.MaHS = H.MaHS
JOIN MONHOC M ON D.MaMH = M.MaMH
WHERE D.NamHoc = '2024-2025'
ORDER BY H.MaHS, D.HocKy, M.MaMH;