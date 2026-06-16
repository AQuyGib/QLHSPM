using DAL_QLHSC3;
using ET_QLHSC3;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS_QLHSC3
{
    public class BUS_ThongKeTC
    {
        // 1. Khởi tạo đối tượng DAL
        DAL_ThongKeTC dal = new DAL_ThongKeTC();

        // 2. Viết hàm gọi xuống DAL
        public DataTable LayDuLieuBieuDo()
        {
            // Gọi hàm LayThongKeKhoi() bên DAL và trả về kết quả cho Form
            return dal.LayThongKeKhoi();
        }
    }
}
