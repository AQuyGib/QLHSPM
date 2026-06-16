using System;
using System.Data;
using System.Data.SqlClient; 
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BUS_QLHSC3;
using ET_QLHSC3;

namespace GUI_QLHSC3
{
    public partial class frmPhanCong : Form
    {
        private BUS_PhanCong busPC = new BUS_PhanCong();
        private BUS_GiaoVien busGV = new BUS_GiaoVien();
        private BUS_MonHoc busMH = new BUS_MonHoc();
        private BUS_Lop busLop = new BUS_Lop(); // Cần đảm bảo BUS_Lop có hàm lấy lớp theo năm

        // Biến lưu giá trị cũ
        private string _oldMaGV;
        private string _oldMaMH;
        private string _oldMaLop;
        private string _oldNamHoc;

        public frmPhanCong()
        {
            InitializeComponent();
        }

        private void frmPhanCong_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.White;

            // 1. Load các ComboBox Tĩnh (GV, Môn Học)
            LoadCombosTinh();

            // 2. Thiết lập năm học mặc định và load dữ liệu động (Lớp, GridView)
            SetNamHocMacDinh();

            // 3. Đăng ký sự kiện khi thay đổi năm học
            this.txtNamHoc.Leave += TxtNamHoc_Leave;
            this.txtNamHoc.KeyDown += TxtNamHoc_KeyDown;

            DinhDangLuoi();

            // Load lần đầu
            LoadDataTheoNam();
        }

        // Set năm học dựa trên tháng hiện tại (Tháng 1-7 là HK2 năm cũ, Tháng 8 trở đi là năm mới)
        private void SetNamHocMacDinh()
        {
            int currentYear = DateTime.Now.Year;
            if (DateTime.Now.Month < 8)
                txtNamHoc.Text = (currentYear - 1) + "-" + currentYear;
            else
                txtNamHoc.Text = currentYear + "-" + (currentYear + 1);
        }

        private void LoadCombosTinh()
        {
            try
            {
                // Giáo Viên
                cbGiaoVien.DataSource = busGV.LayDS();
                cbGiaoVien.DisplayMember = "HoTenGV";
                cbGiaoVien.ValueMember = "MaGV";
                cbGiaoVien.SelectedIndex = -1;

                // Môn Học
                cbMonHoc.DataSource = busMH.LayDSMonHoc();
                cbMonHoc.DisplayMember = "TenMH";
                cbMonHoc.ValueMember = "MaMH";
                cbMonHoc.SelectedIndex = -1;
            }
            catch { }
        }

        // --- HÀM QUAN TRỌNG: LOAD DỮ LIỆU THEO NĂM ---
        private void LoadDataTheoNam()
        {
            string namHoc = txtNamHoc.Text.Trim();
            if (string.IsNullOrEmpty(namHoc)) return;

            try
            {
                // 1. Load ComboBox Lớp chỉ thuộc năm này
                LoadCbLopTrucTiep(namHoc);

                // 2. Load GridView chỉ hiện phân công năm này
                dgvPhanCong.DataSource = busPC.LayDSTheoNam(namHoc);

                // Ẩn/Hiện cột
                SetupColumns();
            }
            catch (Exception ex)
            {
                // Console.WriteLine(ex.Message); // Silent error
            }
        }

