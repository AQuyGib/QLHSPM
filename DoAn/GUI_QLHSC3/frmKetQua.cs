using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BUS_QLHSC3;
using ET_QLHSC3;

namespace GUI_QLHSC3
{
    public partial class frmKetQua : Form
    {
        // Khai báo các BUS cần dùng
        private BUS_Lop busLop = new BUS_Lop();
        private BUS_KetQua busKQ = new BUS_KetQua();
        // Giả sử có BUS_BaoCao từ code cũ của bạn
        // private BUS_BaoCao busBaoCao = new BUS_BaoCao(); 

        public frmKetQua()
        {
            InitializeComponent();
        }

        private void frmKetQua_Load(object sender, EventArgs e)
        {
            SetNamHocMacDinh();
            this.BackColor = System.Drawing.Color.White;
            LoadCbLopTheoNam();
            DinhDangLuoi();

            this.txtNamHoc.Leave += TxtNamHoc_Leave;
            this.txtNamHoc.KeyDown += TxtNamHoc_KeyDown;
        }

        private void SetNamHocMacDinh()
        {
            int currentYear = DateTime.Now.Year;
            if (DateTime.Now.Month < 8)
                txtNamHoc.Text = (currentYear - 1) + "-" + currentYear;
            else
                txtNamHoc.Text = currentYear + "-" + (currentYear + 1);
        }

        // Đã sửa: Gọi qua BUS, không dùng SqlAdapter trực tiếp nữa
        private void LoadCbLopTheoNam()
        {
            string namHoc = txtNamHoc.Text.Trim();
            if (string.IsNullOrEmpty(namHoc)) return;

            DataTable dt = busLop.LayDSTheoNam(namHoc);

            cbLop.DataSource = dt;
            cbLop.DisplayMember = "TenLop";
            cbLop.ValueMember = "MaLop";

            if (dt.Rows.Count > 0) cbLop.SelectedIndex = -1;
            else cbLop.DataSource = null;
        }

        private void TxtNamHoc_Leave(object sender, EventArgs e) => LoadCbLopTheoNam();

        private void TxtNamHoc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadCbLopTheoNam();
                e.SuppressKeyPress = true;
                cbLop.Focus();
            }
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            if (cbLop.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn lớp!");
                return;
            }

            string maLop = cbLop.SelectedValue.ToString();
            string namHoc = txtNamHoc.Text.Trim();

