USE QuanLyHocSinhPTCap3;
GO

-- =============================================
-- 1. INSERT MÔN HỌC (10 Môn)
-- =============================================
INSERT INTO MONHOC (MaMH, TenMH, HeSo) VALUES
('MH01', N'Toán học', 2.0),
('MH02', N'Vật lý', 1.0),
('MH03', N'Hóa học', 1.0),
('MH04', N'Sinh học', 1.0),
('MH05', N'Tin học', 1.0),
('MH06', N'Ngữ văn', 2.0),
('MH07', N'Lịch sử', 1.0),
('MH08', N'Địa lý', 1.0),
('MH09', N'Tiếng Anh', 2.0),
('MH10', N'GDCD', 1.0);
GO

-- =============================================
-- 2. INSERT GIÁO VIÊN (10 Giáo viên)
-- =============================================
INSERT INTO GIAOVIEN (MaGV, HoTenGV, GioiTinh, NgaySinh, SDT, Email, MonDay, DiaChi) VALUES
('GV01', N'Nguyễn Văn An', N'Nam', '1980-05-10', '0901234567', 'an.nv@school.edu.vn', N'Toán học', N'Hà Nội'),
('GV02', N'Trần Thị Bích', N'Nữ', '1985-08-20', '0902234567', 'bich.tt@school.edu.vn', N'Ngữ văn', N'Hà Nội'),
('GV03', N'Lê Hoàng Cường', N'Nam', '1990-12-15', '0903234567', 'cuong.lh@school.edu.vn', N'Tiếng Anh', N'Hà Nội'),
('GV04', N'Phạm Thu Dung', N'Nữ', '1988-02-28', '0904234567', 'dung.pt@school.edu.vn', N'Vật lý', N'Hà Nam'),
('GV05', N'Hoàng Văn Em', N'Nam', '1992-07-07', '0905234567', 'em.hv@school.edu.vn', N'Hóa học', N'Nam Định'),
('GV06', N'Đỗ Thị Mai', N'Nữ', '1983-11-11', '0906234567', 'mai.dt@school.edu.vn', N'Sinh học', N'Hà Nội'),
('GV07', N'Vũ Văn Giang', N'Nam', '1989-09-09', '0907234567', 'giang.vv@school.edu.vn', N'Tin học', N'Hưng Yên'),
('GV08', N'Ngô Thị Hoa', N'Nữ', '1991-04-30', '0908234567', 'hoa.nt@school.edu.vn', N'Lịch sử', N'Hà Nội'),
('GV09', N'Bùi Văn Hùng', N'Nam', '1986-06-01', '0909234567', 'hung.bv@school.edu.vn', N'Địa lý', N'Bắc Ninh'),
('GV10', N'Dương Thị Yến', N'Nữ', '1993-10-20', '0910234567', 'yen.dt@school.edu.vn', N'GDCD', N'Hà Nội');
GO

-- =============================================
-- 3. INSERT LỚP (Năm học 2025-2026)
-- =============================================
-- Tạo 3 lớp đại diện cho 3 khối
INSERT INTO LOP (MaLop, TenLop, MaGV_CN, Khoi, NamHoc, SiSoToiDa) VALUES
('L10A1', N'10A1', 'GV01', 10, '2025-2026', 40),
('L11B2', N'11B2', 'GV02', 11, '2025-2026', 40),
('L12C3', N'12C3', 'GV03', 12, '2025-2026', 45);
GO

-- =============================================
-- 4. INSERT PHỤ HUYNH
-- =============================================
INSERT INTO PHUHUYNH (MaPH, HoTenPH, SDT, Email, DiaChi, MoiQuanHe, NgheNghiep) VALUES
('PH01', N'Nguyễn Văn Ba', '0988111222', 'ba.nguyen@mail.com', N'Cầu Giấy, HN', N'Bố', N'Kỹ sư'),
('PH02', N'Trần Thị Mẹ', '0988222333', 'me.tran@mail.com', N'Đống Đa, HN', N'Mẹ', N'Giáo viên'),
('PH03', N'Lê Văn Phụ', '0988333444', 'phu.le@mail.com', N'Thanh Xuân, HN', N'Bố', N'Bác sĩ'),
('PH04', N'Phạm Thị Huynh', '0988444555', 'huynh.pham@mail.com', N'Ba Đình, HN', N'Mẹ', N'Kinh doanh');
GO

-- =============================================
-- 5. INSERT HỌC SINH
-- =============================================
INSERT INTO HOCSINH (MaHS, HoTen, NgaySinh, GioiTinh, DiaChi, SDT, Email, MaLop, MaPH, TrangThai) VALUES
('HS001', N'Nguyễn Văn Tuấn', '2010-01-15', N'Nam', N'Cầu Giấy, HN', '0333111001', 'tuan.nv@st.edu.vn', 'L10A1', 'PH01', N'Đang học'),
('HS002', N'Trần Thị Lan', '2010-05-20', N'Nữ', N'Đống Đa, HN', '0333111002', 'lan.tt@st.edu.vn', 'L10A1', 'PH02', N'Đang học'),
('HS003', N'Lê Minh Khôi', '2009-08-10', N'Nam', N'Thanh Xuân, HN', '0333111003', 'khoi.lm@st.edu.vn', 'L11B2', 'PH03', N'Đang học'),
('HS004', N'Phạm Ngọc Hân', '2008-12-25', N'Nữ', N'Ba Đình, HN', '0333111004', 'han.pn@st.edu.vn', 'L12C3', 'PH04', N'Đang học');
GO

