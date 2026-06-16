using System;

namespace ET_QLHSC3
{
    public class ET_GiaoVien
    {
        private string _maGV;
        private string _hoTenGV;
        private string _gioiTinh;
        private DateTime _ngaySinh; // Kiểu ngày tháng
        private string _sdt;
        private string _email;
        private string _monDay;
        private string _diaChi;
        private string _trangThai;

        public ET_GiaoVien(string maGV, string hoTenGV, string gioiTinh, DateTime ngaySinh, string sdt, string email, string monDay, string diaChi, string trangThai)
        {
            this._maGV = maGV;
            this._hoTenGV = hoTenGV;
            this._gioiTinh = gioiTinh;
            this._ngaySinh = ngaySinh;
            this._sdt = sdt;
            this._email = email;
            this._monDay = monDay;
            this._diaChi = diaChi;
            this._trangThai = trangThai;
        }

        public string MaGV { get => _maGV; set => _maGV = value; }
        public string HoTenGV { get => _hoTenGV; set => _hoTenGV = value; }
        public string GioiTinh { get => _gioiTinh; set => _gioiTinh = value; }
        public DateTime NgaySinh { get => _ngaySinh; set => _ngaySinh = value; }
        public string SDT { get => _sdt; set => _sdt = value; }
        public string Email { get => _email; set => _email = value; }
        public string MonDay { get => _monDay; set => _monDay = value; }
        public string DiaChi { get => _diaChi; set => _diaChi = value; }
        public string TrangThai { get => _trangThai; set => _trangThai = value; }
    }
}