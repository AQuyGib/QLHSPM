USE QuanLyHocSinhPTCap3;
GO

-- ================================
-- 1. THÊM DỮ LIỆU GIAOVIEN (5 dòng)
-- ================================
INSERT INTO GIAOVIEN (MaGV, HoTenGV, GioiTinh, NgaySinh, SDT, Email, MonDay, DiaChi, TrangThai) VALUES
('GV001', N'Nguyễn Văn An', N'Nam', '1980-05-15', '0901234567', 'an.nguyen@email.com', N'Toán', N'Hà Nội', N'Đang dạy'),
('GV002', N'Trần Thị Bích', N'Nữ', '1985-08-20', '0912345678', 'bich.tran@email.com', N'Ngữ Văn', N'Hà Nội', N'Đang dạy'),
('GV003', N'Lê Văn Cường', N'Nam', '1990-12-10', '0923456789', 'cuong.le@email.com', N'Tiếng Anh', N'Hà Nội', N'Đang dạy'),
('GV004', N'Phạm Thị Duyên', N'Nữ', '1988-03-25', '0934567890', 'duyen.pham@email.com', N'Vật Lý', N'Hà Nam', N'Đang dạy'),
('GV005', N'Hoàng Văn Em', N'Nam', '1992-07-30', '0945678901', 'em.hoang@email.com', N'Hóa Học', N'Hưng Yên', N'Đang dạy');

-- ================================
-- 2. THÊM DỮ LIỆU MONHOC (5 dòng)
-- ================================
INSERT INTO MONHOC (MaMH, TenMH, HeSo) VALUES
('MH001', N'Toán', 2.0),
('MH002', N'Ngữ Văn', 2.0),
('MH003', N'Tiếng Anh', 1.0),
('MH004', N'Vật Lý', 1.0),
('MH005', N'Hóa Học', 1.0);

-- ================================
-- 3. THÊM DỮ LIỆU LOP (5 dòng) - Cần MaGV
-- ================================
INSERT INTO LOP (MaLop, TenLop, MaGV_CN, Khoi, NamHoc) VALUES
('L10A1', N'10A1', 'GV001', 10, '2023-2024'),
('L10A2', N'10A2', 'GV002', 10, '2023-2024'),
('L11B1', N'11B1', 'GV003', 11, '2023-2024'),
('L11B2', N'11B2', 'GV004', 11, '2023-2024'),
('L12C1', N'12C1', 'GV005', 12, '2023-2024');

-- ================================
-- 4. THÊM DỮ LIỆU PHUHUYNH (5 dòng)
-- ================================
INSERT INTO PHUHUYNH (MaPH, HoTenPH, SDT, Email, DiaChi, MoiQuanHe) VALUES
('PH001', N'Nguyễn Văn Cha', '0987654321', 'cha.nguyen@email.com', N'Thanh Xuân, HN', N'Bố'),
('PH002', N'Trần Thị Mẹ', '0976543210', 'me.tran@email.com', N'Cầu Giấy, HN', N'Mẹ'),
('PH003', N'Lê Văn Ba', '0965432109', 'ba.le@email.com', N'Đống Đa, HN', N'Bố'),
('PH004', N'Phạm Thị Bốn', '0954321098', 'bon.pham@email.com', N'Hoàng Mai, HN', N'Mẹ'),
('PH005', N'Hoàng Văn Năm', '0943210987', 'nam.hoang@email.com', N'Ba Đình, HN', N'Bố');

-- ================================
-- 5. THÊM DỮ LIỆU HOCSINH (5 dòng) - Cần MaLop, MaPH
-- ================================
INSERT INTO HOCSINH (MaHS, HoTen, NgaySinh, GioiTinh, DiaChi, SDT, Email, MaLop, MaPH, TrangThai) VALUES
('HS001', N'Nguyễn Học Giỏi', '2008-01-01', N'Nam', N'Thanh Xuân, HN', '0321234567', 'gioi.nguyen@email.com', 'L10A1', 'PH001', N'Đang học'),
('HS002', N'Trần Chăm Chỉ', '2008-05-10', N'Nữ', N'Cầu Giấy, HN', '0331234567', 'chi.tran@email.com', 'L10A2', 'PH002', N'Đang học'),
('HS003', N'Lê Thông Minh', '2007-09-15', N'Nam', N'Đống Đa, HN', '0341234567', 'minh.le@email.com', 'L11B1', 'PH003', N'Đang học'),
('HS004', N'Phạm Sáng Tạo', '2007-11-20', N'Nữ', N'Hoàng Mai, HN', '0351234567', 'tao.pham@email.com', 'L11B2', 'PH004', N'Đang học'),
('HS005', N'Hoàng Tích Cực', '2006-02-28', N'Nam', N'Ba Đình, HN', '0361234567', 'cuc.hoang@email.com', 'L12C1', 'PH005', N'Đang học');

