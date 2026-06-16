USE QuanLyHocSinhPTCap3;
GO

-- =============================================================
-- 1. THÊM 10 HỌC SINH MỚI (NIÊN KHÓA 2025-2026)
-- =============================================================
-- Giả sử:
-- 4 em vào lớp 10A1 (Sinh năm 2010)
-- 3 em vào lớp 11B1 (Sinh năm 2009)
-- 3 em vào lớp 12C1 (Sinh năm 2008)

INSERT INTO HOCSINH (MaHS, HoTen, NgaySinh, GioiTinh, DiaChi, SDT, Email, MaLop, TrangThai) VALUES
-- Lớp 10A1 (HS mới tuyển)
('HS2501', N'Trần Văn Tương Lai', '2010-01-10', N'Nam', N'Hà Nội', '0991112222', 'tuonglai@st.edu', 'L10A1', N'Đang học'),
('HS2502', N'Lê Thị Năm Hai Lăm', '2010-02-15', N'Nữ', N'Hà Nội', '0991113333', 'nam25@st.edu', 'L10A1', N'Đang học'),
('HS2503', N'Nguyễn Bá Kỷ Nguyên', '2010-03-20', N'Nam', N'Hà Nội', '0991114444', 'kynguyen@st.edu', 'L10A1', N'Đang học'),
('HS2504', N'Phạm Thị Đổi Mới', '2010-04-25', N'Nữ', N'Hà Nội', '0991115555', 'doimoi@st.edu', 'L10A1', N'Đang học'),

-- Lớp 11B1
('HS2505', N'Vũ Văn Tiến Bộ', '2009-05-05', N'Nam', N'Hà Nội', '0991116666', 'tienbo@st.edu', 'L11B1', N'Đang học'),
('HS2506', N'Đặng Thị Phát Triển', '2009-06-06', N'Nữ', N'Hà Nội', '0991117777', 'phattrien@st.edu', 'L11B1', N'Đang học'),
('HS2507', N'Bùi Văn Hiện Đại', '2009-07-07', N'Nam', N'Hà Nội', '0991118888', 'hiendai@st.edu', 'L11B1', N'Đang học'),

-- Lớp 12C1
('HS2508', N'Hồ Thị Thành Công', '2008-08-08', N'Nữ', N'Hà Nội', '0991119999', 'thanhcong@st.edu', 'L12C1', N'Đang học'),
('HS2509', N'Đỗ Văn Tốt Nghiệp', '2008-09-09', N'Nam', N'Hà Nội', '0991110000', 'totnghiep@st.edu', 'L12C1', N'Đang học'),
('HS2510', N'Ngô Thị Đại Học', '2008-10-10', N'Nữ', N'Hà Nội', '0991111234', 'daihoc@st.edu', 'L12C1', N'Đang học');
GO

-- =============================================================
-- 2. TẠO DỮ LIỆU ĐIỂM CHO NĂM 2025-2026 (ĐỂ BẠN TEST FORM)
-- =============================================================
-- Lưu ý: Chỉ tạo điểm cho 10 học sinh mới này (Mã bắt đầu bằng HS25)

INSERT INTO DIEM (MaHS, MaMH, HocKy, NamHoc, DiemMieng, Diem15Phut, Diem1Tiet, DiemThi, DiemTB)
SELECT 
    HS.MaHS,
    MH.MaMH,
    1 AS HocKy,         -- Học Kỳ 1
    '2025-2026' AS NamHoc, -- Năm học tương lai
    -- Tạo điểm ngẫu nhiên (nếu bạn muốn ô trống để tự nhập thì thay các dòng RAND() bằng 0 hoặc NULL)
    CAST(FLOOR(RAND(CHECKSUM(NEWID()))*(10-6+1)+6) AS FLOAT) AS DiemMieng,
    CAST(FLOOR(RAND(CHECKSUM(NEWID()))*(10-5+1)+5) AS FLOAT) AS Diem15Phut,
    CAST(FLOOR(RAND(CHECKSUM(NEWID()))*(10-5+1)+5) AS FLOAT) AS Diem1Tiet,
    CAST(FLOOR(RAND(CHECKSUM(NEWID()))*(10-4+1)+4) AS FLOAT) AS DiemThi,
    0
FROM HOCSINH HS
CROSS JOIN MONHOC MH
WHERE HS.MaHS LIKE 'HS25%'; -- Chỉ chọn các học sinh mới thêm
GO

-- 3. CẬP NHẬT ĐIỂM TRUNG BÌNH CHO NĂM 2025-2026
UPDATE DIEM
SET DiemTB = ROUND((DiemMieng + Diem15Phut + Diem1Tiet * 2 + DiemThi * 3) / 7, 1)
WHERE NamHoc = '2025-2026';
GO