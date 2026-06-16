using System;
using System.Data;
using DAL_QLHSC3;
using ET_QLHSC3;

namespace BUS_QLHSC3
{
    public class BUS_Lop
    {
        private DAL_Lop dal = new DAL_Lop();

        public DataTable LayDS() => dal.LayDS();
        public bool Them(ET_Lop et) => dal.Them(et);
        public bool Sua(ET_Lop et) => dal.Sua(et);
        public bool Xoa(string maLop) => dal.Xoa(maLop);
        public DataTable TimKiem(string tuKhoa) => dal.TimKiem(tuKhoa);
        public DataTable LayDSTheoNam(string namHoc)
        {
            return dal.LayDSTheoNam(namHoc);
        }
    }
}