-- =============================================
-- 6. INSERT PHÂN LỚP (Lịch sử lớp học)
-- =============================================
INSERT INTO PHANLOP (MaHS, MaLop, NamHoc) VALUES
('HS001', 'L10A1', '2025-2026'),
('HS002', 'L10A1', '2025-2026'),
('HS003', 'L11B2', '2025-2026'),
('HS004', 'L12C3', '2025-2026');
GO

-- =============================================
-- 7. INSERT PHÂN CÔNG GIẢNG DẠY
-- =============================================
-- Phân công giáo viên dạy các môn cho lớp 10A1 năm 2025-2026
INSERT INTO PHANCONG (MaGV, MaMH, MaLop, NamHoc) VALUES
('GV01', 'MH01', 'L10A1', '2025-2026'), -- GV01 dạy Toán 10A1
('GV02', 'MH06', 'L10A1', '2025-2026'), -- GV02 dạy Văn 10A1
('GV03', 'MH09', 'L10A1', '2025-2026'), -- GV03 dạy Anh 10A1
('GV04', 'MH02', 'L10A1', '2025-2026'), -- GV04 dạy Lý 10A1
('GV05', 'MH03', 'L10A1', '2025-2026'); -- GV05 dạy Hóa 10A1
GO

-- =============================================
-- 8. INSERT TÀI KHOẢN
-- =============================================
INSERT INTO TAIKHOAN (TenDangNhap, MatKhau, VaiTro, MaGV, MaHS) VALUES
('admin', '123456', 'QuanTri', NULL, NULL),
('gv01', '123456', 'GiaoVien', 'GV01', NULL),
('gv02', '123456', 'GiaoVien', 'GV02', NULL),
('hs001', '123456', 'HocSinh', NULL, 'HS001'),
('hs002', '123456', 'HocSinh', NULL, 'HS002');
GO

-- =============================================
-- 9. INSERT ĐIỂM (QUAN TRỌNG: Cả HK1 và HK2)
-- =============================================
-- Lưu ý: DiemTB để NULL để sau đó chạy lệnh UPDATE tính toán tự động
-- Mẫu: Học sinh HS001 (Lớp 10A1)

-- HỌC KỲ 1 (HS001)
INSERT INTO DIEM (MaHS, MaMH, HocKy, NamHoc, DiemMieng, Diem15Phut, Diem1Tiet, DiemThi, DiemTB) VALUES
('HS001', 'MH01', 1, '2025-2026', 9.0, 8.5, 8.0, 9.0, NULL), -- Toán
('HS001', 'MH02', 1, '2025-2026', 8.0, 7.5, 7.0, 8.0, NULL), -- Lý
('HS001', 'MH03', 1, '2025-2026', 7.0, 7.0, 6.5, 7.5, NULL), -- Hóa
('HS001', 'MH06', 1, '2025-2026', 8.5, 8.0, 8.0, 8.5, NULL), -- Văn
('HS001', 'MH09', 1, '2025-2026', 9.5, 9.0, 9.0, 9.5, NULL); -- Anh

-- HỌC KỲ 2 (HS001)
INSERT INTO DIEM (MaHS, MaMH, HocKy, NamHoc, DiemMieng, Diem15Phut, Diem1Tiet, DiemThi, DiemTB) VALUES
('HS001', 'MH01', 2, '2025-2026', 9.5, 9.0, 8.5, 9.5, NULL),
('HS001', 'MH02', 2, '2025-2026', 8.5, 8.0, 8.0, 8.5, NULL),
('HS001', 'MH03', 2, '2025-2026', 7.5, 8.0, 7.5, 8.0, NULL),
('HS001', 'MH06', 2, '2025-2026', 9.0, 8.5, 8.5, 9.0, NULL),
('HS001', 'MH09', 2, '2025-2026', 10.0, 9.5, 9.5, 10.0, NULL);

-- HỌC KỲ 1 (HS002) - Học sinh khác
INSERT INTO DIEM (MaHS, MaMH, HocKy, NamHoc, DiemMieng, Diem15Phut, Diem1Tiet, DiemThi, DiemTB) VALUES
('HS002', 'MH01', 1, '2025-2026', 6.0, 6.5, 5.0, 6.0, NULL),
('HS002', 'MH06', 1, '2025-2026', 8.0, 8.5, 8.0, 8.5, NULL);

-- HỌC KỲ 2 (HS002)
INSERT INTO DIEM (MaHS, MaMH, HocKy, NamHoc, DiemMieng, Diem15Phut, Diem1Tiet, DiemThi, DiemTB) VALUES
('HS002', 'MH01', 2, '2025-2026', 7.0, 7.0, 6.5, 7.0, NULL),
('HS002', 'MH06', 2, '2025-2026', 8.5, 9.0, 8.5, 9.0, NULL);
GO

