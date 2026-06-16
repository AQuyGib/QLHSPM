using System;
using System.Data;
using DAL_QLHSC3; // Import DAL
using ET_QLHSC3;  // Import ET

namespace BUS_QLHSC3
{
    public class BUS_MonHoc
    {
        private DAL_MonHoc dal = new DAL_MonHoc();

        public DataTable LayDSMonHoc()
        {
            return dal.LayDSMonHoc();
        }

        public bool ThemMonHoc(ET_MonHoc et)
        {
            return dal.ThemMon(et);
        }

        public bool SuaMonHoc(ET_MonHoc et)
        {
            return dal.SuaMon(et);
        }

        public bool XoaMonHoc(string maMH)
        {
            return dal.XoaMon(maMH);
        }

        public DataTable TimKiemMon(string tuKhoa)
        {
            return dal.TimKiemMon(tuKhoa);
        }
    }
}