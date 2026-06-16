USE QuanLyHocSinhPTCap3;
GO

-- ==================================================================================
-- BƯỚC 0: LÀM SẠCH DỮ LIỆU CŨ (CHẠY TỪ BẢNG CON LÊN BẢNG CHA ĐỂ TRÁNH LỖI KHÓA NGOẠI)
-- ==================================================================================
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
GO
*/
-- ==================================================================================
-- BƯỚC 1: DỮ LIỆU DANH MỤC (GIÁO VIÊN, PHỤ HUYNH, MÔN HỌC)
-- ==================================================================================

-- 1. GIÁO VIÊN (6 người)
INSERT INTO GIAOVIEN (MaGV, HoTenGV, GioiTinh, NgaySinh, SDT, Email, MonDay, DiaChi) VALUES
('GV001', N'Nguyễn Văn An', N'Nam', '1980-01-15', '0901111111', 'an.nguyen@truong.edu.vn', N'Toán', N'Hà Nội'),
('GV002', N'Trần Thị Bích', N'Nữ', '1985-05-20', '0902222222', 'bich.tran@truong.edu.vn', N'Ngữ Văn', N'Hà Nội'),
('GV003', N'Lê Hoàng Cường', N'Nam', '1990-09-10', '0903333333', 'cuong.le@truong.edu.vn', N'Tiếng Anh', N'TP.HCM'),
('GV004', N'Phạm Thị Duyên', N'Nữ', '1988-12-05', '0904444444', 'duyen.pham@truong.edu.vn', N'Vật Lý', N'Đà Nẵng'),
('GV005', N'Hoàng Văn Em', N'Nam', '1992-03-25', '0905555555', 'em.hoang@truong.edu.vn', N'Hóa Học', N'Hải Phòng'),
('GV006', N'Đỗ Thị Mai', N'Nữ', '1982-07-11', '0906666666', 'mai.do@truong.edu.vn', N'Sinh Học', N'Cần Thơ');

-- 2. PHỤ HUYNH (5 người đại diện)
INSERT INTO PHUHUYNH (MaPH, HoTenPH, SDT, Email, DiaChi, MoiQuanHe, NgheNghiep) VALUES
('PH001', N'Vũ Văn Phú', '0981111111', 'phu.vu@gmail.com', N'Quận 1', N'Bố', N'Kỹ sư'),
('PH002', N'Lý Thị Mẹ', '0982222222', 'me.ly@gmail.com', N'Quận 3', N'Mẹ', N'Giáo viên'),
('PH003', N'Trương Văn Ba', '0983333333', 'ba.truong@gmail.com', N'Quận 5', N'Bố', N'Bác sĩ'),
('PH004', N'Ngô Thị Bốn', '0984444444', 'bon.ngo@gmail.com', N'Quận 7', N'Mẹ', N'Kinh doanh'),
('PH005', N'Đặng Văn Năm', '0985555555', 'nam.dang@gmail.com', N'Quận 10', N'Bố', N'Công chức');

-- 3. MÔN HỌC (10 môn phổ biến)
INSERT INTO MONHOC (MaMH, TenMH, HeSo) VALUES
('MH001', N'Toán', 2.0),
('MH002', N'Ngữ Văn', 2.0),
('MH003', N'Tiếng Anh', 1.0),
('MH004', N'Vật Lý', 1.0),
('MH005', N'Hóa Học', 1.0),
('MH006', N'Sinh Học', 1.0),
('MH007', N'Lịch Sử', 1.0),
('MH008', N'Địa Lý', 1.0),
('MH009', N'Giáo Dục CD', 1.0),
('MH010', N'Tin Học', 1.0);

-- ==================================================================================
-- BƯỚC 2: TỔ CHỨC LỚP HỌC & HỌC SINH
-- ==================================================================================

-- 4. LỚP (3 Lớp đại diện 3 khối)
INSERT INTO LOP (MaLop, TenLop, MaGV_CN, Khoi, NamHoc, SiSoToiDa) VALUES
('L10A1', N'10A1', 'GV001', 10, '2024-2025', 40),
('L11B1', N'11B1', 'GV002', 11, '2024-2025', 40),
('L12C1', N'12C1', 'GV003', 12, '2024-2025', 40);

