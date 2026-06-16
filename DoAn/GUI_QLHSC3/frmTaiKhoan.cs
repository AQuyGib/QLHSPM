using System;
using System.Drawing;
using System.Windows.Forms;
using BUS_QLHSC3;
using ET_QLHSC3;

namespace GUI_QLHSC3
{
    public partial class frmTaiKhoan : Form
    {
        private BUS_TaiKhoan busTK = new BUS_TaiKhoan();
        private BUS_GiaoVien busGV = new BUS_GiaoVien();
        private BUS_HocSinh busHS = new BUS_HocSinh();

        public frmTaiKhoan()
        {
            InitializeComponent();
        }

        private void frmTaiKhoan_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadCombos();
            DinhDangLuoi();

            cbVaiTro.SelectedIndex = 0;

            // Gắn sự kiện thủ công (nếu Designer bị lỗi mất sự kiện)
            cbVaiTro.SelectedIndexChanged += CbVaiTro_SelectedIndexChanged;
            CbVaiTro_SelectedIndexChanged(null, null);

            // Gắn sự kiện cho nút tìm kiếm và ô nhập liệu
            btnTimKiem.Click += btnTimKiem_Click;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
        }

        private void LoadData()
        {
            dgvTaiKhoan.DataSource = busTK.LayDS();
        }

        private void LoadCombos()
        {
            cbVaiTro.Items.AddRange(new string[] { "QuanTri", "GiaoVien", "HocSinh" });

            // Load GV
            cbGiaoVien.DataSource = busGV.LayDS();
            cbGiaoVien.DisplayMember = "HoTenGV";
            cbGiaoVien.ValueMember = "MaGV";
            cbGiaoVien.SelectedIndex = -1;

            // Load HS
            try
            {
                cbHocSinh.DataSource = busHS.LayDS();
                cbHocSinh.DisplayMember = "HoTen";
                cbHocSinh.ValueMember = "MaHS";
                cbHocSinh.SelectedIndex = -1;
            }
            catch { }
        }

        private void CbVaiTro_SelectedIndexChanged(object sender, EventArgs e)
        {
            string vaiTro = cbVaiTro.SelectedItem?.ToString();

            cbGiaoVien.Visible = false;
            cbHocSinh.Visible = false;
            lblDoiTuong.Visible = false;

            if (vaiTro == "GiaoVien")
            {
                lblDoiTuong.Visible = true;
                lblDoiTuong.Text = "Chọn Giáo Viên:";
                cbGiaoVien.Visible = true;
            }
            else if (vaiTro == "HocSinh")
            {
                lblDoiTuong.Visible = true;
                lblDoiTuong.Text = "Chọn Học Sinh:";
                cbHocSinh.Visible = true;
            }
        }

