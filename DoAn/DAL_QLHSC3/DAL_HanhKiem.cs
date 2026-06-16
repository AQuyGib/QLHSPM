using System;
using System.Data;
using System.Data.SqlClient;
using ET_QLHSC3;

namespace DAL_QLHSC3
{
    public class DAL_HanhKiem
    {
        // Copy chuỗi kết nối từ DAL_Lop của bạn sang đây
        private string strConnect = @"Data Source=LAPTOP-78P44L27;Initial Catalog=QuanLyHocSinhPTCap3;Integrated Security=True;TrustServerCertificate=True";

        public DataTable LayDS(string maLop, int hocKy, string namHoc)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_lay_ds_hanhkiem", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaLop", maLop);
                    cmd.Parameters.AddWithValue("@HocKy", hocKy);
                    cmd.Parameters.AddWithValue("@NamHoc", namHoc);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex) { throw new Exception("Lỗi DAL: " + ex.Message); }
            }
            return dt;
        }

        public bool Them(ET_HanhKiem et)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_them_hanhkiem", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaHS", et.MaHS);
                    cmd.Parameters.AddWithValue("@HocKy", et.HocKy);
                    cmd.Parameters.AddWithValue("@NamHoc", et.NamHoc);
                    cmd.Parameters.AddWithValue("@XepLoai", et.XepLoai);
                    cmd.Parameters.AddWithValue("@NhanXet", et.NhanXet);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }

        public bool Sua(ET_HanhKiem et)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_sua_hanhkiem", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaHS", et.MaHS);
                    cmd.Parameters.AddWithValue("@HocKy", et.HocKy);
                    cmd.Parameters.AddWithValue("@NamHoc", et.NamHoc);
                    cmd.Parameters.AddWithValue("@XepLoai", et.XepLoai);
                    cmd.Parameters.AddWithValue("@NhanXet", et.NhanXet);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }

        public bool Xoa(string maHS, int hocKy, string namHoc)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_xoa_hanhkiem", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaHS", maHS);
                    cmd.Parameters.AddWithValue("@HocKy", hocKy);
                    cmd.Parameters.AddWithValue("@NamHoc", namHoc);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }
    }
}