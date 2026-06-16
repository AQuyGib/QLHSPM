USE QuanLyHocSinhPTCap3;
GO

-- =============================================
-- XÓA DỮ LIỆU CŨ (NẾU MUỐN RESET)
-- Lưu ý: Chạy ngược từ bảng con lên bảng cha
-- =============================================
/*
DELETE FROM TAIKHOAN;
DELETE FROM KETQUA;
DELETE FROM HANHKIEM;
DELETE FROM DIEM;
DELETE FROM PHANCONG;
DELETE FROM HOCSINH;
DELETE FROM LOP;
DELETE FROM MONHOC;
DELETE FROM PHUHUYNH;
DELETE FROM GIAOVIEN;
*/

-- =============================================
-- 1. INSERT GIÁO VIÊN (3 GV)
-- =============================================
INSERT INTO GIAOVIEN (MaGV, HoTenGV, GioiTinh, NgaySinh, SDT, Email, MonDay, DiaChi) VALUES
('GV001', N'Nguyễn Văn An', N'Nam', '1985-05-10', '0901234567', 'an.nguyen@school.edu.vn', N'Toán', N'TP.HCM'),
('GV002', N'Trần Thị Bích', N'Nữ', '1990-08-20', '0902345678', 'bich.tran@school.edu.vn', N'Ngữ Văn', N'TP.HCM'),
('GV003', N'Lê Hoàng Cường', N'Nam', '1988-12-15', '0903456789', 'cuong.le@school.edu.vn', N'Vật Lý', N'Hà Nội');

-- =============================================
-- 2. INSERT PHỤ HUYNH (2 PH)
-- =============================================
INSERT INTO PHUHUYNH (MaPH, HoTenPH, SDT, Email, DiaChi, MoiQuanHe, NgheNghiep) VALUES
('PH001', N'Phạm Văn Dũng', '0911111111', 'dung.pham@mail.com', N'Quận 1, TP.HCM', N'Bố', N'Kỹ sư'),
('PH002', N'Hoàng Thị Lan', '0922222222', 'lan.hoang@mail.com', N'Quận 3, TP.HCM', N'Mẹ', N'Giáo viên');

-- =============================================
-- 3. INSERT MÔN HỌC (5 Môn)
-- =============================================
INSERT INTO MONHOC (MaMH, TenMH, HeSo) VALUES
('MH001', N'Toán', 2.0),
('MH002', N'Ngữ Văn', 2.0),
('MH003', N'Vật Lý', 1.0),
('MH004', N'Hóa Học', 1.0),
('MH005', N'Tiếng Anh', 1.0);

-- =============================================
-- 4. INSERT LỚP (2 Lớp - GV001 và GV002 chủ nhiệm)
-- =============================================
INSERT INTO LOP (MaLop, TenLop, MaGV_CN, Khoi, NamHoc, SiSoToiDa) VALUES
('L10A1', N'10A1', 'GV001', 10, '2024-2025', 40),
('L11B1', N'11B1', 'GV002', 11, '2024-2025', 35);

-- =============================================
-- 5. INSERT HỌC SINH (3 HS)
-- =============================================
INSERT INTO HOCSINH (MaHS, HoTen, NgaySinh, GioiTinh, DiaChi, SDT, Email, MaLop, MaPH) VALUES
('HS001', N'Nguyễn Tuấn Kiệt', '2008-01-01', N'Nam', N'Quận 1', '0123456789', 'kiet@mail.com', 'L10A1', 'PH001'),
('HS002', N'Lê Minh Thư', '2008-03-15', N'Nữ', N'Quận 3', '0123987654', 'thu@mail.com', 'L10A1', 'PH002'),
('HS003', N'Trần Văn Hùng', '2007-07-20', N'Nam', N'Quận 5', '0987654321', 'hung@mail.com', 'L11B1', 'PH001');

-- =============================================
-- 6. INSERT PHÂN CÔNG GIẢNG DẠY
-- =============================================
-- GV001 dạy Toán lớp 10A1 và 11B1
INSERT INTO PHANCONG (MaGV, MaMH, MaLop, NamHoc) VALUES ('GV001', 'MH001', 'L10A1', '2024-2025');
INSERT INTO PHANCONG (MaGV, MaMH, MaLop, NamHoc) VALUES ('GV001', 'MH001', 'L11B1', '2024-2025');
-- GV002 dạy Văn lớp 10A1
INSERT INTO PHANCONG (MaGV, MaMH, MaLop, NamHoc) VALUES ('GV002', 'MH002', 'L10A1', '2024-2025');
-- GV003 dạy Lý lớp 10A1
INSERT INTO PHANCONG (MaGV, MaMH, MaLop, NamHoc) VALUES ('GV003', 'MH003', 'L10A1', '2024-2025');

-- =============================================
-- 7. INSERT ĐIỂM (Test Form 8 & 11)
-- =============================================
-- HS001 (Giỏi): Toán 9, Văn 8, Lý 9
INSERT INTO DIEM (MaHS, MaMH, HocKy, NamHoc, DiemMieng, Diem15Phut, Diem1Tiet, DiemThi, DiemTB) VALUES 
('HS001', 'MH001', 1, '2024-2025', 9.0, 9.5, 9.0, 9.0, 9.1), -- Toán
('HS001', 'MH002', 1, '2024-2025', 8.0, 8.5, 8.0, 8.5, 8.3), -- Văn
('HS001', 'MH003', 1, '2024-2025', 9.0, 10.0, 9.5, 9.0, 9.3); -- Lý

-- HS002 (Khá): Toán 7, Văn 6, Lý 8
INSERT INTO DIEM (MaHS, MaMH, HocKy, NamHoc, DiemMieng, Diem15Phut, Diem1Tiet, DiemThi, DiemTB) VALUES 
('HS002', 'MH001', 1, '2024-2025', 7.0, 7.5, 6.5, 7.0, 7.0),
('HS002', 'MH002', 1, '2024-2025', 6.0, 6.5, 6.0, 6.5, 6.3),
('HS002', 'MH003', 1, '2024-2025', 8.0, 8.0, 8.5, 8.0, 8.1);

-- =============================================
-- 8. INSERT HẠNH KIỂM (Test Form 9)
-- =============================================
INSERT INTO HANHKIEM (MaHS, HocKy, NamHoc, XepLoai, NhanXet) VALUES
('HS001', 1, '2024-2025', N'Tốt', N'Ngoan, lễ phép, chăm học'),
('HS002', 1, '2024-2025', N'Khá', N'Còn nói chuyện trong giờ học'),
('HS001', 2, '2024-2025', N'Tốt', N'Duy trì phong độ tốt');

-- =============================================
-- 9. INSERT TÀI KHOẢN (Test Form 1)
-- =============================================
-- Pass mặc định: 123 (Thực tế nên mã hóa MD5/SHA)
INSERT INTO TAIKHOAN (TenDangNhap, MatKhau, VaiTro, MaGV, MaHS) VALUES
('admin', '123', 'QuanTri', NULL, NULL),
('gv001', '123', 'GiaoVien', 'GV001', NULL),
('gv002', '123', 'GiaoVien', 'GV002', NULL),
('hs001', '123', 'HocSinh', NULL, 'HS001');

GO