        // --- SỰ KIỆN TÌM KIẾM ---
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                dgvTaiKhoan.DataSource = busTK.TimKiem(tuKhoa);
            }
            else
            {
                LoadData(); // Nếu ô tìm kiếm trống thì load lại toàn bộ
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            // Tìm kiếm ngay khi gõ phím (Real-time search)
            string tuKhoa = txtTimKiem.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                LoadData(); // Xóa hết chữ thì trở về mặc định
            }
            else
            {
                dgvTaiKhoan.DataSource = busTK.TimKiem(tuKhoa);
            }
        }
        // -------------------------

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text)) return;

            string maGV = null;
            string maHS = null;
            string vaiTro = cbVaiTro.Text;

            if (vaiTro == "GiaoVien")
            {
                if (cbGiaoVien.SelectedValue == null) { MessageBox.Show("Chưa chọn GV!"); return; }
                maGV = cbGiaoVien.SelectedValue.ToString();
            }
            else if (vaiTro == "HocSinh")
            {
                if (cbHocSinh.SelectedValue == null) { MessageBox.Show("Chưa chọn HS!"); return; }
                maHS = cbHocSinh.SelectedValue.ToString();
            }

            ET_TaiKhoan et = new ET_TaiKhoan(txtTenDangNhap.Text, txtMatKhau.Text, vaiTro, maGV, maHS);
            if (busTK.Them(et))
            {
                MessageBox.Show("Thêm thành công!");
                LoadData();
                ResetForm();
            }
            else MessageBox.Show("Trùng tên đăng nhập!");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string maGV = null;
            string maHS = null;
            string vaiTro = cbVaiTro.Text;

            if (vaiTro == "GiaoVien" && cbGiaoVien.SelectedValue != null) maGV = cbGiaoVien.SelectedValue.ToString();
            if (vaiTro == "HocSinh" && cbHocSinh.SelectedValue != null) maHS = cbHocSinh.SelectedValue.ToString();

            ET_TaiKhoan et = new ET_TaiKhoan(txtTenDangNhap.Text, txtMatKhau.Text, vaiTro, maGV, maHS);

            if (busTK.Sua(et))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
                ResetForm();
            }
            else MessageBox.Show("Lỗi cập nhật!");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xóa tài khoản này?", "Cảnh báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (busTK.Xoa(txtTenDangNhap.Text))
                {
                    MessageBox.Show("Đã xóa!");
                    LoadData();
                    ResetForm();
                }
            }
        }

        private void dgvTaiKhoan_Click(object sender, EventArgs e)
        {
            if (dgvTaiKhoan.CurrentRow != null && dgvTaiKhoan.CurrentRow.Index >= 0)
            {
                int i = dgvTaiKhoan.CurrentRow.Index;
                txtTenDangNhap.Text = dgvTaiKhoan.Rows[i].Cells["TenDangNhap"].Value.ToString();
                txtMatKhau.Text = dgvTaiKhoan.Rows[i].Cells["MatKhau"].Value.ToString();

                string vt = dgvTaiKhoan.Rows[i].Cells["VaiTro"].Value.ToString();
                cbVaiTro.SelectedItem = vt;

                if (vt == "GiaoVien")
                    cbGiaoVien.SelectedValue = dgvTaiKhoan.Rows[i].Cells["MaGV"].Value.ToString();
                else if (vt == "HocSinh")
                    cbHocSinh.SelectedValue = dgvTaiKhoan.Rows[i].Cells["MaHS"].Value.ToString();

                txtTenDangNhap.Enabled = false;
                btnThem.Enabled = false;
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
        }

        private void btnReSet_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cbVaiTro.SelectedIndex = 0;
            txtTimKiem.Clear(); // Xóa ô tìm kiếm
            txtTenDangNhap.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            LoadData();
        }

        private void DinhDangLuoi()
        {
            dgvTaiKhoan.BorderStyle = BorderStyle.None;
            dgvTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTaiKhoan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTaiKhoan.ReadOnly = true;

            dgvTaiKhoan.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(41, 86, 154);
            dgvTaiKhoan.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvTaiKhoan.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvTaiKhoan.EnableHeadersVisualStyles = false;
            dgvTaiKhoan.RowTemplate.Height = 30;

            if (dgvTaiKhoan.Columns.Contains("MatKhau")) dgvTaiKhoan.Columns["MatKhau"].HeaderText = "Mật Khẩu";
            if (dgvTaiKhoan.Columns.Contains("TenDangNhap")) dgvTaiKhoan.Columns["TenDangNhap"].HeaderText = "Username";
            if (dgvTaiKhoan.Columns.Contains("VaiTro")) dgvTaiKhoan.Columns["VaiTro"].HeaderText = "Vai Trò";
            if (dgvTaiKhoan.Columns.Contains("MaGV")) dgvTaiKhoan.Columns["MaGV"].Visible = false;
            if (dgvTaiKhoan.Columns.Contains("MaHS")) dgvTaiKhoan.Columns["MaHS"].Visible = false;

            if (dgvTaiKhoan.Columns.Contains("HoTenGV")) dgvTaiKhoan.Columns["HoTenGV"].HeaderText = "Tên Giáo Viên";
            if (dgvTaiKhoan.Columns.Contains("TenHS")) dgvTaiKhoan.Columns["TenHS"].HeaderText = "Tên Học Sinh";
        }
    }
}