using System;
using System.Data;
using System.Data.SqlClient;
using ET_QLHSC3;

namespace DAL_QLHSC3
{
    public class DAL_PhanCong
    {
        private string strConnect = @"Data Source=LAPTOP-78P44L27;Initial Catalog=QuanLyHocSinhPTCap3;Integrated Security=True;TrustServerCertificate=True";

        // 1. Lấy danh sách TOÀN BỘ (Giữ lại nếu cần, hoặc ít dùng)
        public DataTable LayDS()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    new SqlDataAdapter(new SqlCommand("sp_lay_ds_phancong", conn)).Fill(dt);
                }
                catch { }
            }
            return dt;
        }

        // --- MỚI: Lấy danh sách THEO NĂM ---
        public DataTable LayDSTheoNam(string namHoc)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_lay_ds_phancong_theo_nam", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@NamHoc", namHoc.Trim());
                    new SqlDataAdapter(cmd).Fill(dt);
                }
                catch { }
            }
            return dt;
        }

        // ... (Giữ nguyên các hàm Them, Xoa, TimKiem, KiemTraTrung như cũ) ...

        public bool Them(ET_PhanCong et)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_them_phancong", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaGV", et.MaGV);
                    cmd.Parameters.AddWithValue("@MaMH", et.MaMH);
                    cmd.Parameters.AddWithValue("@MaLop", et.MaLop);
                    cmd.Parameters.AddWithValue("@NamHoc", et.NamHoc);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }

        public bool Xoa(ET_PhanCong et)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_xoa_phancong", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaGV", et.MaGV);
                    cmd.Parameters.AddWithValue("@MaMH", et.MaMH);
                    cmd.Parameters.AddWithValue("@MaLop", et.MaLop);
                    cmd.Parameters.AddWithValue("@NamHoc", et.NamHoc);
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
                    SqlCommand cmd = new SqlCommand("sp_timkiem_phancong", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TuKhoa", tuKhoa);
                    new SqlDataAdapter(cmd).Fill(dt);
                }
                catch { }
            }
            return dt;
        }

        public bool KiemTraTrung(string maMH, string maLop, string namHoc)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_kiemtra_phancong_trung", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaMH", maMH);
                    cmd.Parameters.AddWithValue("@MaLop", maLop);
                    cmd.Parameters.AddWithValue("@NamHoc", namHoc);
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
                catch { return true; }
            }
        }
    }
}