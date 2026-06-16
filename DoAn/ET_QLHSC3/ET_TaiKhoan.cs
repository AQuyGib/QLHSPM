using System;

namespace ET_QLHSC3
{
    public class ET_TaiKhoan
    {
        private string _TenDangNhap;
        private string _MatKhau;
        private string _VaiTro;
        // Thêm 2 thuộc tính mới cho Form 13
        private string _MaGV;
        private string _MaHS;

        public string TenDangNhap { get => _TenDangNhap; set => _TenDangNhap = value; }
        public string MatKhau { get => _MatKhau; set => _MatKhau = value; }
        public string VaiTro { get => _VaiTro; set => _VaiTro = value; }
        public string MaGV { get => _MaGV; set => _MaGV = value; }
        public string MaHS { get => _MaHS; set => _MaHS = value; }

        // Constructor 1: Dùng cho Đăng Nhập (Giữ lại để không lỗi code cũ)
        public ET_TaiKhoan(string tenDangNhap, string matKhau)
        {
            this._TenDangNhap = tenDangNhap;
            this._MatKhau = matKhau;
        }

        // Constructor 2: Dùng cho Đăng Nhập có vai trò
        public ET_TaiKhoan(string tenDangNhap, string matKhau, string vaiTro)
        {
            this._TenDangNhap = tenDangNhap;
            this._MatKhau = matKhau;
            this._VaiTro = vaiTro;
        }

        // Constructor 3: Dùng cho Quản lý tài khoản (Full thông tin)
        public ET_TaiKhoan(string tenDangNhap, string matKhau, string vaiTro, string maGV, string maHS)
        {
            this._TenDangNhap = tenDangNhap;
            this._MatKhau = matKhau;
            this._VaiTro = vaiTro;
            this._MaGV = maGV;
            this._MaHS = maHS;
        }
    }
}