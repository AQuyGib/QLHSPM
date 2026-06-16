using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ET_QLHSC3
{
    public class ET_MonHoc
    {
        private string _maMH;
        private string _tenMH;
        private float _heSo; // SQL Float tương ứng float trong C#

        // Constructor
        public ET_MonHoc(string maMH, string tenMH, float heSo)
        {
            this._maMH = maMH;
            this._tenMH = tenMH;
            this._heSo = heSo;
        }

        // Properties
        public string MaMH { get => _maMH; set => _maMH = value; }
        public string TenMH { get => _tenMH; set => _tenMH = value; }
        public float HeSo { get => _heSo; set => _heSo = value; }
    }
}