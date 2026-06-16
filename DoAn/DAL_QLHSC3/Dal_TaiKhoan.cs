using ET_QLHSC3;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL_QLHSC3
{
    public class DAL_TaiKhoan
    {
        // Chuỗi kết nối của bạn
        private string strConnect = "Data Source=LAPTOP-78P44L27;Initial Catalog=QuanLyHocSinhPTCap3;Integrated Security=True;Encrypt=False";

        // --- PHẦN 1: CODE CŨ (ĐĂNG NHẬP) ---
        public bool KiemTraDangNhap(ET_TaiKhoan et) // Lưu ý: đã đổi tên tham số thành ET_TaiKhoan
        {
            bool ketQua = false;
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_kiemtradangnhap", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@TenDangNhap", et.TenDangNhap));
                    cmd.Parameters.Add(new SqlParameter("@MatKhau", et.MatKhau));
                    cmd.Parameters.Add(new SqlParameter("@VaiTro", et.VaiTro));

                    object result = cmd.ExecuteScalar();
                    if (result != null && Convert.ToInt32(result) > 0)
                    {
                        ketQua = true;
                    }
                }
                catch { return false; }
            }
            return ketQua;
        }

        // --- PHẦN 2: CODE MỚI (QUẢN LÝ TÀI KHOẢN - FORM 13) ---

        // 1. Lấy danh sách
        public DataTable LayDS()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("sp_lay_ds_taikhoan", conn); // Đảm bảo đã chạy SQL Proc tôi đưa trước đó
                da.Fill(dt);
            }
            return dt;
        }

        // 2. Thêm
        public bool Them(ET_TaiKhoan et)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_them_taikhoan", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SetupParams(cmd, et); // Gọi hàm phụ bên dưới
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }

        // 3. Sửa
        public bool Sua(ET_TaiKhoan et)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_sua_taikhoan", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SetupParams(cmd, et);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }

        // 4. Xóa
        public bool Xoa(string tenDN)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_xoa_taikhoan", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TenDangNhap", tenDN);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }

        // Hàm phụ để đỡ viết lại code add tham số
        private void SetupParams(SqlCommand cmd, ET_TaiKhoan et)
        {
            cmd.Parameters.AddWithValue("@TenDangNhap", et.TenDangNhap);
            cmd.Parameters.AddWithValue("@MatKhau", et.MatKhau);
            cmd.Parameters.AddWithValue("@VaiTro", et.VaiTro);

            if (string.IsNullOrEmpty(et.MaGV)) cmd.Parameters.AddWithValue("@MaGV", DBNull.Value);
            else cmd.Parameters.AddWithValue("@MaGV", et.MaGV);

            if (string.IsNullOrEmpty(et.MaHS)) cmd.Parameters.AddWithValue("@MaHS", DBNull.Value);
            else cmd.Parameters.AddWithValue("@MaHS", et.MaHS);
        }
        public DataTable TimKiem(string tuKhoa)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_timkiem_taikhoan", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TuKhoa", tuKhoa);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch { }
            }
            return dt;
        }
        public bool ResetMatKhau(string user, string email)
        {
            using (SqlConnection conn = new SqlConnection(strConnect)) // strConnect lấy từ class của bạn
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_reset_matkhau", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TenDangNhap", user);
                    cmd.Parameters.AddWithValue("@Email", email);

                    // Lấy kết quả trả về từ cột KetQua (1 hoặc 0)
                    int result = Convert.ToInt32(cmd.ExecuteScalar());
                    return result == 1;
                }
                catch { return false; }
            }
        }
    }
}