-- 5. HỌC SINH (10 Học sinh - Phân bổ chủ yếu vào 10A1 để test)
INSERT INTO HOCSINH (MaHS, HoTen, NgaySinh, GioiTinh, DiaChi, SDT, Email, MaLop, MaPH) VALUES
-- Lớp 10A1 (6 em)
('HS001', N'Nguyễn Gia Bảo', '2009-01-01', N'Nam', N'Quận 1', '0123001', 'hs1@mail.com', 'L10A1', 'PH001'),
('HS002', N'Trần Bảo Ngọc', '2009-02-02', N'Nữ', N'Quận 3', '0123002', 'hs2@mail.com', 'L10A1', 'PH002'),
('HS003', N'Lê Minh Khôi', '2009-03-03', N'Nam', N'Quận 5', '0123003', 'hs3@mail.com', 'L10A1', 'PH003'),
('HS004', N'Phạm Thảo Nhi', '2009-04-04', N'Nữ', N'Quận 7', '0123004', 'hs4@mail.com', 'L10A1', 'PH004'),
('HS005', N'Hoàng Đức Anh', '2009-05-05', N'Nam', N'Quận 10', '0123005', 'hs5@mail.com', 'L10A1', 'PH005'),
('HS006', N'Đỗ Mai Lan', '2009-06-06', N'Nữ', N'Quận 1', '0123006', 'hs6@mail.com', 'L10A1', 'PH001'),
-- Lớp 11B1 (2 em)
('HS007', N'Vũ Tuấn Kiệt', '2008-07-07', N'Nam', N'Quận 3', '0123007', 'hs7@mail.com', 'L11B1', 'PH002'),
('HS008', N'Ngô Phương Vy', '2008-08-08', N'Nữ', N'Quận 5', '0123008', 'hs8@mail.com', 'L11B1', 'PH003'),
-- Lớp 12C1 (2 em)
('HS009', N'Đặng Hùng Dũng', '2007-09-09', N'Nam', N'Quận 7', '0123009', 'hs9@mail.com', 'L12C1', 'PH004'),
('HS010', N'Bùi Tuyết Mai', '2007-10-10', N'Nữ', N'Quận 10', '0123010', 'hs10@mail.com', 'L12C1', 'PH005');

-- ==================================================================================
-- BƯỚC 3: PHÂN CÔNG GIẢNG DẠY (Để test Form Phân Công & Nhập Điểm)
-- ==================================================================================
-- GV001 dạy Toán lớp 10A1 và 11B1
INSERT INTO PHANCONG (MaGV, MaMH, MaLop, NamHoc) VALUES ('GV001', 'MH001', 'L10A1', '2024-2025');
INSERT INTO PHANCONG (MaGV, MaMH, MaLop, NamHoc) VALUES ('GV001', 'MH001', 'L11B1', '2024-2025');
-- GV002 dạy Văn lớp 10A1
INSERT INTO PHANCONG (MaGV, MaMH, MaLop, NamHoc) VALUES ('GV002', 'MH002', 'L10A1', '2024-2025');
-- GV003 dạy Anh lớp 10A1
INSERT INTO PHANCONG (MaGV, MaMH, MaLop, NamHoc) VALUES ('GV003', 'MH003', 'L10A1', '2024-2025');
-- GV004 dạy Lý lớp 10A1
INSERT INTO PHANCONG (MaGV, MaMH, MaLop, NamHoc) VALUES ('GV004', 'MH004', 'L10A1', '2024-2025');

-- ==================================================================================
-- BƯỚC 4: NHẬP ĐIỂM (Dữ liệu quan trọng để test xếp loại)
-- Tập trung nhập cho lớp 10A1 để test đầy đủ các trường hợp
-- ==================================================================================

-- HS001: GIỎI TOÀN DIỆN (Điểm 9-10)
INSERT INTO DIEM (MaHS, MaMH, HocKy, NamHoc, DiemMieng, Diem15Phut, Diem1Tiet, DiemThi, DiemTB) VALUES
('HS001', 'MH001', 1, '2024-2025', 10, 9.5, 9.0, 9.5, 9.4), -- Toán
('HS001', 'MH002', 1, '2024-2025', 9.0, 9.0, 8.5, 9.0, 8.9), -- Văn
('HS001', 'MH003', 1, '2024-2025', 10, 10, 9.5, 10, 9.8);    -- Anh

-- HS002: KHÁ (Điểm 7-8)
INSERT INTO DIEM (MaHS, MaMH, HocKy, NamHoc, DiemMieng, Diem15Phut, Diem1Tiet, DiemThi, DiemTB) VALUES
('HS002', 'MH001', 1, '2024-2025', 8.0, 7.5, 7.0, 7.5, 7.4),
('HS002', 'MH002', 1, '2024-2025', 8.0, 8.0, 7.5, 8.0, 7.8),
('HS002', 'MH003', 1, '2024-2025', 7.0, 7.0, 6.5, 7.0, 6.9);

