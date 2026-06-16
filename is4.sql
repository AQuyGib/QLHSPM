USE QuanLyHocSinhPTCap3;
GO

-- =============================================
-- 1. XÓA DỮ LIỆU CŨ (NẾU CÓ) ĐỂ TRÁNH TRÙNG LẶP
-- =============================================
/*
DELETE FROM TAIKHOAN;
DELETE FROM KETQUA;
DELETE FROM HANHKIEM;
DELETE FROM DIEM;
DELETE FROM PHANCONG;
DELETE FROM HOCSINH;
DELETE FROM LOP;
DELETE FROM PHUHUYNH;
DELETE FROM MONHOC;
DELETE FROM GIAOVIEN;
GO
*/
-- =============================================
-- 2. THÊM DỮ LIỆU BẢNG MÔN HỌC (8 Môn)
-- =============================================
INSERT INTO MONHOC (MaMH, TenMH, HeSo) VALUES
('MH001', N'Toán Học', 2.0),
('MH002', N'Ngữ Văn', 2.0),
('MH003', N'Tiếng Anh', 1.0),
('MH004', N'Vật Lý', 1.0),
('MH005', N'Hóa Học', 1.0),
('MH006', N'Sinh Học', 1.0),
('MH007', N'Lịch Sử', 1.0),
('MH008', N'Địa Lý', 1.0);

-- =============================================
-- 3. THÊM DỮ LIỆU BẢNG GIÁO VIÊN (6 GV)
-- =============================================
INSERT INTO GIAOVIEN (MaGV, HoTenGV, GioiTinh, NgaySinh, SDT, Email, MonDay, DiaChi, TrangThai) VALUES
('GV001', N'Nguyễn Văn An', N'Nam', '1985-05-15', '0901234567', 'an.nguyen@school.edu.vn', N'Toán Học', N'Hà Nội', N'Đang dạy'),
('GV002', N'Trần Thị Bích', N'Nữ', '1990-08-20', '0902345678', 'bich.tran@school.edu.vn', N'Ngữ Văn', N'Hà Nội', N'Đang dạy'),
('GV003', N'Lê Hoàng Cường', N'Nam', '1988-12-10', '0903456789', 'cuong.le@school.edu.vn', N'Vật Lý', N'Hà Nội', N'Đang dạy'),
('GV004', N'Phạm Thu Dung', N'Nữ', '1992-02-25', '0904567890', 'dung.pham@school.edu.vn', N'Tiếng Anh', N'Hà Nội', N'Đang dạy'),
('GV005', N'Hoàng Văn Em', N'Nam', '1980-11-11', '0905678901', 'em.hoang@school.edu.vn', N'Hóa Học', N'Hà Nội', N'Đang dạy'),
('GV006', N'Vũ Thị Hoa', N'Nữ', '1995-07-07', '0906789012', 'hoa.vu@school.edu.vn', N'Sinh Học', N'Hà Nội', N'Nghỉ thai sản');

-- =============================================
-- 4. THÊM DỮ LIỆU BẢNG LỚP (3 Lớp đại diện 3 Khối)
-- =============================================
-- GV001 chủ nhiệm 10A1, GV002 chủ nhiệm 11B1, GV003 chủ nhiệm 12C1
INSERT INTO LOP (MaLop, TenLop, MaGV_CN, Khoi, NamHoc, SiSoToiDa) VALUES
('L10A1', '10A1', 'GV001', 10, '2023-2024', 40),
('L11B1', '11B1', 'GV002', 11, '2023-2024', 40),
('L12C1', '12C1', 'GV003', 12, '2023-2024', 40);

-- =============================================
-- 5. THÊM DỮ LIỆU PHỤ HUYNH (5 PH)
-- =============================================
INSERT INTO PHUHUYNH (MaPH, HoTenPH, SDT, Email, DiaChi, MoiQuanHe, NgheNghiep) VALUES
('PH001', N'Nguyễn Văn Ba', '0911111111', 'ba.nguyen@mail.com', N'Cầu Giấy, HN', N'Bố', N'Kỹ sư'),
('PH002', N'Trần Thị Mẹ', '0922222222', 'me.tran@mail.com', N'Đống Đa, HN', N'Mẹ', N'Bác sĩ'),
('PH003', N'Lê Văn Cha', '0933333333', 'cha.le@mail.com', N'Thanh Xuân, HN', N'Bố', N'Kinh doanh'),
('PH004', N'Phạm Thị Má', '0944444444', 'ma.pham@mail.com', N'Hoàng Mai, HN', N'Mẹ', N'Giáo viên'),
('PH005', N'Vũ Văn Phụ', '0955555555', 'phu.vu@mail.com', N'Ba Đình, HN', N'Bố', N'Công an');