-- =============================================
-- 10. CẬP NHẬT ĐIỂM TRUNG BÌNH (Chạy lệnh bạn đã cung cấp)
-- =============================================
UPDATE DIEM
SET DiemTB = ROUND((DiemMieng + Diem15Phut + Diem1Tiet * 2 + DiemThi * 3) / 7.0, 2)
WHERE DiemTB IS NULL 
  AND DiemMieng IS NOT NULL 
  AND Diem15Phut IS NOT NULL 
  AND Diem1Tiet IS NOT NULL 
  AND DiemThi IS NOT NULL;
GO

-- =============================================
-- 11. INSERT HẠNH KIỂM & KẾT QUẢ CUỐI NĂM
-- =============================================
INSERT INTO HANHKIEM (MaHS, HocKy, NamHoc, XepLoai, NhanXet) VALUES
('HS001', 1, '2025-2026', N'Tốt', N'Ngoan, chăm chỉ'),
('HS001', 2, '2025-2026', N'Tốt', N'Có tiến bộ vượt bậc'),
('HS002', 1, '2025-2026', N'Khá', N'Cần chú ý bài giảng hơn');

-- Kết quả tổng kết năm (Giả định)
INSERT INTO KETQUA (MaHS, NamHoc, DTB_Nam, XepLoaiHocLuc, XepLoaiHanhKiem, KetQua) VALUES
('HS001', '2025-2026', 8.8, N'Giỏi', N'Tốt', N'Lên lớp'),
('HS002', '2025-2026', 7.2, N'Khá', N'Khá', N'Lên lớp');
GO

USE QuanLyHocSinhPTCap3;
GO

-- =============================================================
-- TỰ ĐỘNG SINH ĐIỂM CHO TẤT CẢ CÁC MÔN CÒN THIẾU
-- =============================================================
-- Logic:
-- 1. Lấy danh sách tất cả Học sinh
-- 2. Ghép với tất cả Môn học
-- 3. Ghép với 2 Học kỳ (1 và 2)
-- 4. Chỉ thêm vào những dòng chưa có trong bảng DIEM (để tránh lỗi trùng lặp với dữ liệu cũ)
-- 5. Điểm số được sinh ngẫu nhiên từ 5.0 đến 10.0 để dữ liệu trông thực tế.

INSERT INTO DIEM (MaHS, MaMH, HocKy, NamHoc, DiemMieng, Diem15Phut, Diem1Tiet, DiemThi, DiemTB)
SELECT 
    HS.MaHS, 
    MH.MaMH, 
    HK.HocKy, 
    '2025-2026' AS NamHoc,
    -- Sinh điểm ngẫu nhiên (Công thức: 5 + Random(0..5)) -> Điểm từ 5.0 đến 10.0
    CAST(5 + (ABS(CHECKSUM(NEWID())) % 51) / 10.0 AS FLOAT) AS DiemMieng,
    CAST(5 + (ABS(CHECKSUM(NEWID())) % 51) / 10.0 AS FLOAT) AS Diem15Phut,
    CAST(4 + (ABS(CHECKSUM(NEWID())) % 61) / 10.0 AS FLOAT) AS Diem1Tiet, -- Điểm 1 tiết từ 4.0 - 10.0
    CAST(4 + (ABS(CHECKSUM(NEWID())) % 61) / 10.0 AS FLOAT) AS DiemThi,   -- Điểm thi từ 4.0 - 10.0
    NULL AS DiemTB -- Để NULL để tính sau
FROM 
    HOCSINH HS
CROSS JOIN 
    MONHOC MH
CROSS JOIN 
    (SELECT 1 AS HocKy UNION SELECT 2 AS HocKy) HK
WHERE 
    NOT EXISTS (
        SELECT 1 
        FROM DIEM D 
        WHERE D.MaHS = HS.MaHS 
          AND D.MaMH = MH.MaMH 
          AND D.HocKy = HK.HocKy 
          AND D.NamHoc = '2025-2026'
    );
GO

-- =============================================================
-- CẬP NHẬT TÍNH LẠI ĐIỂM TRUNG BÌNH CHO TOÀN BỘ DỮ LIỆU VỪA THÊM
-- =============================================================
UPDATE DIEM
SET DiemTB = ROUND((DiemMieng + Diem15Phut + Diem1Tiet * 2 + DiemThi * 3) / 7.0, 2)
WHERE NamHoc = '2025-2026';
GO

-- =============================================================
-- KIỂM TRA KẾT QUẢ
-- =============================================================
-- Xem bảng điểm đầy đủ của HS001 làm ví dụ
SELECT 
    TenMH, 
    HocKy, 
    DiemMieng, Diem15Phut, Diem1Tiet, DiemThi, 
    DiemTB
FROM DIEM d
JOIN MONHOC m ON d.MaMH = m.MaMH
WHERE MaHS = 'HS001' AND NamHoc = '2025-2026'
ORDER BY HocKy, MaMH;