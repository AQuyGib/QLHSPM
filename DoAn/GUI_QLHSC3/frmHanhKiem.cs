using System;
using System.Data;
using System.Data.SqlClient; // Cần thêm để load trực tiếp danh sách lớp
using System.Drawing;
using System.Windows.Forms;
using BUS_QLHSC3;
using ET_QLHSC3;

namespace GUI_QLHSC3
{
    public partial class frmHanhKiem : Form
    {
        // Khai báo BUS
        private BUS_Lop busLop = new BUS_Lop();
        private BUS_HanhKiem busHK = new BUS_HanhKiem();

        public frmHanhKiem()
        {
            InitializeComponent();
        }

        private void frmHanhKiem_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.White; // Nền trắng

            // Cấu hình ComboBox Học Kỳ
            cbHocKy.Items.Clear();
            cbHocKy.Items.AddRange(new string[] { "1", "2" });
            cbHocKy.SelectedIndex = 0; // Mặc định HK1

            // Cấu hình ComboBox Xếp Loại
            cbXepLoai.Items.Clear();
            cbXepLoai.Items.AddRange(new string[] { "Tốt", "Khá", "Trung bình", "Yếu" });

            // Năm học mặc định logic theo tháng hiện tại
            SetNamHocMacDinh();

            // Load danh sách Lớp theo năm mặc định
            LoadCbLopTheoNam();

            // Định dạng Style
            DinhDangLuoi();
            StyleNutBam();

            // Khóa các nút ban đầu
            MoKhoa(false);

            // Đăng ký sự kiện: Khi thay đổi năm học -> Load lại lớp
            this.txtNamHoc.Leave += TxtNamHoc_Leave;
            this.txtNamHoc.KeyDown += TxtNamHoc_KeyDown;

            // Đăng ký sự kiện lọc
            cbLop.SelectedIndexChanged += Filter_Changed;
            cbHocKy.SelectedIndexChanged += Filter_Changed;
        }

        private void SetNamHocMacDinh()
        {
            int currentYear = DateTime.Now.Year;
            // Nếu tháng < 8 (tháng 1-7) -> Niên khóa cũ (VD: 2025-2026)
            if (DateTime.Now.Month < 8)
                txtNamHoc.Text = (currentYear - 1) + "-" + currentYear;
            else
                txtNamHoc.Text = currentYear + "-" + (currentYear + 1);
        }

        // --- HÀM LOAD COMBOBOX LỚP THEO NĂM (MỚI) ---
        private void LoadCbLopTheoNam()
        {
            string namHoc = txtNamHoc.Text.Trim();
            if (string.IsNullOrEmpty(namHoc)) return;

            // Sử dụng SqlDataAdapter trực tiếp để gọi SP lọc lớp theo năm
            // (Đảm bảo bạn đã chạy script tạo sp_lay_ds_lop_theo_nam ở bài trước)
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
                catch (Exception ex)
                {
                    // Console.WriteLine(ex.Message); 
                }
            }

            cbLop.DataSource = dt;
            cbLop.DisplayMember = "TenLop";
            cbLop.ValueMember = "MaLop";

