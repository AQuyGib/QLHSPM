using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BUS_QLHSC3;

namespace GUI_QLHSC3
{
    public partial class frmTraCuu : Form
    {
        private BUS_Diem busDiem = new BUS_Diem();
        private string _userHocSinh; // Biến lưu user đăng nhập

        // Constructor nhận Username (được truyền từ trangchu)
        public frmTraCuu(string user)
        {
            InitializeComponent();
            _userHocSinh = user;
        }

        private void frmTraCuu_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.White;

            // Cài đặt mặc định
            cbHocKy.SelectedIndex = 0; // Học kỳ 1
            txtNamHoc.Text = DateTime.Now.Year + "-" + (DateTime.Now.Year + 1);

            // Load thông tin học sinh lên Label (Xin chào...)
            LoadThongTinHS();

            // Định dạng lưới
            DinhDangLuoi();

            // Tự động load điểm học kỳ 1 ngay khi mở
            btnXem_Click(sender, e);
        }

        private void LoadThongTinHS()
        {
            try
            {
                DataTable dt = busDiem.LayThongTinHS(_userHocSinh);
                if (dt.Rows.Count > 0)
                {
                    string ten = dt.Rows[0]["HoTen"].ToString();
                    string lop = dt.Rows[0]["TenLop"].ToString();
                    lblInfo.Text = $"Học sinh: {ten}  -  Lớp: {lop}";
                }
                else
                {
                    lblInfo.Text = "Không tìm thấy thông tin học sinh liên kết với tài khoản này.";
                }
            }
            catch { lblInfo.Text = "Lỗi kết nối dữ liệu."; }
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            try
            {
                int hk = int.Parse(cbHocKy.Text);
                string nam = txtNamHoc.Text.Trim();

                DataTable dt = busDiem.TraCuuCaNhan(_userHocSinh, hk, nam);
                dgvDiem.DataSource = dt;

                // Đổi tên cột hiển thị cho đẹp
                if (dgvDiem.Columns.Contains("TenMH"))
                {
                    dgvDiem.Columns["TenMH"].HeaderText = "Môn Học";
                    dgvDiem.Columns["TenMH"].Width = 200;
                }

                if (dgvDiem.Columns.Contains("DiemMieng")) dgvDiem.Columns["DiemMieng"].HeaderText = "Điểm Miệng";
                if (dgvDiem.Columns.Contains("Diem15Phut")) dgvDiem.Columns["Diem15Phut"].HeaderText = "15 Phút";
                if (dgvDiem.Columns.Contains("Diem1Tiet")) dgvDiem.Columns["Diem1Tiet"].HeaderText = "1 Tiết (x2)";
                if (dgvDiem.Columns.Contains("DiemThi")) dgvDiem.Columns["DiemThi"].HeaderText = "Thi HK (x3)";

                // Cột Điểm Trung Bình
                if (dgvDiem.Columns.Contains("DiemTB"))
                {
                    dgvDiem.Columns["DiemTB"].HeaderText = "Trung Bình";
                    dgvDiem.Columns["DiemTB"].DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    dgvDiem.Columns["DiemTB"].DefaultCellStyle.ForeColor = Color.Red;
                    dgvDiem.Columns["DiemTB"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void DinhDangLuoi()
        {
            dgvDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDiem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDiem.EnableHeadersVisualStyles = false;

            // Header Xanh
            dgvDiem.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 86, 154);
            dgvDiem.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDiem.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvDiem.ColumnHeadersHeight = 40;

            // Row
            dgvDiem.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvDiem.RowTemplate.Height = 35;

            // Căn giữa các cột điểm
            foreach (DataGridViewColumn col in dgvDiem.Columns)
            {
                if (col.Name != "TenMH") // Trừ cột Tên môn, còn lại căn giữa
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }
    }
}