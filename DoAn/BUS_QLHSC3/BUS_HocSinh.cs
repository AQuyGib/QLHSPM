using System;
using System.Data;
using DAL_QLHSC3;
using ET_QLHSC3;

namespace BUS_QLHSC3
{
    public class BUS_HocSinh
    {
        DAL_HocSinh dalHS = new DAL_HocSinh();
        DAL_PhuHuynh dalPH = new DAL_PhuHuynh();

        // Học sinh
        public DataTable LayDS() => dalHS.LayDS();
        public bool ThemHS(ET_HocSinh et) => dalHS.Them(et);
        public bool SuaHS(ET_HocSinh et) => dalHS.Sua(et);
        public bool XoaHS(string maHS) => dalHS.Xoa(maHS);
        public DataTable TimKiem(string tuKhoa) => dalHS.TimKiem(tuKhoa);

        // Phụ huynh
        public bool ThemPH(ET_PhuHuynh et) => dalPH.Them(et);
        public bool SuaPH(ET_PhuHuynh et) => dalPH.Sua(et);
        public DataTable KiemTraPH(string sdt) => dalPH.KiemTraTonTai(sdt);
        public DataTable LayDSTheoLop(string maLop)
        {
            return dalHS.LayDSTheoLop(maLop);
        }
        public DataTable LayDSLopTheoNam(string namHoc)
        {
            return dalHS.LayDSLopTheoNam(namHoc);
        }
    }
}