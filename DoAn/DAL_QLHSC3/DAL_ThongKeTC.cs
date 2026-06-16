using ET_QLHSC3;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_QLHSC3
{
    public class DAL_ThongKeTC
    {

        public DataTable LayThongKeKhoi()
        {
            // Kết nối Database (Copy y hệt chuỗi kết nối của bạn)
            using (SqlConnection conn = new SqlConnection("Data Source=LAPTOP-78P44L27;Initial Catalog=QuanLyHocSinhPTCap3;Integrated Security=True;Encrypt=False"))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_ThongKeHocSinhTheoKhoi", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}