            if (dt.Rows.Count > 0)
                cbLop.SelectedIndex = -1; // Reset chọn để người dùng tự chọn
            else
                cbLop.DataSource = null; // Xóa nếu không có lớp nào
        }

        // --- SỰ KIỆN KHI BỘ LỌC THAY ĐỔI ---
        private void Filter_Changed(object sender, EventArgs e)
        {
            LoadData();
        }

        private void TxtNamHoc_Leave(object sender, EventArgs e) => LoadCbLopTheoNam();

        private void TxtNamHoc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadCbLopTheoNam();
                e.SuppressKeyPress = true;
                cbLop.Focus(); // Chuyển sang chọn lớp
            }
        }

        // --- KIỂM TRA NĂM HỌC HỢP LỆ (LOGIC CHẶN NĂM CŨ) ---
        private bool KiemTraNamHocHopLe(string namHocInput)
        {
            try
            {
                int currentSchoolStartYear = DateTime.Now.Month < 8 ? DateTime.Now.Year - 1 : DateTime.Now.Year;
                string[] parts = namHocInput.Split('-');
                if (parts.Length < 1) return false;

                int inputStartYear = int.Parse(parts[0].Trim());

                // Nếu năm nhập vào nhỏ hơn năm hiện tại -> Là năm cũ -> Chặn
                if (inputStartYear < currentSchoolStartYear) return false;

                return true;
            }
            catch { return false; }
        }

        // --- HÀM TẢI DỮ LIỆU LÊN GRID ---
        private void LoadData()
        {
            if (cbLop.SelectedValue == null)
            {
                dgvHanhKiem.DataSource = null;
                return;
            }

            string maLop = cbLop.SelectedValue.ToString();
            string namHoc = txtNamHoc.Text.Trim();

            if (!int.TryParse(cbHocKy.Text, out int hocKy)) return;

            try
            {
                dgvHanhKiem.DataSource = busHK.LayDS(maLop, hocKy, namHoc);

                if (dgvHanhKiem.Columns.Contains("MaHS")) dgvHanhKiem.Columns["MaHS"].HeaderText = "Mã HS";
                if (dgvHanhKiem.Columns.Contains("HoTen")) dgvHanhKiem.Columns["HoTen"].HeaderText = "Họ và Tên";
                if (dgvHanhKiem.Columns.Contains("HocKy")) dgvHanhKiem.Columns["HocKy"].Visible = false;
                if (dgvHanhKiem.Columns.Contains("NamHoc")) dgvHanhKiem.Columns["NamHoc"].Visible = false;
                if (dgvHanhKiem.Columns.Contains("XepLoai"))
                {
                    dgvHanhKiem.Columns["XepLoai"].HeaderText = "Xếp Loại";
                    dgvHanhKiem.Columns["XepLoai"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                if (dgvHanhKiem.Columns.Contains("NhanXet")) dgvHanhKiem.Columns["NhanXet"].HeaderText = "Nhận Xét";
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        // --- SỰ KIỆN CLICK VÀO LƯỚI ---
        private void dgvHanhKiem_Click(object sender, EventArgs e)
        {
            if (dgvHanhKiem.CurrentRow != null && dgvHanhKiem.CurrentRow.Index >= 0)
            {
                int i = dgvHanhKiem.CurrentRow.Index;

                txtMaHS.Text = dgvHanhKiem.Rows[i].Cells["MaHS"].Value?.ToString();
                txtHoTen.Text = dgvHanhKiem.Rows[i].Cells["HoTen"].Value?.ToString();

                string xl = dgvHanhKiem.Rows[i].Cells["XepLoai"].Value?.ToString();
                rtbNhanXet.Text = dgvHanhKiem.Rows[i].Cells["NhanXet"].Value?.ToString();

                if (!string.IsNullOrEmpty(xl))
                {
                    cbXepLoai.Text = xl;
                    MoKhoa(true); // Có dữ liệu -> Hiện Sửa/Xóa
                }
                else
                {
                    cbXepLoai.SelectedIndex = -1;
                    MoKhoa(false); // Chưa có -> Hiện Thêm
                }
            }
        }

        // --- NÚT CẬP NHẬT (THÊM) ---
        private void btnThem_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra năm học
            string namHoc = txtNamHoc.Text.Trim();
            if (!KiemTraNamHocHopLe(namHoc))
            {
                MessageBox.Show($"Không thể xếp loại cho năm học cũ ({namHoc})!", "Chặn thao tác", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (string.IsNullOrEmpty(txtMaHS.Text)) { MessageBox.Show("Vui lòng chọn học sinh từ danh sách!"); return; }
            if (cbXepLoai.SelectedIndex == -1) { MessageBox.Show("Vui lòng chọn loại hạnh kiểm!"); return; }

            ET_HanhKiem et = CreateET();

            if (busHK.Them(et))
            {
                MessageBox.Show("Đã thêm xếp loại thành công!");
                LoadData();
                ResetInput();
            }
            else MessageBox.Show("Lỗi thêm (Có thể đã tồn tại)!");
        }

        // --- NÚT SỬA ---
        private void btnSua_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra năm học
            string namHoc = txtNamHoc.Text.Trim();
            if (!KiemTraNamHocHopLe(namHoc))
            {
                MessageBox.Show("Không thể sửa dữ liệu của năm học cũ!", "Chặn thao tác", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (MessageBox.Show("Bạn muốn sửa xếp loại này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                ET_HanhKiem et = CreateET();
                if (busHK.Sua(et))
                {
                    MessageBox.Show("Sửa thành công!");
                    LoadData();
                    ResetInput();
                }
                else MessageBox.Show("Lỗi sửa!");
            }
        }

        // --- NÚT XÓA ---
        private void btnXoa_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra năm học
            string namHoc = txtNamHoc.Text.Trim();
            if (!KiemTraNamHocHopLe(namHoc))
            {
                MessageBox.Show("Không thể xóa dữ liệu của năm học cũ!", "Chặn thao tác", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (MessageBox.Show("Xóa hạnh kiểm của học sinh này?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (busHK.Xoa(txtMaHS.Text, int.Parse(cbHocKy.Text), txtNamHoc.Text))
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                    ResetInput();
                }
                else MessageBox.Show("Lỗi xóa!");
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ResetInput();
            SetNamHocMacDinh();
            LoadCbLopTheoNam(); // Reset về năm hiện tại
        }

        private ET_HanhKiem CreateET()
        {
            return new ET_HanhKiem(
                txtMaHS.Text,
                int.Parse(cbHocKy.Text),
                txtNamHoc.Text,
                cbXepLoai.Text,
                rtbNhanXet.Text
            );
        }

        private void ResetInput()
        {
            txtMaHS.Clear();
            txtHoTen.Clear();
            cbXepLoai.SelectedIndex = -1;
            rtbNhanXet.Clear();
            MoKhoa(false);
        }

        private void MoKhoa(bool daCoDuLieu)
        {
            btnThem.Enabled = !daCoDuLieu;
            btnSua.Enabled = daCoDuLieu;
            btnXoa.Enabled = daCoDuLieu;
        }

        private void DinhDangLuoi()
        {
            dgvHanhKiem.BorderStyle = BorderStyle.None;
            dgvHanhKiem.BackgroundColor = Color.White;
            dgvHanhKiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHanhKiem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHanhKiem.ReadOnly = true;
            dgvHanhKiem.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 86, 154);
            dgvHanhKiem.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHanhKiem.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvHanhKiem.EnableHeadersVisualStyles = false;
            dgvHanhKiem.RowTemplate.Height = 30;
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
        }
    }
}