-- ================================
-- 6. THÊM DỮ LIỆU PHANCONG (5 dòng)
-- ================================
INSERT INTO PHANCONG (MaGV, MaMH, MaLop, NamHoc) VALUES
('GV001', 'MH001', 'L10A1', '2023-2024'), -- GV Toán dạy lớp 10A1
('GV002', 'MH002', 'L10A2', '2023-2024'), -- GV Văn dạy lớp 10A2
('GV003', 'MH003', 'L11B1', '2023-2024'), -- GV Anh dạy lớp 11B1
('GV004', 'MH004', 'L11B2', '2023-2024'), -- GV Lý dạy lớp 11B2
('GV005', 'MH005', 'L12C1', '2023-2024'); -- GV Hóa dạy lớp 12C1

-- ================================
-- 7. THÊM DỮ LIỆU DIEM (5 dòng)
-- Công thức tính mẫu: (Mieng + 15p + 1Tiet*2 + Thi*3)/7
-- ================================
INSERT INTO DIEM (MaHS, MaMH, HocKy, NamHoc, DiemMieng, Diem15Phut, Diem1Tiet, DiemThi, DiemTB) VALUES
('HS001', 'MH001', 1, '2023-2024', 9.0, 9.5, 9.0, 9.5, 9.36),
('HS002', 'MH002', 1, '2023-2024', 8.0, 8.5, 8.0, 8.5, 8.29),
('HS003', 'MH003', 1, '2023-2024', 7.0, 7.5, 7.0, 7.0, 7.07),
('HS004', 'MH004', 1, '2023-2024', 6.0, 6.5, 6.0, 6.5, 6.29),
('HS005', 'MH005', 1, '2023-2024', 5.0, 5.0, 6.0, 5.5, 5.50);

-- ================================
-- 8. THÊM DỮ LIỆU HANHKIEM (5 dòng)
-- ================================
INSERT INTO HANHKIEM (MaHS, HocKy, NamHoc, XepLoai, NhanXet) VALUES
('HS001', 1, '2023-2024', N'Tốt', N'Ngoan ngoãn, lễ phép, chăm chỉ.'),
('HS002', 1, '2023-2024', N'Tốt', N'Hòa đồng, tích cực tham gia phong trào.'),
('HS003', 1, '2023-2024', N'Khá', N'Có ý thức nhưng đôi khi còn mất trật tự.'),
('HS004', 1, '2023-2024', N'Tốt', N'Nghiêm túc trong giờ học.'),
('HS005', 1, '2023-2024', N'Trung Bình', N'Cần cố gắng chấp hành nội quy tốt hơn.');

-- ================================
-- 9. THÊM DỮ LIỆU KETQUA (5 dòng)
-- ================================
INSERT INTO KETQUA (MaHS, NamHoc, DTB_Nam, XepLoaiHocLuc, XepLoaiHanhKiem, KetQua) VALUES
('HS001', '2023-2024', 9.2, N'Giỏi', N'Tốt', N'Lên lớp'),
('HS002', '2023-2024', 8.1, N'Giỏi', N'Tốt', N'Lên lớp'),
('HS003', '2023-2024', 7.0, N'Khá', N'Khá', N'Lên lớp'),
('HS004', '2023-2024', 6.3, N'Trung Bình', N'Tốt', N'Lên lớp'),
('HS005', '2023-2024', 5.5, N'Trung Bình', N'Trung Bình', N'Thi lại');

-- ================================
-- 10. THÊM DỮ LIỆU TAIKHOAN (5 dòng)
-- ================================
INSERT INTO TAIKHOAN (TenDangNhap, MatKhau, VaiTro, MaGV, MaHS) VALUES
('admin', 'admin123', 'QuanTri', NULL, NULL),
('gv_an', '123456', 'GiaoVien', 'GV001', NULL),
('gv_bich', '123456', 'GiaoVien', 'GV002', NULL),
('hs_gioi', '123456', 'HocSinh', NULL, 'HS001'),
('hs_cham', '123456', 'HocSinh', NULL, 'HS002');


SELECT * FROM HOCSINH WHERE MaLop = 'L10A1'