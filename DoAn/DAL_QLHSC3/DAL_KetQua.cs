using System;
using System.Data;
using System.Data.SqlClient;
using ET_QLHSC3;

namespace DAL_QLHSC3
{
    // Class dùng chung để chứa chuỗi kết nối
    public class DBConnect
    {
        protected string strConnect = @"Data Source=LAPTOP-78P44L27;Initial Catalog=QuanLyHocSinhPTCap3;Integrated Security=True;TrustServerCertificate=True";
    }


    // --- DAL XỬ LÝ KẾT QUẢ ---
    public class DAL_KetQua : DBConnect
    {
        public DataTable LayDS(string maLop, string namHoc)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_lay_ds_tongket", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaLop", maLop);
                    cmd.Parameters.AddWithValue("@NamHoc", namHoc);
                    new SqlDataAdapter(cmd).Fill(dt);
                }
                catch (Exception) { }
            }
            return dt;
        }

        public bool LuuKetQua(ET_KetQua et)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_luu_ketqua", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaHS", et.MaHS);
                    cmd.Parameters.AddWithValue("@NamHoc", et.NamHoc);
                    cmd.Parameters.AddWithValue("@DTB_Nam", et.DTB_Nam);
                    cmd.Parameters.AddWithValue("@XepLoaiHocLuc", et.HocLuc);
                    cmd.Parameters.AddWithValue("@XepLoaiHanhKiem", et.HanhKiem);
                    cmd.Parameters.AddWithValue("@KetQua", et.KetQua);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }
    }
}