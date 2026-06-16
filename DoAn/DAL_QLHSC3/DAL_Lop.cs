using System;
using System.Data;
using System.Data.SqlClient;
using ET_QLHSC3;

namespace DAL_QLHSC3
{
    public class DAL_Lop
    {
        // Chuỗi kết nối (Đã chỉnh theo máy bạn)
        private string strConnect = @"Data Source=LAPTOP-78P44L27;Initial Catalog=QuanLyHocSinhPTCap3;Integrated Security=True;TrustServerCertificate=True";

        // 1. Lấy danh sách
        
        public DataTable LayDS()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_lay_ds_lop", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex) { throw new Exception("Lỗi DAL: " + ex.Message); }
            }
            return dt;
        }

        // 2. Thêm (CẬP NHẬT THAM SỐ)
        public bool Them(ET_Lop et)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_them_lop", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MaLop", et.MaLop);
                    cmd.Parameters.AddWithValue("@TenLop", et.TenLop);
                    cmd.Parameters.AddWithValue("@MaGV_CN", et.MaGV);
                    cmd.Parameters.AddWithValue("@Khoi", et.Khoi);
                    cmd.Parameters.AddWithValue("@NamHoc", et.NamHoc);

                    // --- MỚI THÊM ---
                    cmd.Parameters.AddWithValue("@SiSoToiDa", et.SiSoToiDa);

                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }

        // 3. Sửa (CẬP NHẬT THAM SỐ)
        public bool Sua(ET_Lop et)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_sua_lop", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MaLop", et.MaLop);
                    cmd.Parameters.AddWithValue("@TenLop", et.TenLop);
                    cmd.Parameters.AddWithValue("@MaGV_CN", et.MaGV);
                    cmd.Parameters.AddWithValue("@Khoi", et.Khoi);
                    cmd.Parameters.AddWithValue("@NamHoc", et.NamHoc);

                    // --- MỚI THÊM ---
                    cmd.Parameters.AddWithValue("@SiSoToiDa", et.SiSoToiDa);

                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }

        // 4. Xóa
        public bool Xoa(string maLop)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_xoa_lop", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaLop", maLop);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }

        // 5. Tìm kiếm
        public DataTable TimKiem(string tuKhoa)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_timkiem_lop", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TuKhoa", tuKhoa);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex) { throw new Exception("Lỗi tìm kiếm: " + ex.Message); }
            }
            return dt;
        }
        public DataTable LayDSTheoNam(string namHoc)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_lay_ds_lop_full_theo_nam", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@NamHoc", namHoc);
                    new SqlDataAdapter(cmd).Fill(dt);
                }
                catch (Exception ex) { throw new Exception("Lỗi tải lớp theo năm: " + ex.Message); }
            }
            return dt;
        }
    }
}