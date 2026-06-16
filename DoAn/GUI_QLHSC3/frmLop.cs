using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Data; // Đừng quên cái này
using BUS_QLHSC3;
using ET_QLHSC3;

namespace GUI_QLHSC3
{
    public partial class frmLop : Form
    {
        private BUS_Lop busLop = new BUS_Lop();
        private BUS_GiaoVien busGV = new BUS_GiaoVien();

        public frmLop()
        {
            InitializeComponent();
        }

        private void frmLop_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.White;

            cbKhoi.DropDownStyle = ComboBoxStyle.DropDownList;
            cbKhoi.Items.AddRange(new string[] { "10", "11", "12" });
            cbKhoi.SelectedIndex = 0;

            cbGVCN.DropDownStyle = ComboBoxStyle.DropDownList;
            LoadComboBoxGiaoVien();

            // 1. Cài đặt năm học mặc định theo thời gian thực
            string nienKhoaHienTai = GetNienKhoaHienTai();
            txtNamHoc.Text = nienKhoaHienTai;

            if (nudSiSoToiDa != null)
            {
                nudSiSoToiDa.Minimum = 10;
                nudSiSoToiDa.Maximum = 100;
                nudSiSoToiDa.Value = 40;
            }

            StyleNutBam();
            DinhDangLuoi();

            Control txtTim = this.Controls.Find("txtTimKiem", true).FirstOrDefault();
            if (txtTim is TextBox t) t.TextChanged += TxtTimKiem_TextChanged;

            // 2. Load dữ liệu theo năm học vừa gán
            LoadData();
            MoKhoa(true);

            // 3. Đăng ký sự kiện: Khi đổi năm học -> Tự load lại lưới
            txtNamHoc.Leave += TxtNamHoc_Leave;
            txtNamHoc.KeyDown += TxtNamHoc_KeyDown;
        }

        // --- HÀM TÍNH NIÊN KHÓA HIỆN TẠI (Logic < 8 là năm cũ) ---
        private string GetNienKhoaHienTai()
        {
            int currentYear = DateTime.Now.Year;
            int currentMonth = DateTime.Now.Month;

            // Nếu tháng < 8 (ví dụ tháng 2/2026) -> Vẫn thuộc năm học 2025-2026
            if (currentMonth < 8)
                return (currentYear - 1) + "-" + currentYear;
            else
                // Từ tháng 8 trở đi -> Năm học mới 2026-2027
                return currentYear + "-" + (currentYear + 1);
        }

        private void TxtNamHoc_Leave(object sender, EventArgs e) => LoadData();

