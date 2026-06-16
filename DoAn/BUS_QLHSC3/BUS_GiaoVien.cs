using System;
using System.Data;
using DAL_QLHSC3;
using ET_QLHSC3;

namespace BUS_QLHSC3
{
    public class BUS_GiaoVien
    {
        private DAL_GiaoVien dal = new DAL_GiaoVien();

        public DataTable LayDS() => dal.LayDS();
        public bool Them(ET_GiaoVien et) => dal.Them(et);
        public bool Sua(ET_GiaoVien et) => dal.Sua(et);
        public bool Xoa(string maGV) => dal.Xoa(maGV);
        public DataTable TimKiem(string tuKhoa) => dal.TimKiem(tuKhoa);
    }
}