using System;
using System.Drawing;
using System.Windows.Forms;
using BUS_QLHSC3;

// Dùng System.Drawing.Color để tránh lỗi
using Color = System.Drawing.Color;

namespace GUI_QLHSC3
{
    public partial class frmDanhSachHocSinh : Form
    {
        private BUS_HocSinh busHS = new BUS_HocSinh();

        // Hai biến này để hứng dữ liệu truyền từ Form Lớp sang
        private string _maLop;
        private string _tenLop;

        // 1. Constructor mặc định (Có sẵn)
        public frmDanhSachHocSinh()
        {
            InitializeComponent();
        }

        // 2. CONSTRUCTOR NHẬN 2 THAM SỐ (CẦN THÊM CÁI NÀY ĐỂ HẾT LỖI)
        public frmDanhSachHocSinh(string maLop, string tenLop)
        {
            InitializeComponent(); // Bắt buộc phải có dòng này đầu tiên

            // Gán dữ liệu nhận được vào biến toàn cục
            this._maLop = maLop;
            this._tenLop = tenLop;
        }

        // Sự kiện Form Load
        private void frmDanhSachHocSinh_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.White;

            // Hiển thị tên lớp lên tiêu đề (nếu có Label tiêu đề)
            if (lblTieuDe != null)
            {
                lblTieuDe.Text = "DANH SÁCH HỌC SINH LỚP " + _tenLop.ToUpper();
            }
            else
            {
                this.Text = "Danh sách lớp " + _tenLop;
            }

            // Gọi hàm Load dữ liệu dựa trên Mã Lớp vừa nhận
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Gọi hàm lấy danh sách theo lớp (Bạn cần đảm bảo BUS_HocSinh đã có hàm LayDSTheoLop)
                dgvDSHS.DataSource = busHS.LayDSTheoLop(_maLop);
                DinhDangLuoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void DinhDangLuoi()
        {
            dgvDSHS.BorderStyle = BorderStyle.None;
            dgvDSHS.BackgroundColor = Color.White;
            dgvDSHS.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDSHS.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDSHS.ReadOnly = true;
            dgvDSHS.EnableHeadersVisualStyles = false;
            dgvDSHS.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 86, 154);
            dgvDSHS.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDSHS.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvDSHS.RowTemplate.Height = 30;

            // Đặt tên cột tiếng Việt
            if (dgvDSHS.Columns.Contains("MaHS")) dgvDSHS.Columns["MaHS"].HeaderText = "Mã HS";
            if (dgvDSHS.Columns.Contains("HoTen")) dgvDSHS.Columns["HoTen"].HeaderText = "Họ Tên";
            if (dgvDSHS.Columns.Contains("NgaySinh")) dgvDSHS.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
            if (dgvDSHS.Columns.Contains("GioiTinh")) dgvDSHS.Columns["GioiTinh"].HeaderText = "Giới Tính";
            if (dgvDSHS.Columns.Contains("SDT")) dgvDSHS.Columns["SDT"].HeaderText = "SĐT Học Sinh";
            if (dgvDSHS.Columns.Contains("HoTenPH")) dgvDSHS.Columns["HoTenPH"].HeaderText = "Phụ Huynh";
            if (dgvDSHS.Columns.Contains("SDT_PH")) dgvDSHS.Columns["SDT_PH"].HeaderText = "SĐT Phụ Huynh";
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            // Kiểm tra đã chọn lớp chưa (thông qua binding hoặc dòng đang chọn)
            if (string.IsNullOrEmpty(_maLop))
            {
                MessageBox.Show("Vui lòng chọn lớp cần in!");
                return;
            }

            // Gọi form in và truyền mã lớp sang
            frmInDanhSachLop frm = new frmInDanhSachLop(_maLop);
            frm.ShowDialog();
        }
    }
}