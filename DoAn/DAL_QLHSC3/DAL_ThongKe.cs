using System.Data;
using System.Data.SqlClient;

namespace DAL_QLHSC3
{
    public class DAL_ThongKe
    {
        private string strConnect = @"Data Source=LAPTOP-78P44L27;Initial Catalog=QuanLyHocSinhPTCap3;Integrated Security=True;TrustServerCertificate=True";

        public DataTable ThongKeHocLuc(string namHoc)
        {
            return GetData("sp_thongke_hocluc", namHoc);
        }

        public DataTable ThongKeHanhKiem(string namHoc)
        {
            return GetData("sp_thongke_hanhkiem", namHoc);
        }

        // Hàm chung để đỡ viết lại code kết nối
        private DataTable GetData(string procName, string namHoc)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(procName, conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@NamHoc", namHoc);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch { }
            }
            return dt;
        }

        public int LayTongGiaoVien()
        {
            int count = 0;
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_LayTongGiaoVien", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    count = (int)cmd.ExecuteScalar();
                }
                catch { count = 0; }
            }
            return count;
        }

        // 2. Lấy tổng số Học sinh
        public int LayTongHocSinh()
        {
            int count = 0;
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_LayTongHocSinh", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    count = (int)cmd.ExecuteScalar();
                }
                catch { count = 0; }
            }
            return count;
        }

        // 3. Lấy tổng số Lớp
        public int LayTongLop()
        {
            int count = 0;
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_LayTongLop", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    count = (int)cmd.ExecuteScalar();
                }
                catch { count = 0; }
            }
            return count;
        }

        // 4. Lấy dữ liệu biểu đồ (Danh sách lớp và sĩ số)
        public DataTable LayDuLieuBieuDo()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_LaySiSoLop", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch { }
            }
            return dt;
        }
    }
}