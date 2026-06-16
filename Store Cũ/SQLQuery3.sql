USE QuanLyHocSinhPTCap3;
GO

-- ==========================================================
-- 1. TẠO HỌC SINH VIP (HS_VIP_01)
-- ==========================================================
-- Xóa nếu cũ đã có để tránh lỗi trùng
DELETE FROM KETQUA WHERE MaHS = 'HS_VIP_01';
DELETE FROM HANHKIEM WHERE MaHS = 'HS_VIP_01';
DELETE FROM DIEM WHERE MaHS = 'HS_VIP_01';
DELETE FROM TAIKHOAN WHERE MaHS = 'HS_VIP_01';
DELETE FROM HOCSINH WHERE MaHS = 'HS_VIP_01';

-- Thêm học sinh vào lớp 10A1
INSERT INTO HOCSINH (MaHS, HoTen, NgaySinh, GioiTinh, DiaChi, SDT, Email, MaLop)
VALUES ('HS_VIP_01', N'Nguyễn Thị Test Full', '2008-09-09', N'Nữ', N'Biệt thự số 1', '0999999999', 'vip@school.com', 'L10A1');

-- Tạo tài khoản để đăng nhập thử (Pass: 123)
INSERT INTO TAIKHOAN (TenDangNhap, MatKhau, VaiTro, MaHS)
VALUES ('hsvip', '123', 'HocSinh', 'HS_VIP_01');

-- ==========================================================
-- 2. ĐẢM BẢO CÓ ĐỦ 10 MÔN HỌC CƠ BẢN
-- ==========================================================
-- Nếu bảng môn học thiếu, script này sẽ tự bù thêm
IF NOT EXISTS (SELECT 1 FROM MONHOC WHERE MaMH = 'MH001') INSERT INTO MONHOC VALUES ('MH001', N'Toán', 2.0);
IF NOT EXISTS (SELECT 1 FROM MONHOC WHERE MaMH = 'MH002') INSERT INTO MONHOC VALUES ('MH002', N'Ngữ Văn', 2.0);
IF NOT EXISTS (SELECT 1 FROM MONHOC WHERE MaMH = 'MH003') INSERT INTO MONHOC VALUES ('MH003', N'Tiếng Anh', 1.0);
IF NOT EXISTS (SELECT 1 FROM MONHOC WHERE MaMH = 'MH004') INSERT INTO MONHOC VALUES ('MH004', N'Vật Lý', 1.0);
IF NOT EXISTS (SELECT 1 FROM MONHOC WHERE MaMH = 'MH005') INSERT INTO MONHOC VALUES ('MH005', N'Hóa Học', 1.0);
IF NOT EXISTS (SELECT 1 FROM MONHOC WHERE MaMH = 'MH006') INSERT INTO MONHOC VALUES ('MH006', N'Sinh Học', 1.0);
IF NOT EXISTS (SELECT 1 FROM MONHOC WHERE MaMH = 'MH007') INSERT INTO MONHOC VALUES ('MH007', N'Lịch Sử', 1.0);
IF NOT EXISTS (SELECT 1 FROM MONHOC WHERE MaMH = 'MH008') INSERT INTO MONHOC VALUES ('MH008', N'Địa Lý', 1.0);
IF NOT EXISTS (SELECT 1 FROM MONHOC WHERE MaMH = 'MH009') INSERT INTO MONHOC VALUES ('MH009', N'GDCD', 1.0);
IF NOT EXISTS (SELECT 1 FROM MONHOC WHERE MaMH = 'MH010') INSERT INTO MONHOC VALUES ('MH010', N'Tin Học', 1.0);

-- ==========================================================
-- 3. NHẬP FULL ĐIỂM (CẢ NĂM)
-- ==========================================================

-- --- HỌC KỲ 1 (Điểm rất cao) ---
INSERT INTO DIEM (MaHS, MaMH, HocKy, NamHoc, DiemMieng, Diem15Phut, Diem1Tiet, DiemThi, DiemTB) VALUES
('HS_VIP_01', 'MH001', 1, '2024-2025', 10, 9.5, 9.0, 9.5, 9.4), -- Toán
('HS_VIP_01', 'MH002', 1, '2024-2025', 9.0, 8.5, 8.0, 8.5, 8.4), -- Văn
('HS_VIP_01', 'MH003', 1, '2024-2025', 10, 10, 9.5, 10,  9.9), -- Anh
('HS_VIP_01', 'MH004', 1, '2024-2025', 9.0, 9.0, 9.0, 9.0, 9.0), -- Lý
('HS_VIP_01', 'MH005', 1, '2024-2025', 8.5, 9.0, 8.5, 9.0, 8.8), -- Hóa
('HS_VIP_01', 'MH006', 1, '2024-2025', 9.5, 9.5, 9.0, 9.5, 9.4), -- Sinh
('HS_VIP_01', 'MH007', 1, '2024-2025', 8.0, 8.0, 8.5, 8.0, 8.1), -- Sử
('HS_VIP_01', 'MH008', 1, '2024-2025', 9.0, 8.5, 9.0, 9.0, 8.9), -- Địa
('HS_VIP_01', 'MH009', 1, '2024-2025', 10, 10, 10, 10, 10.0),    -- GDCD
('HS_VIP_01', 'MH010', 1, '2024-2025', 10, 9.0, 9.5, 9.5, 9.5);  -- Tin

-- --- HỌC KỲ 2 (Điểm hơi thấp hơn xíu để kéo trung bình) ---
INSERT INTO DIEM (MaHS, MaMH, HocKy, NamHoc, DiemMieng, Diem15Phut, Diem1Tiet, DiemThi, DiemTB) VALUES
('HS_VIP_01', 'MH001', 2, '2024-2025', 9.0, 9.0, 8.5, 9.0, 8.9), -- Toán
('HS_VIP_01', 'MH002', 2, '2024-2025', 8.0, 8.0, 7.5, 8.0, 7.9), -- Văn
('HS_VIP_01', 'MH003', 2, '2024-2025', 9.5, 9.5, 9.0, 9.5, 9.4), -- Anh
('HS_VIP_01', 'MH004', 2, '2024-2025', 8.5, 8.5, 8.0, 8.5, 8.4), -- Lý
('HS_VIP_01', 'MH005', 2, '2024-2025', 9.0, 9.5, 9.0, 9.5, 9.3), -- Hóa
('HS_VIP_01', 'MH006', 2, '2024-2025', 9.0, 9.0, 8.5, 9.0, 8.9), -- Sinh
('HS_VIP_01', 'MH007', 2, '2024-2025', 8.5, 8.5, 8.0, 8.5, 8.4), -- Sử
('HS_VIP_01', 'MH008', 2, '2024-2025', 9.5, 9.0, 9.5, 9.0, 9.2), -- Địa
('HS_VIP_01', 'MH009', 2, '2024-2025', 10, 10, 9.5, 10,  9.9),   -- GDCD
('HS_VIP_01', 'MH010', 2, '2024-2025', 9.0, 9.0, 9.0, 9.0, 9.0); -- Tin

-- ==========================================================
-- 4. NHẬP HẠNH KIỂM
-- ==========================================================
INSERT INTO HANHKIEM (MaHS, HocKy, NamHoc, XepLoai, NhanXet) VALUES
('HS_VIP_01', 1, '2024-2025', N'Tốt', N'Con ngoan trò giỏi, xuất sắc.'),
('HS_VIP_01', 2, '2024-2025', N'Tốt', N'Giữ vững phong độ, tích cực tham gia phong trào.');

GO