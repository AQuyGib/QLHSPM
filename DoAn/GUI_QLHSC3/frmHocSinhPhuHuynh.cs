using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BUS_QLHSC3;
using ET_QLHSC3;

// Dùng System.Drawing.Color để tránh lỗi Ambiguous
using Color = System.Drawing.Color;

namespace GUI_QLHSC3
{
    public partial class frmHocSinh : Form
    {
        private BUS_HocSinh busHS = new BUS_HocSinh();
        private BUS_Lop busLop = new BUS_Lop();

        // Biến cờ: true = đang nhập phụ huynh mới, false = dùng phụ huynh cũ
        private bool isPhuHuynhMoi = true;

        public frmHocSinh()
        {
            InitializeComponent();
        }

        // ==========================================================
        // 1. FORM LOAD & CẤU HÌNH GIAO DIỆN
        // ==========================================================
        private void frmHocSinh_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.White;

            // --- 1. TÍNH TOÁN NIÊN KHÓA HIỆN TẠI ---
            int namHienTai = DateTime.Now.Year;
            string nienKhoa;
            if (DateTime.Now.Month < 8)
                nienKhoa = (namHienTai - 1) + "-" + namHienTai;
            else
                nienKhoa = namHienTai + "-" + (namHienTai + 1);

            // --- 2. LOAD COMBOBOX LỚP THEO NIÊN KHÓA ---
            try
            {
                DataTable dtLop = busHS.LayDSLopTheoNam(nienKhoa);
                cbLop.DataSource = dtLop;
                cbLop.DisplayMember = "TenLop";
                cbLop.ValueMember = "MaLop";
                if (dtLop.Rows.Count == 0) { }
                cbLop.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load lớp: " + ex.Message);
            }

            // --- 3. CÁC CẤU HÌNH KHÁC ---

            // Load ComboBox Trạng thái (Dùng cho nhập liệu)
            cbTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTrangThai.Items.Clear();
            string[] statuses = new string[] { "Đang học", "Nghỉ học", "Chuyển trường", "Đã tốt nghiệp" };
            cbTrangThai.Items.AddRange(statuses);
            cbTrangThai.SelectedIndex = 0;

            // Load ComboBox Lọc Trạng thái (Dùng cho tìm kiếm/lọc)
            cbLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cbLocTrangThai.Items.Clear();
            cbLocTrangThai.Items.Add("Tất cả trạng thái"); // Thêm tùy chọn tất cả
            cbLocTrangThai.Items.AddRange(statuses);
            cbLocTrangThai.SelectedIndex = 0; // Mặc định chọn Tất cả

            // Load ComboBox Quan Hệ
            if (this.Controls.Find("cbQuanHe", true).Length > 0)
            {
                cbQuanHe.DropDownStyle = ComboBoxStyle.DropDownList;
                cbQuanHe.Items.Clear();
                cbQuanHe.Items.AddRange(new string[] { "Cha", "Mẹ", "Ông", "Bà", "Người Giám Hộ" });
                cbQuanHe.SelectedIndex = 0;
            }

            // Cấu hình ngày tháng
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";

            // Mặc định giới tính
            if (rdNam != null) rdNam.Checked = true;

            // Chặn nhập chữ cho các ô SĐT
            txtSDT.KeyPress += TxtNumber_KeyPress;
            txtSDTPH.KeyPress += TxtNumber_KeyPress;

            // Auto search
            Control txtTim = this.Controls.Find("txtTimKiem", true).FirstOrDefault();
            if (txtTim is TextBox t)
            {
                t.TextChanged -= TxtTimKiem_TextChanged;
                t.TextChanged += TxtTimKiem_TextChanged;
            }

            // Style & Load Data
            StyleNutBam();
            DinhDangLuoi();
            XuLyGiaoDien();
            LoadData();
            MoKhoa(true);
        }

        private void XuLyGiaoDien()
        {
            foreach (Control c in this.Controls)
            {
                if ((c is Panel || c is GroupBox) && (c.Dock == DockStyle.Left || c.Dock == DockStyle.Top))
                    c.SendToBack();
            }
            dgvHocSinh.Dock = DockStyle.Fill;
            dgvHocSinh.BringToFront();
        }

