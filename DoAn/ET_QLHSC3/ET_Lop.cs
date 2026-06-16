using System;

namespace ET_QLHSC3
{
    public class ET_Lop
    {
        private string _maLop;
        private string _tenLop;
        private string _maGV;
        private int _khoi;
        private string _namHoc;
        private int _siSoToiDa; // Thuộc tính mới thêm

        // Constructor cập nhật thêm tham số siSoToiDa
        public ET_Lop(string maLop, string tenLop, string maGV, int khoi, string namHoc, int siSoToiDa)
        {
            this._maLop = maLop;
            this._tenLop = tenLop;
            this._maGV = maGV;
            this._khoi = khoi;
            this._namHoc = namHoc;
            this._siSoToiDa = siSoToiDa;
        }

        public string MaLop { get => _maLop; set => _maLop = value; }
        public string TenLop { get => _tenLop; set => _tenLop = value; }
        public string MaGV { get => _maGV; set => _maGV = value; }
        public int Khoi { get => _khoi; set => _khoi = value; }
        public string NamHoc { get => _namHoc; set => _namHoc = value; }
        public int SiSoToiDa { get => _siSoToiDa; set => _siSoToiDa = value; } // Property mới
    }
}