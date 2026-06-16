using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BUS_QLHSC3;
using ET_QLHSC3;

namespace GUI_QLHSC3
{
    public partial class frmNhapDiem : Form
    {
        // Khởi tạo các lớp BUS
        private BUS_Diem busDiem = new BUS_Diem();
        private BUS_Lop busLop = new BUS_Lop();
        private BUS_MonHoc busMon = new BUS_MonHoc();

        // Biến lưu mã giáo viên đăng nhập (để kiểm tra quyền)
        private string _maGVDangNhap = null;

        public frmNhapDiem(string maGV = null)
        {
            InitializeComponent();
            _maGVDangNhap = maGV;
        }

        // =========================================================
        // 1. FORM LOAD & CẤU HÌNH BAN ĐẦU
        // =========================================================
        private void frmNhapDiem_Load(object sender, EventArgs e)
        {
            // 1. Cài đặt năm học mặc định (Năm hiện tại)
            int currentYear = DateTime.Now.Year;
            // Logic: Nếu tháng < 8 (tháng 1-7) => Vẫn thuộc HK2 năm cũ.
            if (DateTime.Now.Month < 8)
                txtNamHoc.Text = (currentYear - 1) + "-" + currentYear;
            else
                txtNamHoc.Text = currentYear + "-" + (currentYear + 1);

            // 2. Load dữ liệu Môn học và Lớp
            LoadDataBanDau();

            cbHocKy.SelectedIndex = 0; // Mặc định HK1
            DinhDangLuoi();            // Cấu hình giao diện lưới

            // 3. Đăng ký sự kiện: Khi rời khỏi ô Năm Học -> Load lại danh sách lớp
            this.txtNamHoc.Leave += TxtNamHoc_Leave;
            this.txtNamHoc.KeyDown += TxtNamHoc_KeyDown;
        }

        private void LoadDataBanDau()
        {
            try
            {
                // Load Môn Học
                cbMonHoc.DataSource = busMon.LayDSMonHoc();
                cbMonHoc.DisplayMember = "TenMH";
                cbMonHoc.ValueMember = "MaMH";
                cbMonHoc.SelectedIndex = -1;

                // Load Lớp (theo năm học mặc định vừa gán)
                LoadComboboxLop();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi load dữ liệu ban đầu: " + ex.Message); }
        }

        private void DinhDangLuoi()
        {
            dgvNhapDiem.BorderStyle = BorderStyle.None;
            dgvNhapDiem.BackgroundColor = Color.White;
            dgvNhapDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // Cho phép chọn từng ô để sửa
            dgvNhapDiem.SelectionMode = DataGridViewSelectionMode.CellSelect;

            dgvNhapDiem.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 86, 154);
            dgvNhapDiem.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvNhapDiem.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvNhapDiem.EnableHeadersVisualStyles = false;
            dgvNhapDiem.ColumnHeadersHeight = 40;
            dgvNhapDiem.RowTemplate.Height = 35;
        }

        // =========================================================
        // 2. XỬ LÝ LỌC LỚP THEO NĂM HỌC
        // =========================================================

