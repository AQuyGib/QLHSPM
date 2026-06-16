using System;
using System.Data;
using System.Data.SqlClient;
using ET_QLHSC3;

namespace DAL_QLHSC3
{
    public class DAL_Diem
    {
        // Chuỗi kết nối máy bạn (LAPTOP-78P44L27)
        private string strConnect = @"Data Source=LAPTOP-78P44L27;Initial Catalog=QuanLyHocSinhPTCap3;Integrated Security=True;TrustServerCertificate=True";

        // 1. Lấy danh sách điểm để hiển thị lên lưới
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

        public DataTable LayDSDiem(string maLop, string maMH, int hocKy, string namHoc)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_lay_ds_diem_lop", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MaLop", maLop);
                    cmd.Parameters.AddWithValue("@MaMH", maMH);
                    cmd.Parameters.AddWithValue("@HocKy", hocKy);
                    cmd.Parameters.AddWithValue("@NamHoc", namHoc);

                    new SqlDataAdapter(cmd).Fill(dt);
                }
                catch { }
            }
            return dt;
        }

        // 2. Lưu điểm (Cập nhật thêm tham số maGV để kiểm tra phân quyền)
        // maGV mặc định là null (nếu không truyền thì SQL sẽ bỏ qua bước check quyền - dùng cho Admin)
        public bool LuuDiem(ET_Diem et, string maGV = null)
        {
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_luu_diem", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // --- Các tham số điểm cơ bản ---
                    cmd.Parameters.AddWithValue("@MaHS", et.MaHS);
                    cmd.Parameters.AddWithValue("@MaMH", et.MaMH);
                    cmd.Parameters.AddWithValue("@HocKy", et.HocKy);
                    cmd.Parameters.AddWithValue("@NamHoc", et.NamHoc);
                    cmd.Parameters.AddWithValue("@DiemMieng", et.DiemMieng);
                    cmd.Parameters.AddWithValue("@Diem15", et.Diem15);
                    cmd.Parameters.AddWithValue("@Diem1Tiet", et.Diem1Tiet);
                    cmd.Parameters.AddWithValue("@DiemThi", et.DiemThi);

                    // --- MỚI THÊM: Truyền Mã GV để kiểm tra phân quyền ---
                    // Nếu maGV có dữ liệu -> Truyền xuống để check
                    // Nếu maGV null hoặc rỗng -> Truyền DBNull (SQL sẽ bỏ qua check)
                    if (!string.IsNullOrEmpty(maGV))
                    {
                        cmd.Parameters.AddWithValue("@MaGV_DangNhap", maGV);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@MaGV_DangNhap", DBNull.Value);
                    }

                    return cmd.ExecuteNonQuery() > 0 || true; // Upsert luôn trả về true trừ khi lỗi kết nối
                }
                catch (Exception ex)
                {
                    // Bạn có thể return false hoặc throw ex để hiện thông báo lỗi cụ thể
                    // throw ex; 
                    return false;
                }
            }

        }
        // Tra cứu điểm cá nhân
        public DataTable TraCuuDiemCaNhan(string user, int hk, string nam)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_tracuu_diem_canhan", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TenDangNhap", user);
                    cmd.Parameters.AddWithValue("@HocKy", hk);
                    cmd.Parameters.AddWithValue("@NamHoc", nam);
                    new SqlDataAdapter(cmd).Fill(dt);
                }
                catch { }
            }
            return dt;
        }

        // Lấy thông tin HS
        public DataTable LayThongTinHS(string user)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_lay_thongtin_hs_tu_user", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TenDangNhap", user);
                    new SqlDataAdapter(cmd).Fill(dt);
                }
                catch { }
            }
            return dt;
        }
    }
}