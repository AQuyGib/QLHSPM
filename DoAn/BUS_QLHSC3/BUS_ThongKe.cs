using System.Data;
using DAL_QLHSC3;

namespace BUS_QLHSC3
{
    public class BUS_ThongKe
    {
        private DAL_ThongKe dal = new DAL_ThongKe();

        public DataTable LayTK_HocLuc(string namHoc) => dal.ThongKeHocLuc(namHoc);
        public DataTable LayTK_HanhKiem(string namHoc) => dal.ThongKeHanhKiem(namHoc);

        

        public int LayTongGiaoVien()
        {
            return dal.LayTongGiaoVien();
        }

        public int LayTongHocSinh()
        {
            return dal.LayTongHocSinh();
        }

        public int LayTongLop()
        {
            return dal.LayTongLop();
        }

        public DataTable LayDuLieuBieuDo()
        {
            return dal.LayDuLieuBieuDo();
        }
    }
}