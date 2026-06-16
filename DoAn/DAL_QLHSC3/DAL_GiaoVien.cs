using System;
using System.Data;
using System.Data.SqlClient;
using ET_QLHSC3;

namespace DAL_QLHSC3
{
    public class DAL_GiaoVien
    {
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
                    SqlCommand cmd = new SqlCommand("sp_lay_ds_giaovien", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
                catch (Exception ex) { throw new Exception("Lỗi DAL: " + ex.Message); }
            }
            return dt;
        }

        // 2. Thêm
        public bool Them(ET_GiaoVien et)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_them_giaovien", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Tham số phải khớp tên với trong Stored Procedure
                    cmd.Parameters.AddWithValue("@MaGV", et.MaGV);
                    cmd.Parameters.AddWithValue("@HoTenGV", et.HoTenGV);
                    cmd.Parameters.AddWithValue("@GioiTinh", et.GioiTinh);
                    cmd.Parameters.AddWithValue("@NgaySinh", et.NgaySinh);
                    cmd.Parameters.AddWithValue("@SDT", et.SDT);
                    cmd.Parameters.AddWithValue("@Email", et.Email);
                    cmd.Parameters.AddWithValue("@MonDay", et.MonDay);
                    cmd.Parameters.AddWithValue("@DiaChi", et.DiaChi);
                    cmd.Parameters.AddWithValue("@TrangThai", et.TrangThai);

                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }

        // 3. Sửa
        public bool Sua(ET_GiaoVien et)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_sua_giaovien", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MaGV", et.MaGV);
                    cmd.Parameters.AddWithValue("@HoTenGV", et.HoTenGV);
                    cmd.Parameters.AddWithValue("@GioiTinh", et.GioiTinh);
                    cmd.Parameters.AddWithValue("@NgaySinh", et.NgaySinh);
                    cmd.Parameters.AddWithValue("@SDT", et.SDT);
                    cmd.Parameters.AddWithValue("@Email", et.Email);
                    cmd.Parameters.AddWithValue("@MonDay", et.MonDay);
                    cmd.Parameters.AddWithValue("@DiaChi", et.DiaChi);
                    cmd.Parameters.AddWithValue("@TrangThai", et.TrangThai);

                    return cmd.ExecuteNonQuery() > 0;
                }
                catch { return false; }
            }
        }

        // 4. Xóa
        public bool Xoa(string maGV)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_xoa_giaovien", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MaGV", maGV);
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
                    SqlCommand cmd = new SqlCommand("sp_timkiem_giaovien", conn);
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