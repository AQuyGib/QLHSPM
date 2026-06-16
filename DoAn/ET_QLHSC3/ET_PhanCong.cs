namespace ET_QLHSC3
{
    public class ET_PhanCong
    {
        public string MaGV { get; set; }
        public string MaMH { get; set; }
        public string MaLop { get; set; }
        public string NamHoc { get; set; }

        public ET_PhanCong(string magv, string mamh, string malop, string namhoc)
        {
            MaGV = magv;
            MaMH = mamh;
            MaLop = malop;
            NamHoc = namhoc;
        }
    }
}