        private void TxtNamHoc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadData();
                e.SuppressKeyPress = true; // Tắt tiếng beep
            }
        }

        private void LoadData()
        {
            try
            {
                string namHoc = txtNamHoc.Text.Trim();
                // Gọi hàm mới: Chỉ lấy lớp của năm txtNamHoc
                dgvLop.DataSource = busLop.LayDSTheoNam(namHoc);

                if (dgvLop.Columns.Contains("MaLop")) dgvLop.Columns["MaLop"].HeaderText = "Mã Lớp";
                if (dgvLop.Columns.Contains("TenLop")) dgvLop.Columns["TenLop"].HeaderText = "Tên Lớp";
                if (dgvLop.Columns.Contains("Khoi")) dgvLop.Columns["Khoi"].HeaderText = "Khối";
                if (dgvLop.Columns.Contains("NamHoc")) dgvLop.Columns["NamHoc"].HeaderText = "Năm Học";
                if (dgvLop.Columns.Contains("MaGV_CN")) dgvLop.Columns["MaGV_CN"].Visible = false;
                if (dgvLop.Columns.Contains("HoTenGV")) dgvLop.Columns["HoTenGV"].HeaderText = "GV Chủ Nhiệm";
                if (dgvLop.Columns.Contains("SiSo"))
                {
                    dgvLop.Columns["SiSo"].HeaderText = "Sĩ Số";
                    dgvLop.Columns["SiSo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                if (dgvLop.Columns.Contains("SiSoToiDa"))
                {
                    dgvLop.Columns["SiSoToiDa"].HeaderText = "Max";
                    dgvLop.Columns["SiSoToiDa"].Width = 60;
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        // --- CHECK TRÙNG GVCN (Chỉ check trong năm học nhập vào) ---
        private bool KiemTraGVCNTrung(string maGV, string namHocInput, string maLopHienTai = "")
        {
            // Vì dgvLop hiện tại ĐÃ ĐƯỢC LỌC theo txtNamHoc rồi
            // Nên ta chỉ cần duyệt trên lưới là đủ. 
            // Tuy nhiên, để chắc chắn (phòng trường hợp chưa load lại lưới), ta check cột NamHoc

            foreach (DataGridViewRow row in dgvLop.Rows)
            {
                if (row.Cells["MaGV_CN"].Value == null) continue;

                string rowMaGV = row.Cells["MaGV_CN"].Value.ToString();
                string rowNamHoc = row.Cells["NamHoc"].Value.ToString();
                string rowMaLop = row.Cells["MaLop"].Value.ToString();

                // Chỉ so sánh nếu cùng Năm Học
                if (rowNamHoc == namHocInput && rowMaGV == maGV)
                {
                    // Nếu đang Sửa: Bỏ qua chính lớp đang sửa
                    if (!string.IsNullOrEmpty(maLopHienTai) && rowMaLop == maLopHienTai) continue;

                    return true; // Tìm thấy trùng
                }
            }
            return false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLop.Text) || string.IsNullOrWhiteSpace(txtTenLop.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã và Tên lớp!"); return;
            }
            if (cbGVCN.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn Giáo viên chủ nhiệm!"); return;
            }

            string namHocNhap = txtNamHoc.Text.Trim();
            string nienKhoaThucTe = GetNienKhoaHienTai();

            // --- YÊU CẦU: CHỈ ĐƯỢC THÊM NĂM HIỆN TẠI ---
            if (namHocNhap != nienKhoaThucTe)
            {
                MessageBox.Show($"Bạn chỉ được phép thêm lớp cho niên khóa hiện tại ({nienKhoaThucTe})!\n" +
                                $"Năm học bạn đang nhập ({namHocNhap}) là quá khứ hoặc tương lai.",
                                "Sai năm học", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maGVChon = cbGVCN.SelectedValue.ToString();

            // --- YÊU CẦU: CHECK TRÙNG GVCN TRONG NĂM NAY ---
            if (KiemTraGVCNTrung(maGVChon, namHocNhap))
            {
                MessageBox.Show($"Giáo viên này đã chủ nhiệm lớp khác trong năm {namHocNhap} rồi!", "Trùng GVCN");
                return;
            }

            int maxSiSo = (nudSiSoToiDa != null) ? (int)nudSiSoToiDa.Value : 40;

            ET_Lop et = new ET_Lop(
                txtMaLop.Text.Trim(), txtTenLop.Text.Trim(), maGVChon,
                int.Parse(cbKhoi.Text), namHocNhap, maxSiSo
            );

            if (busLop.Them(et))
            {
                MessageBox.Show("Thêm thành công!");
                LoadData(); ResetForm();
            }
            else MessageBox.Show("Thêm thất bại (Trùng mã lớp)!");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (cbGVCN.SelectedIndex == -1) { MessageBox.Show("Chưa chọn GVCN!"); return; }

            string namHocNhap = txtNamHoc.Text.Trim();
            string nienKhoaThucTe = GetNienKhoaHienTai();

            // --- YÊU CẦU: CHỈ ĐƯỢC SỬA LỚP CỦA NĂM HIỆN TẠI ---
            // (Hoặc bạn có thể cho phép sửa dữ liệu cũ nhưng không cho đổi năm học)
            // Theo yêu cầu của bạn "chỉ được sửa lớp ở năm hiện tại":
            if (namHocNhap != nienKhoaThucTe)
            {
                MessageBox.Show($"Chỉ được phép chỉnh sửa dữ liệu của niên khóa hiện tại ({nienKhoaThucTe}).",
                                "Hạn chế quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maGVChon = cbGVCN.SelectedValue.ToString();
            // Check trùng (loại trừ chính lớp đang sửa)
            if (KiemTraGVCNTrung(maGVChon, namHocNhap, txtMaLop.Text))
            {
                MessageBox.Show($"Giáo viên này đã chủ nhiệm lớp khác trong năm {namHocNhap} rồi!", "Trùng GVCN");
                return;
            }

            int maxSiSo = (nudSiSoToiDa != null) ? (int)nudSiSoToiDa.Value : 40;

            ET_Lop et = new ET_Lop(
                txtMaLop.Text, txtTenLop.Text, maGVChon,
                int.Parse(cbKhoi.Text), namHocNhap, maxSiSo
            );

            if (busLop.Sua(et))
            {
                MessageBox.Show("Sửa thành công!");
                LoadData(); ResetForm();
            }
            else MessageBox.Show("Sửa thất bại!");
        }

        // ... (CÁC HÀM KHÁC GIỮ NGUYÊN) ...

        private void LoadComboBoxGiaoVien()
        {
            try
            {
                cbGVCN.DataSource = busGV.LayDS();
                cbGVCN.DisplayMember = "HoTenGV";
                cbGVCN.ValueMember = "MaGV";
                cbGVCN.SelectedIndex = -1;
            }
            catch { }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xóa lớp này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (busLop.Xoa(txtMaLop.Text)) { MessageBox.Show("Xóa thành công!"); LoadData(); ResetForm(); }
                else MessageBox.Show("Không thể xóa (Đang có học sinh học)!");
            }
        }

        private void ResetForm()
        {
            txtMaLop.Clear();
            txtTenLop.Clear();
            cbKhoi.SelectedIndex = 0;
            cbGVCN.SelectedIndex = -1;
            if (nudSiSoToiDa != null) nudSiSoToiDa.Value = 40;
            txtMaLop.Focus();
            // Reset về năm hiện tại
            txtNamHoc.Text = GetNienKhoaHienTai();
            MoKhoa(true);
            LoadData();
        }

        private void MoKhoa(bool them)
        {
            btnThem.Enabled = them;
            btnSua.Enabled = !them;
            btnXoa.Enabled = !them;
            txtMaLop.Enabled = them;
        }

        private void DinhDangLuoi()
        {
            dgvLop.BorderStyle = BorderStyle.None;
            dgvLop.BackgroundColor = Color.White;
            dgvLop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLop.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLop.ReadOnly = true;
            dgvLop.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 86, 154);
            dgvLop.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLop.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            dgvLop.EnableHeadersVisualStyles = false;
            dgvLop.RowTemplate.Height = 30;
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
            }
            SetStyle(btnThem, Color.SeaGreen);
            SetStyle(btnSua, Color.Orange);
            SetStyle(btnXoa, Color.IndianRed);
            SetStyle(btnReSet, Color.Gray);
            Control btnTim = this.Controls.Find("btnTim", true).FirstOrDefault();
            if (btnTim != null) SetStyle((Button)btnTim, Color.FromArgb(41, 86, 154));
        }

        private void TxtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (sender is TextBox t)
            {
                // Khi tìm kiếm thì có thể hiện all năm, hoặc chỉ năm hiện tại tùy logic
                // Ở đây tôi giữ logic tìm kiếm chung, nhưng nếu tìm xong mà txtNamHoc khác thì grid sẽ đổi
                if (string.IsNullOrWhiteSpace(t.Text)) LoadData();
                else dgvLop.DataSource = busLop.TimKiem(t.Text);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ResetForm();
            Control txtTim = this.Controls.Find("txtTimKiem", true).FirstOrDefault();
            if (txtTim != null) txtTim.Text = "";
        }

        private void dgvLop_Click(object sender, EventArgs e)
        {
            if (dgvLop.CurrentRow != null && dgvLop.CurrentRow.Index >= 0)
            {
                int i = dgvLop.CurrentRow.Index;
                txtMaLop.Text = dgvLop.Rows[i].Cells["MaLop"].Value?.ToString();
                txtTenLop.Text = dgvLop.Rows[i].Cells["TenLop"].Value?.ToString();
                cbKhoi.Text = dgvLop.Rows[i].Cells["Khoi"].Value?.ToString();
                txtNamHoc.Text = dgvLop.Rows[i].Cells["NamHoc"].Value?.ToString();
                cbGVCN.SelectedValue = dgvLop.Rows[i].Cells["MaGV_CN"].Value?.ToString();

                if (nudSiSoToiDa != null && dgvLop.Columns.Contains("SiSoToiDa"))
                {
                    string maxStr = dgvLop.Rows[i].Cells["SiSoToiDa"].Value?.ToString();
                    if (int.TryParse(maxStr, out int max)) nudSiSoToiDa.Value = max;
                }
                MoKhoa(false);
            }
        }

        private void dgvLop_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string maLop = dgvLop.Rows[e.RowIndex].Cells["MaLop"].Value.ToString();
                string tenLop = dgvLop.Rows[e.RowIndex].Cells["TenLop"].Value.ToString();
                frmDanhSachHocSinh frm = new frmDanhSachHocSinh(maLop, tenLop);
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.ShowDialog();
            }
        }
    }
}