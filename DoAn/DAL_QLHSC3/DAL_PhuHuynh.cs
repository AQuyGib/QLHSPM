using System;
using System.Data;
using System.Data.SqlClient;
using ET_QLHSC3;

namespace DAL_QLHSC3
{
    public class DAL_PhuHuynh
    {
        private string strConnect = @"Data Source=LAPTOP-78P44L27;Initial Catalog=QuanLyHocSinhPTCap3;Integrated Security=True;TrustServerCertificate=True";

        // Thêm
        public bool Them(ET_PhuHuynh et)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_them_phuhuynh", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaPH", et.MaPH);
                    cmd.Parameters.AddWithValue("@HoTenPH", et.HoTenPH);
                    cmd.Parameters.AddWithValue("@SDT", et.SDT);
                    cmd.Parameters.AddWithValue("@Email", et.Email);
                    cmd.Parameters.AddWithValue("@DiaChi", et.DiaChi);
                    cmd.Parameters.AddWithValue("@MoiQuanHe", et.MoiQuanHe);
                    cmd.Parameters.AddWithValue("@NgheNghiep", et.NgheNghiep); // Mới
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }

        // Sửa
        public bool Sua(ET_PhuHuynh et)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_sua_phuhuynh", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaPH", et.MaPH);
                    cmd.Parameters.AddWithValue("@HoTenPH", et.HoTenPH);
                    cmd.Parameters.AddWithValue("@SDT", et.SDT);
                    cmd.Parameters.AddWithValue("@Email", et.Email);
                    cmd.Parameters.AddWithValue("@DiaChi", et.DiaChi);
                    cmd.Parameters.AddWithValue("@MoiQuanHe", et.MoiQuanHe);
                    cmd.Parameters.AddWithValue("@NgheNghiep", et.NgheNghiep);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }

        // Kiểm tra tồn tại
        public DataTable KiemTraTonTai(string sdt)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_lay_phuhuynh_theo_sdt", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SDT", sdt);
                    new SqlDataAdapter(cmd).Fill(dt);
                }
                catch { }
            }
            return dt;
        }
    }
}