        // Khi nhấn Enter ở ô Năm học
        private void TxtNamHoc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadComboboxLop();
                // Bỏ tiếng "ding" của windows khi nhấn enter
                e.SuppressKeyPress = true;
                // Chuyển focus sang ô tiếp theo cho tiện
                cbLop.Focus();
            }
        }

        // Khi click chuột ra chỗ khác
        private void TxtNamHoc_Leave(object sender, EventArgs e)
        {
            LoadComboboxLop();
        }

        private void LoadComboboxLop()
        {
            string namHoc = txtNamHoc.Text.Trim();
            if (string.IsNullOrEmpty(namHoc)) return;

            try
            {
                // Gọi hàm BUS để lấy danh sách lớp THEO NĂM
                // (Đảm bảo bạn đã thêm hàm LayDSLopTheoNam vào BUS_Diem hoặc BUS_Lop như hướng dẫn trước)
                DataTable dtLop = busDiem.LayDSLopTheoNam(namHoc);

                cbLop.DataSource = dtLop;
                cbLop.DisplayMember = "TenLop";
                cbLop.ValueMember = "MaLop";

                if (dtLop.Rows.Count > 0)
                {
                    cbLop.SelectedIndex = -1; // Reset chọn
                }
                else
                {
                    cbLop.DataSource = null; // Xóa danh sách nếu không có lớp nào
                }
            }
            catch (Exception ex)
            {
                // Chỉ hiện lỗi nếu thực sự cần thiết, tránh popup liên tục
                Console.WriteLine("Lỗi load lớp: " + ex.Message);
            }
        }

        // =========================================================
        // 3. CHỨC NĂNG XEM VÀ CẤU HÌNH CỘT
        // =========================================================
        private void btnXem_Click(object sender, EventArgs e)
        {
            if (cbLop.SelectedValue == null || cbMonHoc.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Lớp và Môn học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string maLop = cbLop.SelectedValue.ToString();
                string maMH = cbMonHoc.SelectedValue.ToString();
                int hocKy = int.Parse(cbHocKy.Text);
                string namHoc = txtNamHoc.Text.Trim();

                // Lấy danh sách điểm (Kèm tên học sinh)
                DataTable dt = busDiem.LayDS(maLop, maMH, hocKy, namHoc);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show($"Lớp {cbLop.Text} năm {namHoc} chưa có học sinh nào!", "Thông tin");
                }

                dgvNhapDiem.DataSource = dt;
                CauHinhCotSauKhiLoad();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải bảng điểm: " + ex.Message);
            }
        }

        private void CauHinhCotSauKhiLoad()
        {
            // Cột Mã HS
            if (dgvNhapDiem.Columns.Contains("MaHS"))
            {
                dgvNhapDiem.Columns["MaHS"].ReadOnly = true;
                dgvNhapDiem.Columns["MaHS"].HeaderText = "Mã HS";
                dgvNhapDiem.Columns["MaHS"].Width = 100;
            }
            // Cột Họ Tên
            if (dgvNhapDiem.Columns.Contains("HoTen"))
            {
                dgvNhapDiem.Columns["HoTen"].ReadOnly = true;
                dgvNhapDiem.Columns["HoTen"].HeaderText = "Họ và Tên";
                dgvNhapDiem.Columns["HoTen"].Width = 200;
            }

            // Các cột Điểm (Căn giữa)
            string[] cotDiem = { "DiemMieng", "Diem15Phut", "Diem1Tiet", "DiemThi" };
            foreach (string col in cotDiem)
            {
                if (dgvNhapDiem.Columns.Contains(col))
                {
                    dgvNhapDiem.Columns[col].Width = 100;
                    dgvNhapDiem.Columns[col].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }

            // Cột Điểm TB (Nổi bật)
            if (dgvNhapDiem.Columns.Contains("DiemTB"))
            {
                dgvNhapDiem.Columns["DiemTB"].ReadOnly = true;
                dgvNhapDiem.Columns["DiemTB"].HeaderText = "ĐTB";
                dgvNhapDiem.Columns["DiemTB"].DefaultCellStyle.BackColor = Color.LightYellow;
                dgvNhapDiem.Columns["DiemTB"].DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                dgvNhapDiem.Columns["DiemTB"].DefaultCellStyle.Format = "N2"; // 2 số lẻ
                dgvNhapDiem.Columns["DiemTB"].Width = 80;
                dgvNhapDiem.Columns["DiemTB"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // Đặt lại tên hiển thị tiếng Việt
            if (dgvNhapDiem.Columns.Contains("DiemMieng")) dgvNhapDiem.Columns["DiemMieng"].HeaderText = "Miệng";
            if (dgvNhapDiem.Columns.Contains("Diem15Phut")) dgvNhapDiem.Columns["Diem15Phut"].HeaderText = "15 Phút";
            if (dgvNhapDiem.Columns.Contains("Diem1Tiet")) dgvNhapDiem.Columns["Diem1Tiet"].HeaderText = "1 Tiết (x2)";
            if (dgvNhapDiem.Columns.Contains("DiemThi")) dgvNhapDiem.Columns["DiemThi"].HeaderText = "Thi (x3)";
        }

        // =========================================================
        // 4. XỬ LÝ TÍNH TOÁN VÀ VALIDATE TRÊN LƯỚI
        // =========================================================

        // Sự kiện: Xác nhận giá trị ngay khi gõ xong (để sự kiện Changed bắt được ngay)
        private void DgvNhapDiem_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvNhapDiem.IsCurrentCellDirty)
            {
                dgvNhapDiem.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        // Sự kiện: Khi giá trị ô thay đổi -> Tính lại ĐTB dòng đó
        private void dgvNhapDiem_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string colName = dgvNhapDiem.Columns[e.ColumnIndex].Name;

            // Chỉ tính lại khi sửa các cột điểm
            if (colName == "DiemMieng" || colName == "Diem15Phut" || colName == "Diem1Tiet" || colName == "DiemThi")
            {
                TinhDiemTrungBinhRow(e.RowIndex);
            }
        }

        private void TinhDiemTrungBinhRow(int rowIndex)
        {
            try
            {
                DataGridViewRow row = dgvNhapDiem.Rows[rowIndex];

                // Lấy điểm (nếu ô trống coi như 0 để tính tạm, hoặc bỏ qua nếu muốn chặt chẽ)
                float dMieng = ParseFloat(row.Cells["DiemMieng"].Value);
                float d15 = ParseFloat(row.Cells["Diem15Phut"].Value);
                float d1Tiet = ParseFloat(row.Cells["Diem1Tiet"].Value);
                float dThi = ParseFloat(row.Cells["DiemThi"].Value);

                // Công thức: (M + 15p + 1Tiết*2 + Thi*3) / 7
                float dtb = (dMieng + d15 + (d1Tiet * 2) + (dThi * 3)) / 7;

                if (dgvNhapDiem.Columns.Contains("DiemTB"))
                    row.Cells["DiemTB"].Value = Math.Round(dtb, 2);
            }
            catch { }
        }

        // Hàm phụ chuyển đổi object sang float an toàn
        private float ParseFloat(object val)
        {
            if (val == null || string.IsNullOrWhiteSpace(val.ToString())) return 0;
            if (float.TryParse(val.ToString(), out float res)) return res;
            return 0;
        }

        // Sự kiện: Kiểm tra nhập liệu (Chỉ cho nhập số từ 0-10)
        private void DgvNhapDiem_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            // Chỉ check các cột điểm
            if (dgvNhapDiem.Columns[e.ColumnIndex].Name.StartsWith("Diem") && !dgvNhapDiem.Columns[e.ColumnIndex].Name.Contains("TB"))
            {
                string val = e.FormattedValue.ToString();
                if (string.IsNullOrWhiteSpace(val)) return; // Cho phép xóa trắng

                if (!float.TryParse(val, out float diem) || diem < 0 || diem > 10)
                {
                    MessageBox.Show("Điểm phải là số từ 0 đến 10!");
                    e.Cancel = true; // Không cho rời khỏi ô nếu nhập sai
                }
            }
        }

        // =========================================================
        // 5. CHỨC NĂNG LƯU DỮ LIỆU
        // =========================================================
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (dgvNhapDiem.Rows.Count == 0) return;
            if (cbMonHoc.SelectedValue == null)
            {
                MessageBox.Show("Chưa chọn Môn học!"); return;
            }

            string maMH = cbMonHoc.SelectedValue.ToString();
            int hocKy = int.Parse(cbHocKy.Text);
            string namHoc = txtNamHoc.Text.Trim();
            int count = 0;
            string errorMsg = "";

            // Duyệt từng dòng để lưu
            foreach (DataGridViewRow row in dgvNhapDiem.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells["MaHS"].Value == null) continue;

                string maHS = row.Cells["MaHS"].Value.ToString();
                float dMieng = ParseFloat(row.Cells["DiemMieng"].Value);
                float d15 = ParseFloat(row.Cells["Diem15Phut"].Value);
                float d1Tiet = ParseFloat(row.Cells["Diem1Tiet"].Value);
                float dThi = ParseFloat(row.Cells["DiemThi"].Value);

                ET_Diem et = new ET_Diem(maHS, maMH, hocKy, namHoc, dMieng, d15, d1Tiet, dThi);

                // Gọi BUS lưu (có truyền mã GV để check quyền nếu cần)
                if (busDiem.LuuDiem(et, _maGVDangNhap))
                {
                    count++;
                }
                else
                {
                    // Nếu lưu thất bại (thường do phân quyền)
                    if (string.IsNullOrEmpty(errorMsg))
                        errorMsg = "Một số học sinh không lưu được do lỗi phân quyền hoặc kết nối.";
                }
            }

            if (count > 0)
                MessageBox.Show($"Đã lưu thành công điểm cho {count} học sinh!", "Thông báo");

            if (!string.IsNullOrEmpty(errorMsg))
                MessageBox.Show(errorMsg, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // =========================================================
        // 6. CÁC NÚT KHÁC
        // =========================================================
        private void btnThoat_Click(object sender, EventArgs e) => this.Close();

        private void btnInbangdiem_Click(object sender, EventArgs e)
        {
            if (cbLop.SelectedValue == null || cbMonHoc.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Lớp và Môn học để in!"); return;
            }

            // Mở form in ấn (đảm bảo bạn đã có form này)
            frmInBangDiemMon frm = new frmInBangDiemMon(
                cbLop.SelectedValue.ToString(),
                cbMonHoc.SelectedValue.ToString(),
                int.Parse(cbHocKy.Text),
                txtNamHoc.Text
            );
            frm.ShowDialog();
        }
    }
}