-- =============================================
-- 6. THÊM DỮ LIỆU HỌC SINH (10 HS để test biểu đồ)
-- =============================================
INSERT INTO HOCSINH (MaHS, HoTen, NgaySinh, GioiTinh, DiaChi, SDT, Email, MaLop, MaPH, TrangThai) VALUES
-- Lớp 10A1 (5 em)
('HS001', N'Nguyễn Văn Hùng', '2008-01-01', N'Nam', N'Cầu Giấy', '0981111111', 'hung@st.edu', 'L10A1', 'PH001', N'Đang học'),
('HS002', N'Trần Thị Lan', '2008-02-02', N'Nữ', N'Đống Đa', '0982222222', 'lan@st.edu', 'L10A1', 'PH002', N'Đang học'),
('HS003', N'Lê Văn Minh', '2008-03-03', N'Nam', N'Thanh Xuân', '0983333333', 'minh@st.edu', 'L10A1', 'PH003', N'Đang học'),
('HS004', N'Phạm Thị Mai', '2008-04-04', N'Nữ', N'Hoàng Mai', '0984444444', 'mai@st.edu', 'L10A1', 'PH004', N'Đang học'),
('HS005', N'Hoàng Văn Nam', '2008-05-05', N'Nam', N'Ba Đình', '0985555555', 'nam@st.edu', 'L10A1', 'PH005', N'Đang học'),

-- Lớp 11B1 (3 em)
('HS006', N'Vũ Thị Ngọc', '2007-06-06', N'Nữ', N'Tây Hồ', '0986666666', 'ngoc@st.edu', 'L11B1', NULL, N'Đang học'),
('HS007', N'Đỗ Văn Quyết', '2007-07-07', N'Nam', N'Hai Bà Trưng', '0987777777', 'quyet@st.edu', 'L11B1', NULL, N'Đang học'),
('HS008', N'Bùi Thị Hoa', '2007-08-08', N'Nữ', N'Long Biên', '0988888888', 'hoa@st.edu', 'L11B1', NULL, N'Đang học'),

-- Lớp 12C1 (2 em)
('HS009', N'Ngô Văn Tài', '2006-09-09', N'Nam', N'Hà Đông', '0989999999', 'tai@st.edu', 'L12C1', NULL, N'Đang học'),
('HS010', N'Dương Thị Yến', '2006-10-10', N'Nữ', N'Nam Từ Liêm', '0980000000', 'yen@st.edu', 'L12C1', NULL, N'Đang học');

-- =============================================
-- 7. THÊM DỮ LIỆU PHÂN CÔNG (Test Form Phân Công)
-- =============================================
-- GV001 dạy Toán lớp 10A1, GV002 dạy Văn 10A1, GV003 dạy Lý 10A1
INSERT INTO PHANCONG (MaGV, MaMH, MaLop, NamHoc) VALUES
('GV001', 'MH001', 'L10A1', '2023-2024'),
('GV002', 'MH002', 'L10A1', '2023-2024'),
('GV003', 'MH004', 'L10A1', '2023-2024'),
('GV004', 'MH003', 'L11B1', '2023-2024'),
('GV005', 'MH005', 'L12C1', '2023-2024');

-- =============================================
-- 8. THÊM DỮ LIỆU ĐIỂM (Test Form Nhập Điểm)
-- =============================================
-- Điểm Toán (MH001) của HS001 (Hùng) HK1
INSERT INTO DIEM (MaHS, MaMH, HocKy, NamHoc, DiemMieng, Diem15Phut, Diem1Tiet, DiemThi, DiemTB) VALUES
('HS001', 'MH001', 1, '2023-2024', 8.0, 7.5, 8.5, 9.0, 8.5), -- Giỏi
('HS001', 'MH002', 1, '2023-2024', 7.0, 6.5, 7.0, 7.5, 7.1), -- Khá

('HS002', 'MH001', 1, '2023-2024', 5.0, 4.0, 5.5, 6.0, 5.5), -- Trung bình
('HS002', 'MH002', 1, '2023-2024', 8.0, 8.5, 9.0, 8.5, 8.6); -- Giỏi

-- =============================================
-- 9. THÊM DỮ LIỆU HẠNH KIỂM (Test Form Hạnh Kiểm)
-- =============================================
INSERT INTO HANHKIEM (MaHS, HocKy, NamHoc, XepLoai, NhanXet) VALUES
('HS001', 1, '2023-2024', N'Tốt', N'Ngoan ngoãn, lễ phép'),
('HS002', 1, '2023-2024', N'Khá', N'Còn nói chuyện riêng'),
('HS003', 1, '2023-2024', N'Trung Bình', N'Hay đi học muộn');

-- =============================================
-- 10. THÊM DỮ LIỆU KẾT QUẢ CUỐI NĂM (Test Form Tổng Kết)
-- =============================================
INSERT INTO KETQUA (MaHS, NamHoc, DTB_Nam, XepLoaiHocLuc, XepLoaiHanhKiem, KetQua) VALUES
('HS001', '2023-2024', 8.2, N'Giỏi', N'Tốt', N'Lên Lớp'),
('HS002', '2023-2024', 6.8, N'Khá', N'Khá', N'Lên Lớp');

-- =============================================
-- 11. THÊM DỮ LIỆU TÀI KHOẢN (Quan Trọng để Test Đăng Nhập)
-- =============================================
-- Mật khẩu mặc định là '123' (Nếu hệ thống chưa mã hóa MD5)
INSERT INTO TAIKHOAN (TenDangNhap, MatKhau, VaiTro, MaGV, MaHS) VALUES
('admin', 'admin', 'QuanTri', NULL, NULL),          -- Tài khoản Admin toàn quyền
('gv001', '123', 'GiaoVien', 'GV001', NULL),        -- Tài khoản Giáo viên (Thầy An)
('hs001', '123', 'HocSinh', NULL, 'HS001');         -- Tài khoản Học sinh (Em Hùng)

GO