        private void LoadCbLopTrucTiep(string namHoc)
        {
            // Hàm này thay thế cho BUS_Lop nếu bạn chưa kịp sửa BUS
            string strConnect = @"Data Source=LAPTOP-78P44L27;Initial Catalog=QuanLyHocSinhPTCap3;Integrated Security=True;TrustServerCertificate=True";
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnect))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_lay_ds_lop_theo_nam", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@NamHoc", namHoc);
                    new SqlDataAdapter(cmd).Fill(dt);
                }
                catch { }
            }
            cbLop.DataSource = dt;
            cbLop.DisplayMember = "TenLop";
            cbLop.ValueMember = "MaLop";
            cbLop.SelectedIndex = -1;
        }

        private void SetupColumns()
        {
            if (dgvPhanCong.Columns.Contains("HoTenGV")) dgvPhanCong.Columns["HoTenGV"].HeaderText = "Giáo Viên";
            if (dgvPhanCong.Columns.Contains("TenMH")) dgvPhanCong.Columns["TenMH"].HeaderText = "Môn Học";
            if (dgvPhanCong.Columns.Contains("TenLop")) dgvPhanCong.Columns["TenLop"].HeaderText = "Lớp";
            if (dgvPhanCong.Columns.Contains("NamHoc")) dgvPhanCong.Columns["NamHoc"].HeaderText = "Năm Học";

            string[] cols = { "MaGV", "MaMH", "MaLop" };
            foreach (string c in cols)
                if (dgvPhanCong.Columns.Contains(c)) dgvPhanCong.Columns[c].Visible = false;
        }

        // Sự kiện: Rời khỏi ô năm học -> Load lại dữ liệu
        private void TxtNamHoc_Leave(object sender, EventArgs e) => LoadDataTheoNam();

        private void TxtNamHoc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadDataTheoNam();
                e.SuppressKeyPress = true;
                cbGiaoVien.Focus();
            }
        }

        private void dgvPhanCong_Click(object sender, EventArgs e)
        {
            if (dgvPhanCong.CurrentRow != null && dgvPhanCong.CurrentRow.Index >= 0)
            {
                int i = dgvPhanCong.CurrentRow.Index;
                try
                {
                    cbGiaoVien.SelectedValue = dgvPhanCong.Rows[i].Cells["MaGV"].Value?.ToString();
                    cbMonHoc.SelectedValue = dgvPhanCong.Rows[i].Cells["MaMH"].Value?.ToString();
                    // Lưu ý: Nếu lớp thuộc năm khác với txtNamHoc hiện tại, cbLop có thể không set được value
                    // Nhưng vì Grid đã lọc theo năm, nên cbLop sẽ có dữ liệu khớp.
                    cbLop.SelectedValue = dgvPhanCong.Rows[i].Cells["MaLop"].Value?.ToString();
                    txtNamHoc.Text = dgvPhanCong.Rows[i].Cells["NamHoc"].Value?.ToString();

                    _oldMaGV = cbGiaoVien.SelectedValue?.ToString();
                    _oldMaMH = cbMonHoc.SelectedValue?.ToString();
                    _oldMaLop = cbLop.SelectedValue?.ToString();
                    _oldNamHoc = txtNamHoc.Text;

                    btnThem.Enabled = false;
                    btnXoa.Enabled = true;
                }
                catch { }
            }
        }

        // --- VALIDATE NĂM HỌC ---
        private bool KiemTraNamHocHopLe(string namHocInput)
        {
            // Logic: Năm bắt đầu của input không được nhỏ hơn Năm bắt đầu của Niên khóa hiện tại.
            try
            {
                // 1. Lấy năm bắt đầu hiện tại
                // Nếu tháng hiện tại < 8 (VD: Tháng 5/2026) -> Niên khóa hiện tại là 2025-2026 -> StartYear = 2025 (Year - 1)
                // Nếu tháng hiện tại >= 8 (VD: Tháng 9/2025) -> Niên khóa hiện tại là 2025-2026 -> StartYear = 2025 (Year)
                int currentSchoolStartYear = DateTime.Now.Month < 8 ? DateTime.Now.Year - 1 : DateTime.Now.Year;

                // 2. Parse input (VD: "2024-2025")
                string[] parts = namHocInput.Split('-');
                if (parts.Length < 1) return false;

                int inputStartYear = int.Parse(parts[0].Trim());

                // 3. So sánh
                if (inputStartYear < currentSchoolStartYear)
                {
                    return false; // Năm cũ
                }
                return true;
            }
            catch
            {
                return false; // Lỗi format
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cbGiaoVien.SelectedIndex == -1 || cbMonHoc.SelectedIndex == -1 || cbLop.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string namHoc = txtNamHoc.Text.Trim();

            // --- CHECK LOGIC NĂM HỌC ---
            if (!KiemTraNamHocHopLe(namHoc))
            {
                MessageBox.Show($"Năm học hiện tại là {DateTime.Now.Year}, bạn không thể phân công cho năm học cũ ({namHoc})!",
                    "Lỗi nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string maGV = cbGiaoVien.SelectedValue.ToString();
            string maMH = cbMonHoc.SelectedValue.ToString();
            string maLop = cbLop.SelectedValue.ToString();

            if (busPC.KiemTraTrung(maMH, maLop, namHoc))
            {
                MessageBox.Show($"Lớp {cbLop.Text} đã có GV dạy môn {cbMonHoc.Text} trong năm {namHoc}!", "Trùng lặp");
                return;
            }

            ET_PhanCong et = new ET_PhanCong(maGV, maMH, maLop, namHoc);
            if (busPC.Them(et))
            {
                MessageBox.Show("Phân công thành công!");
                LoadDataTheoNam(); // Reload lại đúng năm đó
                ResetFormInput();
            }
            else MessageBox.Show("Lỗi hệ thống!", "Lỗi");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_oldMaGV)) return;

            if (MessageBox.Show("Bạn muốn hủy phân công này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                ET_PhanCong et = new ET_PhanCong(_oldMaGV, _oldMaMH, _oldMaLop, _oldNamHoc);
                if (busPC.Xoa(et))
                {
                    MessageBox.Show("Đã xóa!");
                    LoadDataTheoNam();
                    ResetFormInput();
                }
                else MessageBox.Show("Lỗi khi xóa!");
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ResetFormInput();
            SetNamHocMacDinh(); // Reset về năm hiện tại
            LoadDataTheoNam();
        }

        private void ResetFormInput()
        {
            cbGiaoVien.SelectedIndex = -1;
            cbMonHoc.SelectedIndex = -1;
            cbLop.SelectedIndex = -1;
            btnThem.Enabled = true;
            btnXoa.Enabled = false;
        }

        private void DinhDangLuoi()
        {
            dgvPhanCong.BorderStyle = BorderStyle.None;
            dgvPhanCong.BackgroundColor = Color.White;
            dgvPhanCong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhanCong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhanCong.ReadOnly = true;
            dgvPhanCong.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 86, 154);
            dgvPhanCong.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPhanCong.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvPhanCong.EnableHeadersVisualStyles = false;
            dgvPhanCong.RowTemplate.Height = 30;
        }
    }
}