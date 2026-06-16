using System;
using System.Drawing; // Thư viện để chỉnh màu sắc
using System.Linq;    // Thư viện để tìm control
using System.Windows.Forms;
using BUS_QLHSC3;     // Gọi lớp Nghiệp vụ
using ET_QLHSC3;      // Gọi lớp Thực thể

namespace GUI_QLHSC3
{
    public partial class frmGiaoVien : Form
    {
        // Khởi tạo đối tượng BUS GiaoVien để xử lý logic chính
        private BUS_GiaoVien bus = new BUS_GiaoVien();

        // --- THÊM: Khởi tạo BUS MonHoc để lấy danh sách môn ---
        private BUS_MonHoc busMon = new BUS_MonHoc();

        public frmGiaoVien()
        {
            InitializeComponent();
        }

        // ==========================================================
        // 1. FORM LOAD & THIẾT LẬP GIAO DIỆN
        // ==========================================================
        private void frmGiaoVien_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.White;

            // 1. Cấu hình ComboBox Trạng thái
            cbTrangThai.DropDownStyle = ComboBoxStyle.DropDownList; // Chỉ cho chọn
            cbTrangThai.Items.Clear();
            cbTrangThai.Items.AddRange(new string[] { "Đang dạy", "Nghỉ dạy" });
            cbTrangThai.SelectedIndex = 0;

            // 2. CẤU HÌNH COMBOBOX MÔN DẠY (LẤY TỪ DB)
            cbMonDay.DropDownStyle = ComboBoxStyle.DropDownList;
            LoadComboBoxMonHoc(); // Gọi hàm load dữ liệu môn học

            // 3. Cấu hình DateTimePicker
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";

            // 4. Mặc định chọn RadioButton Nam
            if (rdNam != null) rdNam.Checked = true;

            // 5. Các hàm trang trí
            StyleNutBam();
            DinhDangLuoi();

            // 6. Auto search
            Control txtTim = this.Controls.Find("txtTimKiem", true).FirstOrDefault();
            if (txtTim is TextBox t)
            {
                t.TextChanged -= TxtTimKiem_TextChanged;
                t.TextChanged += TxtTimKiem_TextChanged;
            }

            // 7. Chặn nhập chữ cho SĐT
            txtSDT.KeyPress += txtSDT_KeyPress;

            // 8. Tải dữ liệu
            LoadData();
            MoKhoa(true);
        }

        // --- HÀM MỚI: ĐỔ DỮ LIỆU MÔN HỌC VÀO COMBOBOX ---
        private void LoadComboBoxMonHoc()
        {
            try
            {
                // Lấy danh sách môn từ BUS Môn Học
                cbMonDay.DataSource = busMon.LayDSMonHoc();

                // Hiển thị Tên môn học
                cbMonDay.DisplayMember = "TenMH";

                // Giá trị lấy về cũng là Tên môn (vì bảng GIAOVIEN lưu TenMH)
                // Nếu bảng GIAOVIEN lưu MaMH thì sửa thành "MaMH"
                cbMonDay.ValueMember = "TenMH";

                cbMonDay.SelectedIndex = -1; // Không chọn gì lúc đầu
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load môn học: " + ex.Message);
            }
        }

        // ==========================================================
        // 2. CÁC HÀM HỖ TRỢ
        // ==========================================================
        private void LoadData()
        {
            try
            {
                dgvGiaoVien.DataSource = bus.LayDS();

                if (dgvGiaoVien.Columns.Contains("MaGV")) dgvGiaoVien.Columns["MaGV"].HeaderText = "Mã GV";
                if (dgvGiaoVien.Columns.Contains("HoTenGV")) dgvGiaoVien.Columns["HoTenGV"].HeaderText = "Họ Tên";
                if (dgvGiaoVien.Columns.Contains("GioiTinh")) dgvGiaoVien.Columns["GioiTinh"].HeaderText = "Giới Tính";
                if (dgvGiaoVien.Columns.Contains("NgaySinh")) dgvGiaoVien.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
                if (dgvGiaoVien.Columns.Contains("SDT")) dgvGiaoVien.Columns["SDT"].HeaderText = "Điện Thoại";
                if (dgvGiaoVien.Columns.Contains("Email")) dgvGiaoVien.Columns["Email"].HeaderText = "Email";
                if (dgvGiaoVien.Columns.Contains("MonDay")) dgvGiaoVien.Columns["MonDay"].HeaderText = "Môn Dạy";
                if (dgvGiaoVien.Columns.Contains("DiaChi")) dgvGiaoVien.Columns["DiaChi"].HeaderText = "Địa Chỉ";
                if (dgvGiaoVien.Columns.Contains("TrangThai")) dgvGiaoVien.Columns["TrangThai"].HeaderText = "Trạng Thái";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void DinhDangLuoi()
        {
            dgvGiaoVien.BorderStyle = BorderStyle.None;
            dgvGiaoVien.BackgroundColor = Color.White;
            dgvGiaoVien.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 86, 154);
            dgvGiaoVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvGiaoVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvGiaoVien.ColumnHeadersHeight = 40;
            dgvGiaoVien.EnableHeadersVisualStyles = false;
            dgvGiaoVien.DefaultCellStyle.SelectionBackColor = Color.FromArgb(188, 206, 235);
            dgvGiaoVien.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvGiaoVien.RowTemplate.Height = 30;
            dgvGiaoVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGiaoVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGiaoVien.ReadOnly = true;
            dgvGiaoVien.AllowUserToAddRows = false;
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
                btn.Height = 35;
            }
            SetStyle(btnThem, Color.SeaGreen);
            SetStyle(btnSua, Color.Orange);
            SetStyle(btnXoa, Color.IndianRed);
            SetStyle(btnReSet, Color.Gray);

            Control btnTim = this.Controls.Find("btnTim", true).FirstOrDefault();
            if (btnTim != null) SetStyle((Button)btnTim, Color.FromArgb(41, 86, 154));
        }

