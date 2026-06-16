using System;

namespace ET_QLHSC3
{
    public class ET_HanhKiem
    {
        private string _maHS;
        private int _hocKy;
        private string _namHoc;
        private string _xepLoai;
        private string _nhanXet;

        public ET_HanhKiem(string maHS, int hocKy, string namHoc, string xepLoai, string nhanXet)
        {
            _maHS = maHS;
            _hocKy = hocKy;
            _namHoc = namHoc;
            _xepLoai = xepLoai;
            _nhanXet = nhanXet;
        }

        public string MaHS { get => _maHS; set => _maHS = value; }
        public int HocKy { get => _hocKy; set => _hocKy = value; }
        public string NamHoc { get => _namHoc; set => _namHoc = value; }
        public string XepLoai { get => _xepLoai; set => _xepLoai = value; }
        public string NhanXet { get => _nhanXet; set => _nhanXet = value; }
    }
}