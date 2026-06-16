using System;

namespace ET_QLHSC3
{
    public class ET_KetQua
    {
        public string MaHS { get; set; }
        public string NamHoc { get; set; }
        public float DTB_Nam { get; set; }
        public string HocLuc { get; set; }
        public string HanhKiem { get; set; }
        public string KetQua { get; set; }

        public ET_KetQua(string maHS, string namHoc, float dtb, string hl, string hk, string kq)
        {
            MaHS = maHS; NamHoc = namHoc; DTB_Nam = dtb; HocLuc = hl; HanhKiem = hk; KetQua = kq;
        }
    }
}