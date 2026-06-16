using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing; // Thư viện để chỉnh màu
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS_QLHSC3; // Gọi lớp BUS
using ET_QLHSC3;  // Gọi lớp Entity

namespace GUI_QLHSC3
{
    public partial class frmMonHoc : Form
    {
        private BUS_MonHoc bus = new BUS_MonHoc();

        public frmMonHoc()
        {
            InitializeComponent();
        }

        // ==========================================================
        // 1. FORM LOAD & GIAO DIỆN
        // ==========================================================
        private void frmMonHoc_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.White; // Nền trắng sạch

            // Cấu hình ô nhập hệ số
            nudHeSo.DecimalPlaces = 1;
            nudHeSo.Increment = 0.5M;
            nudHeSo.Minimum = 1.0M;
            nudHeSo.Maximum = 3.0M;
            nudHeSo.Value = 1.0M;

            txtMaMH.CharacterCasing = CharacterCasing.Upper;

            HienThiLenLuoi();
            DinhDangLuoiDep(); // Làm đẹp DataGrid
            StyleNutBam();     // Làm đẹp Button

            // --- TỰ ĐỘNG KẾT NỐI TÌM KIẾM REAL-TIME ---
            // Tìm textbox txtTimKiem và tự động gán sự kiện gõ phím
            Control txtTim = this.Controls.Find("txtTimKiem", true).FirstOrDefault();
            if (txtTim is TextBox t)
            {
                // Gỡ bỏ trước để tránh gán trùng lặp
                t.TextChanged -= txtTimKiem_TextChanged;
                // Gán sự kiện
                t.TextChanged += txtTimKiem_TextChanged;
            }

            MoKhoaDieuKhien(true);
        }

        private void DinhDangLuoiDep()
        {
            dgvMonHoc.BorderStyle = BorderStyle.None;
            dgvMonHoc.BackgroundColor = Color.White;
            dgvMonHoc.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvMonHoc.EnableHeadersVisualStyles = false;
            dgvMonHoc.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            // Header xanh đậm
            dgvMonHoc.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 86, 154);
            dgvMonHoc.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMonHoc.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvMonHoc.ColumnHeadersHeight = 40;

            // Rows
            dgvMonHoc.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            dgvMonHoc.DefaultCellStyle.SelectionBackColor = Color.FromArgb(188, 206, 235);
            dgvMonHoc.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvMonHoc.RowTemplate.Height = 35;

            dgvMonHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMonHoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMonHoc.ReadOnly = true;
            dgvMonHoc.AllowUserToAddRows = false;
        }

        private void StyleNutBam()
        {
            // Hàm phụ trợ đổi style nút sang phẳng (Flat)
            void SetStyle(Button btn, Color color)
            {
                if (btn == null) return;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = color;
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                btn.Cursor = Cursors.Hand;
                btn.Height = 40;
            }

            SetStyle(btnThem, Color.FromArgb(39, 174, 96));  // Xanh lá
            SetStyle(btnSua, Color.FromArgb(243, 156, 18));   // Cam
            SetStyle(btnXoa, Color.FromArgb(231, 76, 60));    // Đỏ
            SetStyle(btnReSet, Color.FromArgb(149, 165, 166)); // Xám

            // Tìm và style nút tìm kiếm nếu có
            Control btnTim = this.Controls.Find("btnTim", true).FirstOrDefault();
            if (btnTim != null) SetStyle((Button)btnTim, Color.FromArgb(41, 86, 154));
        }

        // ==========================================================
        // 2. XỬ LÝ DỮ LIỆU
        // ==========================================================
        private void HienThiLenLuoi()
        {
            try
            {
                dgvMonHoc.DataSource = bus.LayDSMonHoc();

                if (dgvMonHoc.Columns.Contains("MaMH")) dgvMonHoc.Columns["MaMH"].HeaderText = "Mã Môn";
                if (dgvMonHoc.Columns.Contains("TenMH")) dgvMonHoc.Columns["TenMH"].HeaderText = "Tên Môn Học";
                if (dgvMonHoc.Columns.Contains("HeSo")) dgvMonHoc.Columns["HeSo"].HeaderText = "Hệ Số";
            }
            catch (Exception ex) { MessageBox.Show("Lỗi hiển thị: " + ex.Message); }
        }

        private void MoKhoaDieuKhien(bool cheDoThem)
        {
            btnThem.Enabled = cheDoThem;
            btnSua.Enabled = !cheDoThem;
            btnXoa.Enabled = !cheDoThem;
            txtMaMH.Enabled = cheDoThem;
        }

        private void ResetForm()
        {
            txtMaMH.Clear();
            txtTenMH.Clear();
            nudHeSo.Value = 1.0M;
            txtMaMH.Focus();
            MoKhoaDieuKhien(true);
            HienThiLenLuoi();
        }

        // ==========================================================
        // 3. CÁC SỰ KIỆN NÚT BẤM (CRUD)
        // ==========================================================
        private void dgvMonHoc_Click(object sender, EventArgs e)
        {
            if (dgvMonHoc.CurrentRow != null && dgvMonHoc.CurrentRow.Index >= 0)
            {
                int i = dgvMonHoc.CurrentRow.Index;
                txtMaMH.Text = dgvMonHoc.Rows[i].Cells["MaMH"].Value?.ToString();
                txtTenMH.Text = dgvMonHoc.Rows[i].Cells["TenMH"].Value?.ToString();

                string heSoStr = dgvMonHoc.Rows[i].Cells["HeSo"].Value?.ToString();
                if (decimal.TryParse(heSoStr, out decimal h))
                {
                    if (h < nudHeSo.Minimum) h = nudHeSo.Minimum;
                    if (h > nudHeSo.Maximum) h = nudHeSo.Maximum;
                    nudHeSo.Value = h;
                }
                MoKhoaDieuKhien(false);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaMH.Text) || string.IsNullOrWhiteSpace(txtTenMH.Text))
            {
                MessageBox.Show("Vui lòng nhập đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ET_MonHoc et = new ET_MonHoc(txtMaMH.Text.Trim(), txtTenMH.Text.Trim(), (float)nudHeSo.Value);

            if (bus.ThemMonHoc(et))
            {
                MessageBox.Show("Thêm thành công!", "Thông báo");
                HienThiLenLuoi();
                ResetForm();
            }
            else MessageBox.Show("Thêm thất bại! Mã môn có thể đã tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenMH.Text))
            {
                MessageBox.Show("Tên môn không được để trống!");
                return;
            }

            ET_MonHoc et = new ET_MonHoc(txtMaMH.Text, txtTenMH.Text, (float)nudHeSo.Value);

            if (bus.SuaMonHoc(et))
            {
                MessageBox.Show("Cập nhật thành công!");
                HienThiLenLuoi();
                ResetForm();
            }
            else MessageBox.Show("Cập nhật thất bại!");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn chắc chắn muốn xóa môn này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (bus.XoaMonHoc(txtMaMH.Text))
                {
                    MessageBox.Show("Xóa thành công!");
                    HienThiLenLuoi();
                    ResetForm();
                }
                else MessageBox.Show("Không thể xóa (Đang có dữ liệu điểm liên quan)!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ResetForm();
            // Nếu có ô tìm kiếm thì xóa luôn
            Control txtTim = this.Controls.Find("txtTimKiem", true).FirstOrDefault();
            if (txtTim != null) txtTim.Text = "";
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ==========================================================
        // 4. CHỨC NĂNG TÌM KIẾM (REAL-TIME)
        // ==========================================================

        // Hàm xử lý tìm kiếm chung
        private void ThucHienTimKiem(string tuKhoa)
        {
            if (string.IsNullOrEmpty(tuKhoa))
            {
                HienThiLenLuoi(); // Hiện tất cả nếu rỗng
            }
            else
            {
                dgvMonHoc.DataSource = bus.TimKiemMon(tuKhoa);
            }
        }

        // Sự kiện gõ chữ vào ô tìm kiếm (Real-time)
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (sender is TextBox txt)
            {
                ThucHienTimKiem(txt.Text.Trim());
            }
        }

        // Sự kiện bấm nút Tìm (nếu người dùng thích bấm nút)
        private void btnTim_Click(object sender, EventArgs e)
        {
            // Tìm control có tên là txtTimKiem
            Control ctl = this.Controls.Find("txtTimKiem", true).FirstOrDefault();

            if (ctl is TextBox txt)
            {
                ThucHienTimKiem(txt.Text.Trim());
            }
        }
    }
}