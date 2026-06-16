using System.Data;
using DAL_QLHSC3;
using ET_QLHSC3;

namespace BUS_QLHSC3
{
    public class BUS_HanhKiem
    {
        private DAL_HanhKiem dal = new DAL_HanhKiem();

        public DataTable LayDS(string maLop, int hocKy, string namHoc) => dal.LayDS(maLop, hocKy, namHoc);
        public bool Them(ET_HanhKiem et) => dal.Them(et);
        public bool Sua(ET_HanhKiem et) => dal.Sua(et);
        public bool Xoa(string maHS, int hocKy, string namHoc) => dal.Xoa(maHS, hocKy, namHoc);
    }
}