        private void LoadData()
        {
            try
            {
                dgvHocSinh.DataSource = busHS.LayDS();

                // Header tiếng Việt
                if (dgvHocSinh.Columns.Contains("MaHS")) dgvHocSinh.Columns["MaHS"].HeaderText = "Mã HS";
                if (dgvHocSinh.Columns.Contains("HoTen")) dgvHocSinh.Columns["HoTen"].HeaderText = "Họ Tên";
                if (dgvHocSinh.Columns.Contains("NgaySinh")) dgvHocSinh.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
                if (dgvHocSinh.Columns.Contains("GioiTinh")) dgvHocSinh.Columns["GioiTinh"].HeaderText = "Giới Tính";
                if (dgvHocSinh.Columns.Contains("TenLop")) dgvHocSinh.Columns["TenLop"].HeaderText = "Lớp";
                if (dgvHocSinh.Columns.Contains("HoTenPH")) dgvHocSinh.Columns["HoTenPH"].HeaderText = "Phụ Huynh";
                if (dgvHocSinh.Columns.Contains("SDT_PH")) dgvHocSinh.Columns["SDT_PH"].HeaderText = "SĐT Phụ Huynh";
                if (dgvHocSinh.Columns.Contains("TrangThai")) dgvHocSinh.Columns["TrangThai"].HeaderText = "Trạng Thái";
                if (dgvHocSinh.Columns.Contains("MoiQuanHe")) dgvHocSinh.Columns["MoiQuanHe"].HeaderText = "Quan Hệ";
                if (dgvHocSinh.Columns.Contains("NgheNghiep")) dgvHocSinh.Columns["NgheNghiep"].HeaderText = "Nghề Nghiệp";

                // Ẩn cột thừa
                string[] cotAn = { "MaLop", "MaPH", "DiaChiPH", "Email", "DiaChi" };
                foreach (string col in cotAn)
                {
                    if (dgvHocSinh.Columns.Contains(col)) dgvHocSinh.Columns[col].Visible = false;
                }

                // Áp dụng lại bộ lọc nếu đang chọn
                ApplyFilter();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        // ==========================================================
        // 2. CHECK SĐT PHỤ HUYNH
        // ==========================================================
        private void btnCheckSDT_Click(object sender, EventArgs e) => KiemTraPhuHuynh();
        private void txtSDTPH_Leave(object sender, EventArgs e) => KiemTraPhuHuynh();

        private void KiemTraPhuHuynh()
        {
            string sdt = txtSDTPH.Text.Trim();
            if (string.IsNullOrEmpty(sdt) || sdt.Length < 9) return;

            DataTable dt = busHS.KiemTraPH(sdt);
            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                txtMaPH.Text = r["MaPH"].ToString();
                txtTenPH.Text = r["HoTenPH"].ToString();
                txtDiaChiPH.Text = r["DiaChi"].ToString();

                if (this.Controls.Find("txtNgheNghiep", true).Length > 0)
                    txtNgheNghiep.Text = r["NgheNghiep"].ToString();
                if (this.Controls.Find("cbQuanHe", true).Length > 0)
                    cbQuanHe.Text = r["MoiQuanHe"].ToString();

                MoKhoaPhuHuynh(false);
                isPhuHuynhMoi = false;
                MessageBox.Show("Đã tìm thấy thông tin Phụ huynh!", "Thông báo");
            }
            else
            {
                MoKhoaPhuHuynh(true);
                if (string.IsNullOrEmpty(txtMaPH.Text)) txtMaPH.Text = "PH" + sdt;
                isPhuHuynhMoi = true;
            }
        }

        private void MoKhoaPhuHuynh(bool mo)
        {
            txtTenPH.Enabled = mo;
            txtMaPH.Enabled = mo;
            txtDiaChiPH.Enabled = mo;
            if (this.Controls.Find("txtNgheNghiep", true).Length > 0) txtNgheNghiep.Enabled = mo;
            if (this.Controls.Find("cbQuanHe", true).Length > 0) cbQuanHe.Enabled = mo;
        }

        // ==========================================================
        // 3. CRUD (THÊM, SỬA, XÓA)
        // ==========================================================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHS.Text) || string.IsNullOrWhiteSpace(txtTenHS.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã và Tên học sinh!"); return;
            }
            if (cbLop.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn Lớp!"); return;
            }
            if (string.IsNullOrWhiteSpace(txtMaPH.Text) || string.IsNullOrWhiteSpace(txtTenPH.Text))
            {
                MessageBox.Show("Vui lòng nhập thông tin Phụ huynh!"); return;
            }

            string ngheNghiep = (this.Controls.Find("txtNgheNghiep", true).Length > 0) ? txtNgheNghiep.Text.Trim() : "";
            string quanHe = (this.Controls.Find("cbQuanHe", true).Length > 0) ? cbQuanHe.Text : "";

            ET_PhuHuynh etPH = new ET_PhuHuynh(
                txtMaPH.Text.Trim(), txtTenPH.Text.Trim(), txtSDTPH.Text.Trim(),
                "", txtDiaChiPH.Text.Trim(), quanHe, ngheNghiep
            );

            if (isPhuHuynhMoi)
            {
                if (!busHS.ThemPH(etPH))
                {
                    MessageBox.Show("Lỗi thêm Phụ huynh! (Có thể trùng Mã PH)", "Lỗi"); return;
                }
            }