-- HS003: TRUNG BÌNH (Điểm 5-6)
INSERT INTO DIEM (MaHS, MaMH, HocKy, NamHoc, DiemMieng, Diem15Phut, Diem1Tiet, DiemThi, DiemTB) VALUES
('HS003', 'MH001', 1, '2024-2025', 6.0, 5.5, 5.0, 5.5, 5.4),
('HS003', 'MH002', 1, '2024-2025', 6.0, 6.0, 5.5, 6.0, 5.8),
('HS003', 'MH003', 1, '2024-2025', 5.0, 5.0, 4.5, 5.0, 4.9);

-- HS004: YẾU (Điểm thấp < 5.0 -> Ở lại lớp do học lực)
INSERT INTO DIEM (MaHS, MaMH, HocKy, NamHoc, DiemMieng, Diem15Phut, Diem1Tiet, DiemThi, DiemTB) VALUES
('HS004', 'MH001', 1, '2024-2025', 4.0, 3.5, 3.0, 3.5, 3.4),
('HS004', 'MH002', 1, '2024-2025', 5.0, 4.0, 4.0, 4.0, 4.1),
('HS004', 'MH003', 1, '2024-2025', 4.0, 3.0, 2.0, 2.0, 2.6);

-- HS005: HỌC GIỎI NHƯNG HẠNH KIỂM YẾU (Test trường hợp đặc biệt)
INSERT INTO DIEM (MaHS, MaMH, HocKy, NamHoc, DiemMieng, Diem15Phut, Diem1Tiet, DiemThi, DiemTB) VALUES
('HS005', 'MH001', 1, '2024-2025', 9.0, 9.0, 8.5, 9.0, 8.9),
('HS005', 'MH002', 1, '2024-2025', 8.0, 8.5, 8.0, 8.5, 8.3),
('HS005', 'MH003', 1, '2024-2025', 9.0, 9.0, 9.0, 9.0, 9.0);

-- HS006: Chưa nhập điểm (Test hiển thị rỗng)

-- ==================================================================================
-- BƯỚC 5: HẠNH KIỂM (Test quy tắc lên lớp)
-- ==================================================================================
INSERT INTO HANHKIEM (MaHS, HocKy, NamHoc, XepLoai, NhanXet) VALUES
('HS001', 1, '2024-2025', N'Tốt', N'Ngoan, gương mẫu'),
('HS002', 1, '2024-2025', N'Khá', N'Đôi khi còn nói chuyện'),
('HS003', 1, '2024-2025', N'Trung bình', N'Hay đi học muộn'),
('HS004', 1, '2024-2025', N'Khá', N'Cố gắng hơn'),
('HS005', 1, '2024-2025', N'Yếu', N'Vô lễ với giáo viên, đánh nhau'); -- Ở lại lớp dù học giỏi

-- ==================================================================================
-- BƯỚC 6: TÀI KHOẢN (Test Đăng nhập & Phân quyền)
-- ==================================================================================
INSERT INTO TAIKHOAN (TenDangNhap, MatKhau, VaiTro, MaGV, MaHS) VALUES
('admin', '123', 'QuanTri', NULL, NULL),
('gv001', '123', 'GiaoVien', 'GV001', NULL), -- Thầy Toán
('gv002', '123', 'GiaoVien', 'GV002', NULL), -- Cô Văn
('hs001', '123', 'HocSinh', NULL, 'HS001'), -- Học sinh Giỏi
('hs004', '123', 'HocSinh', NULL, 'HS004'); -- Học sinh Yếu

-- ==================================================================================
-- BƯỚC 7: TẠO DỮ LIỆU TỔNG KẾT MẪU (Cho Form 12 - Thống kê)
-- Phần này thêm vào bảng KETQUA để test biểu đồ ngay mà không cần bấm nút "Tổng kết"
-- ==================================================================================
-- Lớp 11B1 và 12C1 giả lập đã tổng kết xong
INSERT INTO KETQUA (MaHS, NamHoc, DTB_Nam, XepLoaiHocLuc, XepLoaiHanhKiem, KetQua) VALUES
('HS007', '2024-2025', 8.2, N'Giỏi', N'Tốt', N'Được lên lớp'),
('HS008', '2024-2025', 7.5, N'Khá', N'Khá', N'Được lên lớp'),
('HS009', '2024-2025', 6.0, N'Trung Bình', N'Tốt', N'Được lên lớp'),
('HS010', '2024-2025', 4.5, N'Yếu', N'Trung bình', N'Thi lại');

GO