using System.Data;
using System.Data.SqlClient;

namespace DAL_QLHSC3
{
    public class DAL_BaoCao
    {
        // Chuỗi kết nối lấy từ DAL cũ của bạn
        private string strConnect = @"Data Source=LAPTOP-78P44L27;Initial Catalog=QuanLyHocSinhPTCap3;Integrated Security=True;Encrypt=False";

        public DataTable LayDanhSachLop(string maLop)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_report_danhsachlop", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaLop", maLop);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }
        // Thêm hàm này vào class DAL_BaoCao
        public DataTable LayBangDiemMon(string maLop, string maMH, int hocKy, string namHoc)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_report_bangdiemmon", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaLop", maLop);
                cmd.Parameters.AddWithValue("@MaMH", maMH);
                cmd.Parameters.AddWithValue("@HocKy", hocKy);
                cmd.Parameters.AddWithValue("@NamHoc", namHoc);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }
        public DataTable LayPhieuLienLac(string maHS, string namHoc)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_report_phieulienlac", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaHS", maHS);
                cmd.Parameters.AddWithValue("@NamHoc", namHoc);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }
    }

}