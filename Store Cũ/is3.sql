USE QuanLyHocSinhPTCap3;
GO

-- 1. Thêm 10 Phụ Huynh trước (Vì Học sinh cần Mã PH)
INSERT INTO PHUHUYNH (MaPH, HoTenPH, SDT, Email, DiaChi, MoiQuanHe, NgheNghiep) VALUES
('PH0019', N'Nguyễn Văn Hùng', '0901111111', 'hung.nguyen@mail.com', N'Quận 1, TP.HCM', N'Cha', N'Kỹ sư'),
('PH0029', N'Trần Thị Mai', '0902222222', 'mai.tran@mail.com', N'Quận 3, TP.HCM', N'Mẹ', N'Giáo viên'),
('PH0039', N'Lê Văn Tám', '0903333333', 'tam.le@mail.com', N'Quận 5, TP.HCM', N'Cha', N'Bác sĩ'),
('PH0044', N'Phạm Thị Lan', '0904444444', 'lan.pham@mail.com', N'Quận 10, TP.HCM', N'Mẹ', N'Buôn bán'),
('PH0054', N'Hoàng Văn Nam', '0905555555', 'nam.hoang@mail.com', N'Bình Thạnh, TP.HCM', N'Cha', N'Nhân viên VP'),
('PH006', N'Vũ Thị Hoa', '0906666666', 'hoa.vu@mail.com', N'Gò Vấp, TP.HCM', N'Mẹ', N'Nội trợ'),
('PH007', N'Đặng Văn Bình', '0907777777', 'binh.dang@mail.com', N'Tân Bình, TP.HCM', N'Cha', N'Công nhân'),
('PH008', N'Bùi Thị Cúc', '0908888888', 'cuc.bui@mail.com', N'Phú Nhuận, TP.HCM', N'Mẹ', N'Kế toán'),
('PH009', N'Đỗ Văn Dũng', '0909999999', 'dung.do@mail.com', N'Quận 7, TP.HCM', N'Cha', N'Tài xế'),
('PH010', N'Ngô Thị Én', '0910101010', 'en.ngo@mail.com', N'Thủ Đức, TP.HCM', N'Mẹ', N'Dược sĩ');
GO

-- 2. Thêm 10 Học Sinh (Giả sử bạn đã có lớp 10A1 và 10A2)
-- Lưu ý: Nếu chưa có lớp 10A1, 10A2 thì bạn cần INSERT vào bảng LOP trước
INSERT INTO HOCSINH (MaHS, HoTen, NgaySinh, GioiTinh, DiaChi, SDT, Email, MaLop, MaPH, TrangThai) VALUES
('HS0019', N'Nguyễn Văn An', '2008-01-15', N'Nam', N'Quận 1, TP.HCM', '0981111111', 'an.nguyen@hs.edu.vn', 'L10A1', 'PH001', N'Đang học'),
('HS0029', N'Trần Thị Bích', '2008-03-20', N'Nữ', N'Quận 3, TP.HCM', '0982222222', 'bich.tran@hs.edu.vn', 'L10A1', 'PH002', N'Đang học'),
('HS0039', N'Lê Văn Cường', '2008-05-10', N'Nam', N'Quận 5, TP.HCM', '0983333333', 'cuong.le@hs.edu.vn', 'L10A1', 'PH003', N'Đang học'),
('HS0044', N'Phạm Thị Duyên', '2008-07-25', N'Nữ', N'Quận 10, TP.HCM', '0984444444', 'duyen.pham@hs.edu.vn', 'L10A1', 'PH004', N'Đang học'),
('HS0054', N'Hoàng Văn Em', '2008-09-05', N'Nam', N'Bình Thạnh, TP.HCM', '0985555555', 'em.hoang@hs.edu.vn', 'L10A1', 'PH005', N'Đang học'),
('HS006', N'Vũ Thị Phương', '2008-02-14', N'Nữ', N'Gò Vấp, TP.HCM', '0986666666', 'phuong.vu@hs.edu.vn', 'L10A2', 'PH006', N'Đang học'),
('HS007', N'Đặng Văn Giang', '2008-04-30', N'Nam', N'Tân Bình, TP.HCM', '0987777777', 'giang.dang@hs.edu.vn', 'L10A2', 'PH007', N'Đang học'),
('HS008', N'Bùi Thị Hạnh', '2008-06-01', N'Nữ', N'Phú Nhuận, TP.HCM', '0988888888', 'hanh.bui@hs.edu.vn', 'L10A2', 'PH008', N'Đang học'),
('HS009', N'Đỗ Văn Ích', '2008-08-19', N'Nam', N'Quận 7, TP.HCM', '0989999999', 'ich.do@hs.edu.vn', 'L10A2', 'PH009', N'Đang học'),
('HS010', N'Ngô Thị Kim', '2008-10-20', N'Nữ', N'Thủ Đức, TP.HCM', '0990000000', 'kim.ngo@hs.edu.vn', 'L10A2', 'PH010', N'Đang học');
GO

