using System;
using System.Data;
using DAL_QLHSC3;
using ET_QLHSC3;

namespace BUS_QLHSC3
{

    // --- BUS KẾT QUẢ ---
    public class BUS_KetQua
    {
        private DAL_KetQua dal = new DAL_KetQua();

        public DataTable LayDS(string maLop, string namHoc)
        {
            return dal.LayDS(maLop, namHoc);
        }

        public bool LuuKetQua(ET_KetQua et)
        {
            return dal.LuuKetQua(et);
        }

        // LOGIC NGHIỆP VỤ: Xét kết quả dựa trên điểm và hạnh kiểm
        // Hàm này trả về chuỗi kết quả, GUI sẽ dùng chuỗi này để hiển thị và tô màu
        public string XetDuyetLenLop(float dtb, string hanhKiem)
        {
            if (hanhKiem == "Yếu" || hanhKiem == "Chưa xếp")
            {
                return "Ở lại lớp (Hạnh kiểm)";
            }
            else if (dtb >= 5.0)
            {
                return "Được lên lớp";
            }
            else if (dtb >= 3.5)
            {
                return "Thi lại";
            }
            else
            {
                return "Ở lại lớp (Học lực)";
            }
        }
    }
}