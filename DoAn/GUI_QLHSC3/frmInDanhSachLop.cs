using System;
using System.Data;
using System.Windows.Forms;
using BUS_QLHSC3;
using CrystalDecisions.CrystalReports.Engine; // Thư viện Crystal

namespace GUI_QLHSC3
{
    public partial class frmInDanhSachLop : Form
    {
        private BUS_BaoCao busBC = new BUS_BaoCao();
        private string _maLop;

        // Constructor nhận mã lớp
        public frmInDanhSachLop(string maLop)
        {
            InitializeComponent();
            _maLop = maLop;
        }

        private void frmInDanhSachLop_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy dữ liệu
                DataTable dt = busBC.LayDanhSachLop(_maLop);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để in!");
                    return;
                }

                // 2. Khởi tạo Report
                ReportDocument rpt = new ReportDocument();
                // Đường dẫn file rpt (Lưu ý quan trọng bên dưới)
                string path = Application.StartupPath + @"\rptDanhSachLop.rpt";
                rpt.Load(path);

                // 3. Đổ dữ liệu vào Report (Tên bảng phải đúng tên trong DataSet)
                rpt.Database.Tables[0].SetDataSource(dt);

                // Hoặc dùng lệnh này nếu lệnh trên lỗi:
                // rpt.Database.Tables["dtDanhSachLop"].SetDataSource(dt);

                // 4. Hiển thị
                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Lỗi in: " + ex.Message);
            }
        }
    }
}