using System.Data;
using DAL_QLHSC3;
using ET_QLHSC3;

namespace BUS_QLHSC3
{
    public class BUS_Diem
    {
        private DAL_Diem dal = new DAL_Diem();

        public DataTable LayDS(string lop, string mon, int hk, string nam)
        {
            return dal.LayDSDiem(lop, mon, hk, nam);
        }

        public bool LuuDiem(ET_Diem et, string maGV = null)
        {
            return dal.LuuDiem(et, maGV);
        }

        public DataTable TraCuuCaNhan(string user, int hk, string nam)
        {
            return dal.TraCuuDiemCaNhan(user, hk, nam);
        }

        public DataTable LayThongTinHS(string user)
        {
            return dal.LayThongTinHS(user);
        }

        // --- MỚI THÊM: Lấy danh sách lớp theo năm học ---
        public DataTable LayDSLopTheoNam(string namHoc)
        {
            // Dựa trên code DAL bạn cung cấp, hàm này đang nằm bên DAL_Diem
            return dal.LayDSLopTheoNam(namHoc);
        }
    }
}