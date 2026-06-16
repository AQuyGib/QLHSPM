using System;

namespace ET_QLHSC3
{
    public class ET_HocSinh
    {
        public string MaHS { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string DiaChi { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public string MaLop { get; set; }
        public string MaPH { get; set; } // Khóa ngoại
        public string TrangThai { get; set; }

        public ET_HocSinh(string ma, string ten, DateTime ns, string gt, string dc, string sdt, string email, string malop, string maph, string tt)
        {
            MaHS = ma; HoTen = ten; NgaySinh = ns; GioiTinh = gt; DiaChi = dc; SDT = sdt; Email = email; MaLop = malop; MaPH = maph; TrangThai = tt;
        }
    }
}