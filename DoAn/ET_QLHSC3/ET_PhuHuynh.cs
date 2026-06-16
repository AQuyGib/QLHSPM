using System;

namespace ET_QLHSC3
{
    public class ET_PhuHuynh
    {
        public string MaPH { get; set; }
        public string HoTenPH { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }
        public string MoiQuanHe { get; set; }
        public string NgheNghiep { get; set; } //  thêm

        public ET_PhuHuynh(string ma, string ten, string sdt, string email, string dc, string mqh, string nghe)
        {
            MaPH = ma; HoTenPH = ten; SDT = sdt; Email = email; DiaChi = dc; MoiQuanHe = mqh; NgheNghiep = nghe;
        }
    }
}