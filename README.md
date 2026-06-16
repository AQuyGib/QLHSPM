# 🏫 Dự Án Quản Lý Học Sinh Trung Học Phổ Thông (QLHSPM)

[![C#](https://img.shields.io/badge/Language-C%23-blue.svg)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-brightgreen.svg)](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net472)
[![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-red.svg)](https://www.microsoft.com/en-us/sql-server/)
[![Architecture](https://img.shields.io/badge/Architecture-3--Tier-orange.svg)](#kiến-trúc-dự-án-3-tier)

Dự án **Quản lý Học sinh Trung học Phổ thông (cấp 3)** là ứng dụng desktop viết bằng ngôn ngữ **C#** trên nền tảng **Windows Forms (.NET Framework 4.7.2)** kết hợp với cơ sở dữ liệu **Microsoft SQL Server**. Dự án áp dụng kiến trúc phát triển phần mềm **3 lớp (3-Tier Architecture)** giúp tách biệt rõ ràng các nhiệm vụ xử lý và dễ dàng bảo trì.

---

## 🎯 Tính Năng Chính

Dự án cung cấp đầy đủ các chức năng quản trị và nghiệp vụ học vụ trong trường cấp 3, hỗ trợ phân quyền người dùng:

1. **Đăng nhập & Phân quyền**: Hỗ trợ 3 vai trò chính: Quản trị viên (`QuanTri`), Giáo viên (`GiaoVien`), và Học sinh (`HocSinh`).
2. **Quản lý Giáo viên**: Quản lý hồ sơ giáo viên, trạng thái công tác (đang dạy, nghỉ thai sản, đã nghỉ việc) và bộ môn phụ trách.
3. **Quản lý Học sinh & Phụ huynh**: Tiếp nhận học sinh mới, xếp lớp học, quản lý thông tin liên hệ của phụ huynh đi kèm với học sinh tương ứng.
4. **Quản lý Lớp học**: Quản lý danh sách lớp, sĩ số tối đa của từng lớp theo niên khóa/năm học và khối lớp (Khối 10, 11, 12).
5. **Phân công giảng dạy**: Giao diện trực quan phân công giáo viên phụ trách dạy môn học nào cho lớp học nào trong năm học cụ thể.
6. **Quản lý Điểm số**: Nhập, chỉnh sửa điểm số học sinh (Điểm Miệng, 15 Phút, 1 Tiết, Thi). Hệ thống tự động tính điểm Trung bình môn (`DiemTB`) trực tiếp tại database nhờ cơ chế cột tính toán (`Computed Column`).
7. **Đánh giá Hạnh kiểm**: Nhập và đánh giá hạnh kiểm học sinh theo học kỳ và năm học (Tốt, Khá, Trung bình, Yếu) cùng với nhận xét chi tiết.
8. **Tổng kết học lực**: Tổng hợp điểm trung bình cả năm, tự động xếp loại học lực, hạnh kiểm và kết quả lên lớp của học sinh.
9. **Tra cứu & Tìm kiếm**: Tra cứu nhanh thông tin học sinh theo mã số học sinh, tên học sinh, lớp, hoặc năm học.
10. **Báo cáo & Thống kê**: Sử dụng **Crystal Reports** xuất bản in các báo cáo chuyên nghiệp:
    * Bảng điểm môn học của lớp.
    * Danh sách học sinh theo lớp.
    * Phiếu liên lạc cá nhân gửi phụ huynh.

---

## 🏗 Kiến Trúc Dự Án (3-Tier Architecture)

Dự án được phân chia thành **4 project thành phần** trong solution `DoAn.sln`:

```mermaid
graph TD
    GUI[GUI_QLHSC3 - Presentation Layer] --> BUS[BUS_QLHSC3 - Business Logic Layer]
    BUS --> DAL[DAL_QLHSC3 - Data Access Layer]
    BUS -.-> ET[ET_QLHSC3 - Entity Type / DTO]
    DAL -.-> ET
    GUI -.-> ET
    DAL --> SQL[(MS SQL Server)]
```

* **`GUI_QLHSC3`**: Lớp giao diện người dùng (Windows Forms). Chứa toàn bộ các form nhập liệu, hiển thị dữ liệu và tích hợp Crystal Reports (`.rpt`).
* **`BUS_QLHSC3`**: Lớp xử lý nghiệp vụ (Business Logic Layer). Trung chuyển dữ liệu giữa lớp GUI và lớp DAL, thực hiện kiểm tra tính hợp lệ của dữ liệu trước khi gửi xuống database.
* **`DAL_QLHSC3`**: Lớp truy cập cơ sở dữ liệu (Data Access Layer). Giao tiếp trực tiếp với SQL Server bằng thư viện ADO.NET (`SqlConnection`, `SqlCommand`) thông qua các Stored Procedure được định nghĩa sẵn.
* **`ET_QLHSC3`**: Lớp thực thể (Entity Types / DTO). Định nghĩa các cấu trúc lớp đối tượng tương ứng với các bảng trong cơ sở dữ liệu (ví dụ: `ET_TaiKhoan`, `ET_HocSinh`, `ET_GiaoVien`, ...) để truyền tải dữ liệu giữa các tầng.

---

## 💻 Công Nghệ Sử Dụng

* **IDE**: Visual Studio 2019 / 2022.
* **Framework**: .NET Framework 4.7.2.
* **Database**: Microsoft SQL Server Express / Developer (sử dụng SqlClient).
* **Reporting**: SAP Crystal Reports dành cho Visual Studio.

---

## 🛠 Hướng Dẫn Cài Đặt & Cấu Hình

Để chạy dự án trên máy tính cá nhân của bạn, hãy thực hiện theo các bước chi tiết sau:

### Bước 1: Khởi tạo Cơ sở dữ liệu (SQL Server)
1. Mở **SQL Server Management Studio (SSMS)**.
2. Kết nối vào SQL Server Instance của bạn.
3. Mở và thực thi (Execute - `F5`) file script tạo cơ sở dữ liệu:
   * **`Qlhocsinhcap3V2.sql`** (Script tạo database `QuanLyHocSinhPTCap3`, tạo bảng, khóa chính, khóa ngoại, cột tính toán và các ràng buộc).
4. Tiếp theo, mở và thực thi file stored procedure:
   * **`StoreHoanChinh.sql`** (Script tạo toàn bộ các thủ tục lưu trữ `sp_*` phục vụ cho việc thêm, sửa, xóa, tìm kiếm dữ liệu).
5. Cuối cùng, thực thi script nạp dữ liệu mẫu (Seeding data):
   * **`is4.sql`** hoặc **`DuLieuTesst.sql`** (Thêm dữ liệu mẫu về lớp học, học sinh, giáo viên, phân công giảng dạy, điểm và tài khoản).

### Bước 2: Cấu hình Connection String trong Code
Do kết nối SQL Server được hardcode trực tiếp trong các lớp truy cập dữ liệu (DAL), bạn cần cập nhật lại chuỗi kết nối khớp với SQL Server trên máy của mình.

1. Mở Solution **`DoAn.sln`** bằng Visual Studio.
2. Bạn cần thay đổi giá trị của biến `strConnect` trong các file thuộc project `DAL_QLHSC3`:
   * `DAL_BaoCao.cs`
   * `DAL_GiaoVien.cs`
   * `DAL_HanhKiem.cs`
   * `DAL_HocSinh.cs`
   * `DAL_KetQua.cs`
   * `DAL_Lop.cs`
   * `DAL_MonHoc.cs`
   * `DAL_NhapDiem.cs`
   * `DAL_PhanCong.cs`
   * `DAL_PhuHuynh.cs`
   * `DAL_ThongKe.cs`
   * `DAL_ThongKeTC.cs`
   * `Dal_TaiKhoan.cs`

   > 💡 **Mẹo đổi nhanh trong Visual Studio**:
   >
   > Nhấn tổ hợp phím **`Ctrl + Shift + H`** (Find and Replace in Files) để thay thế hàng loạt:
   > * **Find**: `Data Source=LAPTOP-78P44L27;Initial Catalog=QuanLyHocSinhPTCap3;`
   > * **Replace**: Điền chuỗi kết nối của máy bạn (Ví dụ: `Data Source=YOUR_SERVER_NAME;Initial Catalog=QuanLyHocSinhPTCap3;Integrated Security=True;TrustServerCertificate=True;` hoặc `Data Source=.\SQLEXPRESS;...`)
   > * Chọn phạm vi tìm kiếm **Look in**: `Entire Solution` rồi bấm **Replace All**.
   
3. Đừng quên cập nhật chuỗi kết nối trong file cấu hình giao diện `App.config` tại project `GUI_QLHSC3` (nếu có sử dụng các DataSet để load báo cáo):
   ```xml
   <connectionStrings>
       <add name="GUI_QLHSC3.Properties.Settings.QuanLyHocSinhPTCap3ConnectionString"
           connectionString="Data Source=YOUR_SERVER_NAME;Initial Catalog=QuanLyHocSinhPTCap3;Integrated Security=True;TrustServerCertificate=True"
           providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```

---

## 🔑 Tài Khoản Đăng Nhập Mẫu

Sau khi chạy file script `is4.sql`, hệ thống sẽ có sẵn các tài khoản demo sau đây để bạn thử nghiệm các luồng phân quyền:

| Vai Trò | Tên Đăng Nhập | Mật Khẩu | Mô Tả |
| :--- | :--- | :--- | :--- |
| **Quản Trị Viên (Admin)** | `admin` | `admin` | Toàn quyền cấu hình hệ thống, quản lý giáo viên, học sinh, lớp học, phân công giảng dạy. |
| **Giáo Viên** | `gv001` | `123` | Liên kết với giáo viên `GV001` (Nguyễn Văn An). Có quyền xem danh sách lớp chủ nhiệm, nhập điểm và xếp loại học sinh. |
| **Học Sinh** | `hs001` | `123` | Liên kết với học sinh `HS001` (Nguyễn Văn Hùng). Có quyền xem điểm cá nhân, hạnh kiểm và kết quả học tập. |

---

## 📋 Yêu Cầu Hệ Thống

* Hệ điều hành: Windows 10/11.
* Microsoft SQL Server 2016 trở lên.
* .NET Framework 4.7.2 Runtime.
* Crystal Reports Runtime Engine for .NET Framework.