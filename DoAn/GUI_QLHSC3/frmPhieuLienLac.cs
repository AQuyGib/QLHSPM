using System;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine; // Thư viện Crystal Report

namespace GUI_QLHSC3
{
    public partial class frmPhieuLienLac : Form
    {
        public frmPhieuLienLac()
        {
            InitializeComponent();
        }

        // Hàm này để Form cha truyền Report vào đây
        public void HienThiBaoCao(ReportDocument rpt)
        {
            crvPhieuLienLac.ReportSource = rpt;
            crvPhieuLienLac.Refresh();
        }
    }
}