USE QuanLyHocSinhPTCap3;
GO

-- =============================================================
-- 1. THÊM 20 HỌC SINH ẢO VÀO LỚP 10A1 (HS_TEST_01 -> HS_TEST_20)
-- =============================================================
DECLARE @i INT = 1;
DECLARE @MaHS CHAR(10);
DECLARE @TenHS NVARCHAR(50);

WHILE @i <= 20
BEGIN
    -- Tạo mã HS: HS_T01, HS_T02...
    SET @MaHS = 'HS_T' + RIGHT('00' + CAST(@i AS VARCHAR(2)), 2);
    SET @TenHS = N'Học Sinh Test ' + CAST(@i AS NVARCHAR(2));

    -- Kiểm tra nếu chưa có thì thêm
    IF NOT EXISTS (SELECT 1 FROM HOCSINH WHERE MaHS = @MaHS)
    BEGIN
        INSERT INTO HOCSINH (MaHS, HoTen, NgaySinh, GioiTinh, DiaChi, MaLop, TrangThai)
        VALUES (@MaHS, @TenHS, '2008-01-01', CASE WHEN @i % 2 = 0 THEN N'Nữ' ELSE N'Nam' END, N'TP.HCM', 'L10A1', N'Đang học');
    END
    
    SET @i = @i + 1;
END;
GO

INSERT INTO KETQUA (MaHS, NamHoc, DTB_Nam, XepLoaiHocLuc, XepLoaiHanhKiem, KetQua) VALUES
('HS_T01', '2024-2025', 9.2, N'Giỏi', N'Tốt', N'Được lên lớp'),
('HS_T02', '2024-2025', 8.5, N'Giỏi', N'Tốt', N'Được lên lớp'),
('HS_T03', '2024-2025', 8.8, N'Giỏi', N'Tốt', N'Được lên lớp'),
('HS_T04', '2024-2025', 9.0, N'Giỏi', N'Khá', N'Được lên lớp'),
('HS_T05', '2024-2025', 8.1, N'Giỏi', N'Tốt', N'Được lên lớp'),
('HS_T06', '2024-2025', 8.3, N'Giỏi', N'Tốt', N'Được lên lớp');

-- Nhóm KHÁ (8 em)
INSERT INTO KETQUA (MaHS, NamHoc, DTB_Nam, XepLoaiHocLuc, XepLoaiHanhKiem, KetQua) VALUES
('HS_T07', '2024-2025', 7.5, N'Khá', N'Tốt', N'Được lên lớp'),
('HS_T08', '2024-2025', 7.8, N'Khá', N'Khá', N'Được lên lớp'),
('HS_T09', '2024-2025', 6.9, N'Khá', N'Tốt', N'Được lên lớp'),
('HS_T10', '2024-2025', 7.2, N'Khá', N'Trung bình', N'Được lên lớp'),
('HS_T11', '2024-2025', 7.0, N'Khá', N'Khá', N'Được lên lớp'),
('HS_T12', '2024-2025', 6.8, N'Khá', N'Tốt', N'Được lên lớp'),
('HS_T13', '2024-2025', 7.4, N'Khá', N'Khá', N'Được lên lớp'),
('HS_T14', '2024-2025', 7.6, N'Khá', N'Tốt', N'Được lên lớp');

-- Nhóm TRUNG BÌNH (4 em)
INSERT INTO KETQUA (MaHS, NamHoc, DTB_Nam, XepLoaiHocLuc, XepLoaiHanhKiem, KetQua) VALUES
('HS_T15', '2024-2025', 5.5, N'Trung Bình', N'Khá', N'Được lên lớp'),
('HS_T16', '2024-2025', 6.2, N'Trung Bình', N'Trung bình', N'Được lên lớp'),
('HS_T17', '2024-2025', 5.8, N'Trung Bình', N'Yếu', N'Ở lại lớp (Hạnh kiểm)'), -- Trường hợp đặc biệt
('HS_T18', '2024-2025', 5.0, N'Trung Bình', N'Khá', N'Được lên lớp');

-- Nhóm YẾU (2 em)
INSERT INTO KETQUA (MaHS, NamHoc, DTB_Nam, XepLoaiHocLuc, XepLoaiHanhKiem, KetQua) VALUES
('HS_T19', '2024-2025', 4.5, N'Yếu', N'Khá', N'Thi lại'),
('HS_T20', '2024-2025', 3.2, N'Kém', N'Trung bình', N'Ở lại lớp (Học lực)');