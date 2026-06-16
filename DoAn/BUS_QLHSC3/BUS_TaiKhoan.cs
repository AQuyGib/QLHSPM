using DAL_QLHSC3;
using ET_QLHSC3;
using System.Data; // Thêm thư viện này để dùng DataTable

namespace BUS_QLHSC3
{
    public class BUS_TaiKhoan
    {
        DAL_TaiKhoan dal = new DAL_TaiKhoan();

        // 1. Giữ nguyên hàm Check Login cũ
        public bool CheckLogin(ET_TaiKhoan et)
        {
            return dal.KiemTraDangNhap(et);
        }

        // 2. Thêm các hàm mới gọi xuống DAL
        public DataTable LayDS() => dal.LayDS();
        public bool Them(ET_TaiKhoan et) => dal.Them(et);
        public bool Sua(ET_TaiKhoan et) => dal.Sua(et);
        public bool Xoa(string tenDN) => dal.Xoa(tenDN);
        public DataTable TimKiem(string tuKhoa)
        {
            return dal.TimKiem(tuKhoa);
        }
        public bool ResetMatKhau(string user, string email)
        {
            return dal.ResetMatKhau(user, email);
        }
    }
}