            try
            {
                dgvKetQua.DataSource = busKQ.LayDS(maLop, namHoc);
                CaiDatTieuDeCot();
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message); }
        }

        private void CaiDatTieuDeCot()
        {
            if (dgvKetQua.Columns.Contains("MaHS")) dgvKetQua.Columns["MaHS"].HeaderText = "Mã HS";
            if (dgvKetQua.Columns.Contains("HoTen")) dgvKetQua.Columns["HoTen"].HeaderText = "Họ Tên";
            if (dgvKetQua.Columns.Contains("NgaySinh")) dgvKetQua.Columns["NgaySinh"].HeaderText = "Ngày Sinh";

            if (dgvKetQua.Columns.Contains("DTB_Nam"))
            {
                dgvKetQua.Columns["DTB_Nam"].HeaderText = "ĐTB Năm";
                dgvKetQua.Columns["DTB_Nam"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvKetQua.Columns["DTB_Nam"].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }

            if (dgvKetQua.Columns.Contains("HanhKiem")) dgvKetQua.Columns["HanhKiem"].HeaderText = "Hạnh Kiểm";
            if (dgvKetQua.Columns.Contains("HocLuc")) dgvKetQua.Columns["HocLuc"].HeaderText = "Học Lực";

            if (dgvKetQua.Columns.Contains("KetQuaChinhThuc"))
            {
                dgvKetQua.Columns["KetQuaChinhThuc"].HeaderText = "KẾT QUẢ";
                dgvKetQua.Columns["KetQuaChinhThuc"].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }
        }

        // Đã sửa: Logic xét duyệt chuyển về BUS, GUI chỉ hiển thị và tô màu
        private void btnXetDuyet_Click(object sender, EventArgs e)
        {
            if (dgvKetQua.Rows.Count == 0) return;

            foreach (DataGridViewRow row in dgvKetQua.Rows)
            {
                if (row.IsNewRow) continue;

                float dtb = 0;
                float.TryParse(row.Cells["DTB_Nam"].Value?.ToString(), out dtb);
                string hk = row.Cells["HanhKiem"].Value?.ToString();

                // GỌI BUS ĐỂ LẤY KẾT QUẢ
                string ketQua = busKQ.XetDuyetLenLop(dtb, hk);

                // GUI chỉ lo việc hiển thị màu sắc dựa trên kết quả trả về
                if (ketQua.Contains("Ở lại"))
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.MistyRose;
                else if (ketQua == "Thi lại")
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.LightYellow;
                else
                    row.DefaultCellStyle.BackColor = System.Drawing.Color.MintCream;

                if (dgvKetQua.Columns.Contains("KetQuaChinhThuc"))
                {
                    row.Cells["KetQuaChinhThuc"].Value = ketQua;
                }
            }
            MessageBox.Show("Đã xét duyệt xong! Vui lòng kiểm tra kỹ và bấm LƯU VÀO SỔ.");
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (dgvKetQua.Rows.Count == 0) return;

            int count = 0;
            try
            {
                foreach (DataGridViewRow row in dgvKetQua.Rows)
                {
                    if (row.IsNewRow) continue;

                    string maHS = row.Cells["MaHS"].Value?.ToString();
                    if (string.IsNullOrEmpty(maHS)) continue;

                    float dtb = 0;
                    float.TryParse(row.Cells["DTB_Nam"].Value?.ToString(), out dtb);

                    string hl = row.Cells["HocLuc"].Value?.ToString();
                    string hk = row.Cells["HanhKiem"].Value?.ToString();
                    string kq = row.Cells["KetQuaChinhThuc"].Value?.ToString();

                    if (string.IsNullOrEmpty(kq)) kq = "Chưa xét";

                    ET_KetQua et = new ET_KetQua(maHS, txtNamHoc.Text, dtb, hl, hk, kq);

                    // Gọi BUS để lưu
                    if (busKQ.LuuKetQua(et)) count++;
                }
                MessageBox.Show($"Đã lưu kết quả thành công cho {count} học sinh!");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi khi lưu: " + ex.Message); }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DinhDangLuoi()
        {
            dgvKetQua.BorderStyle = BorderStyle.None;
            dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKetQua.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKetQua.ReadOnly = true;

            dgvKetQua.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(41, 86, 154);
            dgvKetQua.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvKetQua.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvKetQua.EnableHeadersVisualStyles = false;
            dgvKetQua.RowTemplate.Height = 35;
        }

        private void btnInPhieu_Click(object sender, EventArgs e)
        {
            // Logic in ấn giữ nguyên, giả định BUS_BaoCao đã tồn tại
            if (dgvKetQua.CurrentRow == null || dgvKetQua.CurrentRow.IsNewRow || dgvKetQua.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn một học sinh trong danh sách để in!", "Thông báo");
                return;
            }

            string maHS = dgvKetQua.CurrentRow.Cells["MaHS"].Value?.ToString();
            string namHoc = txtNamHoc.Text.Trim();

            if (string.IsNullOrEmpty(maHS))
            {
                MessageBox.Show("Dữ liệu học sinh không hợp lệ.");
                return;
            }

            try
            {
                // Gọi BUS Báo Cáo (Cần đảm bảo class này đã được viết)
                BUS_BaoCao busBaoCao = new BUS_BaoCao();
                DataTable dtRaw = busBaoCao.LayPhieuLienLac(maHS, namHoc);

                if (dtRaw.Rows.Count > 0)
                {
                    dsBaoCao ds = new dsBaoCao();
                    ds.Tables["dtPhieuLienLac"].Merge(dtRaw);

                    rptPhieuLienLac report = new rptPhieuLienLac();
                    report.SetDataSource(ds);

                    frmPhieuLienLac f = new frmPhieuLienLac();
                    f.HienThiBaoCao(report);
                    f.Text = $"Phiếu liên lạc - Học sinh: {maHS}";
                    f.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy bảng điểm của học sinh này trong năm học " + namHoc);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tạo báo cáo: " + ex.Message);
            }
        }
    }
}