        private void MoKhoa(bool cheDoThem)
        {
            btnThem.Enabled = cheDoThem;
            btnSua.Enabled = !cheDoThem;
            btnXoa.Enabled = !cheDoThem;
            txtMaGV.Enabled = cheDoThem;
        }

        private void ResetForm()
        {
            txtMaGV.Clear();
            txtHoTen.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();
            dtpNgaySinh.Value = DateTime.Now;

            if (rdNam != null) rdNam.Checked = true;
            if (cbTrangThai.Items.Count > 0) cbTrangThai.SelectedIndex = 0;

            // Reset môn dạy về rỗng
            cbMonDay.SelectedIndex = -1;

            txtMaGV.Focus();
            MoKhoa(true);
            LoadData();
        }

        // ==========================================================
        // 3. SỰ KIỆN CLICK LƯỚI
        // ==========================================================
        private void dgvGiaoVien_Click(object sender, EventArgs e)
        {
            if (dgvGiaoVien.CurrentRow != null && dgvGiaoVien.CurrentRow.Index >= 0)
            {
                int i = dgvGiaoVien.CurrentRow.Index;

                txtMaGV.Text = dgvGiaoVien.Rows[i].Cells["MaGV"].Value?.ToString();
                txtHoTen.Text = dgvGiaoVien.Rows[i].Cells["HoTenGV"].Value?.ToString();
                txtSDT.Text = dgvGiaoVien.Rows[i].Cells["SDT"].Value?.ToString();
                txtEmail.Text = dgvGiaoVien.Rows[i].Cells["Email"].Value?.ToString();
                txtDiaChi.Text = dgvGiaoVien.Rows[i].Cells["DiaChi"].Value?.ToString();

                // Gán giá trị cho ComboBox Môn Dạy
                // (Nó sẽ tự tìm text tương ứng trong DataSource để hiển thị)
                cbMonDay.Text = dgvGiaoVien.Rows[i].Cells["MonDay"].Value?.ToString();

                cbTrangThai.Text = dgvGiaoVien.Rows[i].Cells["TrangThai"].Value?.ToString();

                if (DateTime.TryParse(dgvGiaoVien.Rows[i].Cells["NgaySinh"].Value?.ToString(), out DateTime ns))
                {
                    dtpNgaySinh.Value = ns;
                }

                string gt = dgvGiaoVien.Rows[i].Cells["GioiTinh"].Value?.ToString();
                if (gt == "Nam") { if (rdNam != null) rdNam.Checked = true; }
                else { if (rdNu != null) rdNu.Checked = true; }

                MoKhoa(false);
            }
        }

        // ==========================================================
        // 4. CRUD
        // ==========================================================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaGV.Text) || string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã và Tên giáo viên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string gioiTinh = (rdNam != null && rdNam.Checked) ? "Nam" : "Nữ";

            ET_GiaoVien et = new ET_GiaoVien(
                txtMaGV.Text.Trim(),
                txtHoTen.Text.Trim(),
                gioiTinh,
                dtpNgaySinh.Value,
                txtSDT.Text.Trim(),
                txtEmail.Text.Trim(),
                cbMonDay.Text, // Lấy text đang chọn trong combobox
                txtDiaChi.Text.Trim(),
                cbTrangThai.Text
            );

            if (bus.Them(et))
            {
                MessageBox.Show("Thêm giáo viên thành công!", "Thông báo");
                LoadData();
                ResetForm();
            }
            else
            {
                MessageBox.Show("Thêm thất bại! Mã giáo viên có thể đã tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Tên giáo viên không được để trống!");
                return;
            }

            string gioiTinh = (rdNam != null && rdNam.Checked) ? "Nam" : "Nữ";

            ET_GiaoVien et = new ET_GiaoVien(
                txtMaGV.Text,
                txtHoTen.Text,
                gioiTinh,
                dtpNgaySinh.Value,
                txtSDT.Text,
                txtEmail.Text,
                cbMonDay.Text,
                txtDiaChi.Text,
                cbTrangThai.Text
            );

            if (bus.Sua(et))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
                ResetForm();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!", "Lỗi");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult kq = MessageBox.Show("Bạn có chắc chắn muốn xóa giáo viên [" + txtHoTen.Text + "]?",
                                              "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                if (bus.Xoa(txtMaGV.Text))
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                    ResetForm();
                }
                else
                {
                    MessageBox.Show("Không thể xóa giáo viên này!\n(Có thể đang chủ nhiệm lớp hoặc đã được phân công dạy)", "Lỗi ràng buộc", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void TxtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (sender is TextBox t)
            {
                string tuKhoa = t.Text.Trim();
                if (string.IsNullOrEmpty(tuKhoa))
                {
                    LoadData();
                }
                else
                {
                    dgvGiaoVien.DataSource = bus.TimKiem(tuKhoa);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ResetForm();
            Control txtTim = this.Controls.Find("txtTimKiem", true).FirstOrDefault();
            if (txtTim != null) txtTim.Text = "";
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}