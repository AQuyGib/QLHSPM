using System.Data;
using DAL_QLHSC3;

namespace BUS_QLHSC3
{
    public class BUS_BaoCao
    {
        private DAL_BaoCao dal = new DAL_BaoCao();
        public DataTable LayDanhSachLop(string maLop) => dal.LayDanhSachLop(maLop);
        // Thêm hàm này vào class BUS_BaoCao
        public DataTable LayBangDiemMon(string maLop, string maMH, int hocKy, string namHoc)
        {
            return dal.LayBangDiemMon(maLop, maMH, hocKy, namHoc);
        }
        public DataTable LayPhieuLienLac(string maHS, string namHoc)
        {
            return dal.LayPhieuLienLac(maHS, namHoc);
        }
    }
}