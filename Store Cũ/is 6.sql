USE QuanLyHocSinhPTCap3;
GO

-- 1. XÓA DỮ LIỆU ĐIỂM CŨ ĐỂ TRÁNH TRÙNG
DELETE FROM DIEM;
GO

-- 2. TỰ ĐỘNG SINH ĐIỂM CHO TẤT CẢ HỌC SINH - TẤT CẢ MÔN HỌC (HỌC KỲ 1)
-- Sử dụng kỹ thuật CROSS JOIN để ghép mỗi Học sinh với tất cả Môn học
INSERT INTO DIEM (MaHS, MaMH, HocKy, NamHoc, DiemMieng, Diem15Phut, Diem1Tiet, DiemThi, DiemTB)
SELECT 
    HS.MaHS,
    MH.MaMH,
    1 AS HocKy, -- Học kỳ 1
    '2023-2024' AS NamHoc,
    -- Giả lập điểm ngẫu nhiên từ 5.0 đến 10.0 để dữ liệu đa dạng
    CAST(FLOOR(RAND(CHECKSUM(NEWID()))*(10-5+1)+5) AS FLOAT) AS DiemMieng,
    CAST(FLOOR(RAND(CHECKSUM(NEWID()))*(10-5+1)+5) AS FLOAT) AS Diem15Phut,
    CAST(FLOOR(RAND(CHECKSUM(NEWID()))*(10-4+1)+4) AS FLOAT) AS Diem1Tiet,
    CAST(FLOOR(RAND(CHECKSUM(NEWID()))*(10-3+1)+3) AS FLOAT) AS DiemThi,
    0 -- Điểm TB tạm thời để là 0, sẽ tính lại bên dưới
FROM HOCSINH HS
CROSS JOIN MONHOC MH;
GO

-- 3. CẬP NHẬT LẠI ĐIỂM TRUNG BÌNH CHUẨN XÁC
-- Công thức: (Miệng + 15p + 1Tiết*2 + Thi*3) / 7
UPDATE DIEM
SET DiemTB = ROUND((DiemMieng + Diem15Phut + Diem1Tiet * 2 + DiemThi * 3) / 7, 1);
GO

-- 4. CHỈNH SỬA MỘT VÀI HỌC SINH ĐỂ CÓ XẾP LOẠI CỤ THỂ (Dễ test)

-- >> HS001 (Hùng): Cho học GIỎI toàn diện (Điểm cao)
UPDATE DIEM 
SET DiemMieng=9, Diem15Phut=9, Diem1Tiet=9.5, DiemThi=10, DiemTB=9.6 
WHERE MaHS = 'HS001';

-- >> HS002 (Lan): Cho học KHÁ
UPDATE DIEM 
SET DiemMieng=7, Diem15Phut=7.5, Diem1Tiet=8, DiemThi=7.5, DiemTB=7.6 
WHERE MaHS = 'HS002';

-- >> HS005 (Nam): Cho học YẾU một vài môn để test rớt môn
UPDATE DIEM 
SET DiemThi=2, Diem1Tiet=3, DiemTB=3.5 
WHERE MaHS = 'HS005' AND MaMH IN ('MH001', 'MH004'); -- Yếu Toán, Lý

GO

-- 5. XEM KẾT QUẢ
SELECT 
    D.MaHS, 
    HS.HoTen, 
    MH.TenMH, 
    D.DiemTB 
FROM DIEM D
JOIN HOCSINH HS ON D.MaHS = HS.MaHS
JOIN MONHOC MH ON D.MaMH = MH.MaMH
ORDER BY D.MaHS, D.MaMH;
GO