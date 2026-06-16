namespace ET_QLHSC3
{
    public class ET_Diem
    {
        public string MaHS { get; set; }
        public string MaMH { get; set; }
        public int HocKy { get; set; }
        public string NamHoc { get; set; }
        public float DiemMieng { get; set; }
        public float Diem15 { get; set; }
        public float Diem1Tiet { get; set; }
        public float DiemThi { get; set; }

        public ET_Diem(string mahs, string mamh, int hk, string nam, float dm, float d15, float d1, float dthi)
        {
            MaHS = mahs; MaMH = mamh; HocKy = hk; NamHoc = nam;
            DiemMieng = dm; Diem15 = d15; Diem1Tiet = d1; DiemThi = dthi;
        }
    }
}