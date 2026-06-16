using System;
using System.Data;
using System.Windows.Forms;
using BUS_QLHSC3;
using CrystalDecisions.CrystalReports.Engine;

namespace GUI_QLHSC3
{
    public partial class frmInBangDiemMon : Form
    {
        private BUS_BaoCao busBC = new BUS_BaoCao();

        // Các biến chứa thông tin lọc
        string _maLop, _maMH, _namHoc;
        int _hocKy;

        public frmInBangDiemMon(string maLop, string maMH, int hocKy, string namHoc)
        {
            InitializeComponent();
            _maLop = maLop;
            _maMH = maMH;
            _hocKy = hocKy;
            _namHoc = namHoc;
        }

        private void frmInBangDiemMon_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = busBC.LayBangDiemMon(_maLop, _maMH, _hocKy, _namHoc);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu điểm để in!");
                    return;
                }

                ReportDocument rpt = new ReportDocument();
                // Nhớ đổi tên file rpt cho đúng
                string path = Application.StartupPath + @"\rptBangDiemMon.rpt";
                rpt.Load(path);

                // Quan trọng: Đổ dữ liệu vào bảng thứ nhất trong report
                rpt.Database.Tables[0].SetDataSource(dt);

                crystalReportViewer1.ReportSource = rpt;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}