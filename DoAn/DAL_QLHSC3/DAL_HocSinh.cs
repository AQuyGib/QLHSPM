using System;
using System.Data;
using System.Data.SqlClient;
using ET_QLHSC3;

namespace DAL_QLHSC3
{
    public class DAL_HocSinh
    {
        private string strConnect = @"Data Source=LAPTOP-78P44L27;Initial Catalog=QuanLyHocSinhPTCap3;Integrated Security=True;TrustServerCertificate=True";

        public DataTable LayDS()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    new SqlDataAdapter(new SqlCommand("sp_lay_ds_hocsinh", conn)).Fill(dt);
                }
                catch { }
            }
            return dt;
        }

        public bool Them(ET_HocSinh et)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_them_hocsinh", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaHS", et.MaHS);
                    cmd.Parameters.AddWithValue("@HoTen", et.HoTen);
                    cmd.Parameters.AddWithValue("@NgaySinh", et.NgaySinh);
                    cmd.Parameters.AddWithValue("@GioiTinh", et.GioiTinh);
                    cmd.Parameters.AddWithValue("@DiaChi", et.DiaChi);
                    cmd.Parameters.AddWithValue("@SDT", et.SDT);
                    cmd.Parameters.AddWithValue("@Email", et.Email);
                    cmd.Parameters.AddWithValue("@MaLop", et.MaLop);
                    cmd.Parameters.AddWithValue("@MaPH", et.MaPH);
                    cmd.Parameters.AddWithValue("@TrangThai", et.TrangThai);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }

        public bool Sua(ET_HocSinh et)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_sua_hocsinh_full", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaHS", et.MaHS);
                    cmd.Parameters.AddWithValue("@HoTen", et.HoTen);
                    cmd.Parameters.AddWithValue("@NgaySinh", et.NgaySinh);
                    cmd.Parameters.AddWithValue("@GioiTinh", et.GioiTinh);
                    cmd.Parameters.AddWithValue("@DiaChi", et.DiaChi);
                    cmd.Parameters.AddWithValue("@SDT", et.SDT);
                    cmd.Parameters.AddWithValue("@Email", et.Email);
                    cmd.Parameters.AddWithValue("@MaLop", et.MaLop);
                    cmd.Parameters.AddWithValue("@MaPH", et.MaPH);
                    cmd.Parameters.AddWithValue("@TrangThai", et.TrangThai);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }

        public bool Xoa(string maHS)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_xoa_hocsinh", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaHS", maHS);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }

        public DataTable TimKiem(string tuKhoa)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_timkiem_hocsinh_full", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TuKhoa", tuKhoa);
                    new SqlDataAdapter(cmd).Fill(dt);
                }
                catch { }
            }
            return dt;
        }
        // Lấy danh sách học sinh theo lớp
        public DataTable LayDSTheoLop(string maLop)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_lay_ds_hocsinh_theo_lop", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaLop", maLop);
                    new SqlDataAdapter(cmd).Fill(dt);
                }
                catch { }
            }
            return dt;
        }
        public DataTable LayDSLopTheoNam(string namHoc)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_lay_ds_lop_theo_nam", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@NamHoc", namHoc);
                    new SqlDataAdapter(cmd).Fill(dt);
                }
                catch { }
            }
            return dt;
        }
    }
}