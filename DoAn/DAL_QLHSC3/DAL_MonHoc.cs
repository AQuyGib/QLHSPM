using System;
using System.Data;
using System.Data.SqlClient; // Thư viện kết nối SQL
using ET_QLHSC3; // Gọi thư viện Entity

namespace DAL_QLHSC3
{
    public class DAL_MonHoc
    {
        // Chuỗi kết nối máy LAPTOP-78P44L27
        private string strConnect = @"Data Source=LAPTOP-78P44L27;Initial Catalog=QuanLyHocSinhPTCap3;Integrated Security=True;TrustServerCertificate=True";

        // 1. Lấy danh sách (Select All)
        public DataTable LayDSMonHoc()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    // Nếu chưa có SP Select All thì dùng query thường
                    SqlCommand cmd = new SqlCommand("SELECT * FROM MONHOC", conn);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex) { throw new Exception("Lỗi DAL: " + ex.Message); }
            }
            return dt;
        }

        // 2. Thêm Môn (Gọi SP: sp_them_monhoc)
        public bool ThemMon(ET_MonHoc et)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_them_monhoc", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MaMH", et.MaMH);
                    cmd.Parameters.AddWithValue("@TenMH", et.TenMH);
                    cmd.Parameters.AddWithValue("@HeSo", et.HeSo);

                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; } // Lỗi trùng mã
            }
        }

        // 3. Sửa Môn (Gọi SP: sp_sua_monhoc)
        public bool SuaMon(ET_MonHoc et)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_sua_monhoc", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MaMH", et.MaMH);
                    cmd.Parameters.AddWithValue("@TenMH", et.TenMH);
                    cmd.Parameters.AddWithValue("@HeSo", et.HeSo);

                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }

        // 4. Xóa Môn (Gọi SP: sp_xoa_monhoc)
        public bool XoaMon(string maMH)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_xoa_monhoc", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MaMH", maMH);

                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; } // Lỗi khóa ngoại (đã có điểm)
            }
        }

        // 5. Tìm Kiếm (Gọi SP: sp_timkiem_monhoc)
        // Bạn cần chạy script SQL tạo SP này trước, nếu chưa có thì hàm sẽ lỗi
        public DataTable TimKiemMon(string tuKhoa)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_timkiem_monhoc", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TuKhoa", tuKhoa);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex) { throw new Exception("Lỗi tìm kiếm: " + ex.Message); }
            }
            return dt;
        }
    }
}