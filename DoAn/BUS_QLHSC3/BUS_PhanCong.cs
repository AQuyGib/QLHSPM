using System.Data;
using DAL_QLHSC3;
using ET_QLHSC3;

namespace BUS_QLHSC3
{
    public class BUS_PhanCong
    {
        private DAL_PhanCong dal = new DAL_PhanCong();

        // Giữ hàm cũ
        public DataTable LayDS() => dal.LayDS();

        // --- MỚI: Hàm lấy danh sách theo năm ---
        public DataTable LayDSTheoNam(string namHoc) => dal.LayDSTheoNam(namHoc);

        public bool Them(ET_PhanCong et) => dal.Them(et);

        public bool Xoa(ET_PhanCong et) => dal.Xoa(et);

        public DataTable TimKiem(string tk) => dal.TimKiem(tk);

        public bool KiemTraTrung(string maMH, string maLop, string namHoc)
        {
            return dal.KiemTraTrung(maMH, maLop, namHoc);
        }
    }
}