            string gt = (rdNam != null && rdNam.Checked) ? "Nam" : "Nữ";
            ET_HocSinh etHS = new ET_HocSinh(
                txtMaHS.Text.Trim(), txtTenHS.Text.Trim(), dtpNgaySinh.Value, gt,
                txtDiaChi.Text.Trim(), txtSDT.Text.Trim(), txtEmail.Text.Trim(),
                cbLop.SelectedValue.ToString(), txtMaPH.Text.Trim(), cbTrangThai.Text
            );

            if (busHS.ThemHS(etHS))
            {
                MessageBox.Show("Thêm học sinh thành công!");
                LoadData(); ResetForm();
            }
            else MessageBox.Show("Thêm học sinh thất bại! (Trùng mã HS)", "Lỗi");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenHS.Text)) return;

            string ngheNghiep = (this.Controls.Find("txtNgheNghiep", true).Length > 0) ? txtNgheNghiep.Text.Trim() : "";
            string quanHe = (this.Controls.Find("cbQuanHe", true).Length > 0) ? cbQuanHe.Text : "";

            ET_PhuHuynh etPH = new ET_PhuHuynh(
                txtMaPH.Text.Trim(), txtTenPH.Text.Trim(), txtSDTPH.Text.Trim(),
                "", txtDiaChiPH.Text.Trim(), quanHe, ngheNghiep
            );
            busHS.SuaPH(etPH);

            string gt = (rdNam != null && rdNam.Checked) ? "Nam" : "Nữ";
            ET_HocSinh etHS = new ET_HocSinh(
                txtMaHS.Text, txtTenHS.Text, dtpNgaySinh.Value, gt,
                txtDiaChi.Text, txtSDT.Text, txtEmail.Text,
                cbLop.SelectedValue.ToString(), txtMaPH.Text, cbTrangThai.Text
            );

            if (busHS.SuaHS(etHS))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadData(); ResetForm();
            }
            else MessageBox.Show("Cập nhật thất bại!");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xóa học sinh này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (busHS.XoaHS(txtMaHS.Text))
                {
                    MessageBox.Show("Xóa thành công!"); LoadData(); ResetForm();
                }
                else MessageBox.Show("Không thể xóa (Dữ liệu liên quan đến Điểm/Hạnh kiểm)!");
            }
        }

        // ==========================================================
        // 4. TÌM KIẾM & LỌC
        // ==========================================================
        private void TxtTimKiem_TextChanged(object sender, EventArgs e)
        {
            // Reset bộ lọc combobox về "Tất cả" khi tìm kiếm để tránh xung đột hoặc nhầm lẫn
            // Hoặc có thể giữ nguyên nếu muốn tìm kiếm TRONG kết quả lọc
            // Ở đây tôi chọn cách: Tìm kiếm ưu tiên database, sau đó nếu cần có thể lọc tiếp

            if (sender is TextBox t)
            {
                string kw = t.Text.Trim();
                if (string.IsNullOrEmpty(kw))
                {
                    LoadData(); // Load lại toàn bộ và áp dụng bộ lọc combo (nếu có)
                }
                else
                {
                    // Khi tìm kiếm text, ta lấy kết quả từ DB
                    dgvHocSinh.DataSource = busHS.TimKiem(kw);
                    // Sau đó áp dụng bộ lọc trạng thái lên kết quả tìm kiếm này
                    ApplyFilter();
                }
            }
        }

        private void cbLocTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        // Hàm xử lý logic lọc trên DataTable
        private void ApplyFilter()
        {
            if (dgvHocSinh.DataSource is DataTable dt)
            {
                string selectedStatus = cbLocTrangThai.SelectedItem?.ToString();

                // Nếu chọn "Tất cả..." hoặc null -> Xóa lọc
                if (string.IsNullOrEmpty(selectedStatus) || selectedStatus.StartsWith("Tất cả"))
                {
                    dt.DefaultView.RowFilter = "";
                }
                else
                {
                    // Lọc theo cột TrangThai
                    // Sử dụng string.Format để an toàn cú pháp
                    dt.DefaultView.RowFilter = string.Format("TrangThai = '{0}'", selectedStatus);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ResetForm();
            Control txtTim = this.Controls.Find("txtTimKiem", true).FirstOrDefault();
            if (txtTim != null) txtTim.Text = "";
            cbLocTrangThai.SelectedIndex = 0; // Reset về tất cả
        }

        // ==========================================================
        // 5. CLICK GRID
        // ==========================================================
        private void dgvHocSinh_Click(object sender, EventArgs e)
        {
            if (dgvHocSinh.CurrentRow != null && dgvHocSinh.CurrentRow.Index >= 0)
            {
                int i = dgvHocSinh.CurrentRow.Index;

                txtMaHS.Text = dgvHocSinh.Rows[i].Cells["MaHS"].Value?.ToString();
                txtTenHS.Text = dgvHocSinh.Rows[i].Cells["HoTen"].Value?.ToString();
                txtSDT.Text = dgvHocSinh.Rows[i].Cells["SDT"].Value?.ToString();
                txtEmail.Text = dgvHocSinh.Rows[i].Cells["Email"].Value?.ToString();
                txtDiaChi.Text = dgvHocSinh.Rows[i].Cells["DiaChi"].Value?.ToString();

                // Set combobox trạng thái (trong phần nhập liệu)
                cbTrangThai.Text = dgvHocSinh.Rows[i].Cells["TrangThai"].Value?.ToString();

                if (DateTime.TryParse(dgvHocSinh.Rows[i].Cells["NgaySinh"].Value?.ToString(), out DateTime ns))
                    dtpNgaySinh.Value = ns;

                string gt = dgvHocSinh.Rows[i].Cells["GioiTinh"].Value?.ToString();
                if (gt == "Nam" && rdNam != null) rdNam.Checked = true;
                else if (rdNu != null) rdNu.Checked = true;

                if (dgvHocSinh.Columns.Contains("MaLop"))
                    cbLop.SelectedValue = dgvHocSinh.Rows[i].Cells["MaLop"].Value?.ToString();

                txtMaPH.Text = dgvHocSinh.Rows[i].Cells["MaPH"].Value?.ToString();
                txtTenPH.Text = dgvHocSinh.Rows[i].Cells["HoTenPH"].Value?.ToString();
                txtSDTPH.Text = dgvHocSinh.Rows[i].Cells["SDT_PH"].Value?.ToString();
                txtDiaChiPH.Text = dgvHocSinh.Rows[i].Cells["DiaChiPH"].Value?.ToString();

                if (this.Controls.Find("txtNgheNghiep", true).Length > 0)
                    txtNgheNghiep.Text = dgvHocSinh.Rows[i].Cells["NgheNghiep"].Value?.ToString();
                if (this.Controls.Find("cbQuanHe", true).Length > 0)
                    cbQuanHe.Text = dgvHocSinh.Rows[i].Cells["MoiQuanHe"].Value?.ToString();

                MoKhoa(false);
                MoKhoaPhuHuynh(true);
                isPhuHuynhMoi = false;
            }
        }

        // ==========================================================
        // 6. HELPER FUNCTIONS
        // ==========================================================
        private void ResetForm()
        {
            txtMaHS.Clear(); txtTenHS.Clear(); txtSDT.Clear(); txtEmail.Clear(); txtDiaChi.Clear();
            txtMaPH.Clear(); txtTenPH.Clear(); txtSDTPH.Clear(); txtDiaChiPH.Clear();
            if (this.Controls.Find("txtNgheNghiep", true).Length > 0) txtNgheNghiep.Clear();

            dtpNgaySinh.Value = DateTime.Now;
            if (this.Controls.Find("cbQuanHe", true).Length > 0) cbQuanHe.SelectedIndex = -1;
            cbLop.SelectedIndex = -1;
            cbTrangThai.SelectedIndex = 0; // Mặc định Đang học

            MoKhoaPhuHuynh(true);
            isPhuHuynhMoi = true;
            txtMaHS.Focus();
            MoKhoa(true);
            LoadData(); // Load lại data gốc
            cbLocTrangThai.SelectedIndex = 0; // Reset bộ lọc hiển thị
        }

        private void MoKhoa(bool them)
        {
            btnThem.Enabled = them;
            btnSua.Enabled = !them;
            btnXoa.Enabled = !them;
            txtMaHS.Enabled = them;
        }

        private void TxtNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
        }

        private void DinhDangLuoi()
        {
            dgvHocSinh.BorderStyle = BorderStyle.None;
            dgvHocSinh.BackgroundColor = Color.White;
            dgvHocSinh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHocSinh.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHocSinh.ReadOnly = true;
            dgvHocSinh.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 86, 154);
            dgvHocSinh.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHocSinh.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvHocSinh.EnableHeadersVisualStyles = false;
            dgvHocSinh.RowTemplate.Height = 30;
        }

        private void StyleNutBam()
        {
            void SetStyle(Button btn, Color c)
            {
                if (btn == null) return;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = c;
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                btn.Cursor = Cursors.Hand;
            }
            SetStyle(btnThem, Color.SeaGreen);
            SetStyle(btnSua, Color.Orange);
            SetStyle(btnXoa, Color.IndianRed);
            SetStyle(btnReSet, Color.Gray);
            Control btnTim = this.Controls.Find("btnTim", true).FirstOrDefault();
            if (btnTim != null) SetStyle((Button)btnTim, Color.FromArgb(41, 86, 154));
        }

        private void btnThoat_Click(object sender, EventArgs e) => this.Close();
    }
}