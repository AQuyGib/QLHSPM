using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS_QLHSC3; // Sử dụng BUS
using ET_QLHSC3;
using LiveCharts.Wpf;
using LiveCharts;
using System.Windows.Media;

namespace GUI_QLHSC3
{
    public partial class trangchu : Form
    {
        // 1. KHAI BÁO BIẾN DÙNG CHUNG
        private Button currentButton;
        private Form activeForm;
        private string _vaiTro = "";
        private string _taiKhoan = "";

        // Khai báo BUS
        private BUS_ThongKe busThongKe = new BUS_ThongKe();

        // 2. CONSTRUCTOR
        public trangchu(string vaiTro, string taiKhoan)
        {
            InitializeComponent();
            this._vaiTro = (vaiTro ?? "").Trim();
            this._taiKhoan = taiKhoan;
        }

        public trangchu()
        {
            InitializeComponent();
        }

        private void trangchu_Load(object sender, EventArgs e)
        {
            // Tắt viền form cho đẹp (Optional)
            this.FormBorderStyle = FormBorderStyle.None;

            // Gọi hàm cập nhật dữ liệu thông qua BUS
            CapNhatSoLieuTongQuan();
            TaoBieuDoSiSoLop();

            // Gọi hàm phân quyền mới
            PhanQuyen();

            // Căn giữa Label
            if (Panel8 != null && lb1 != null) CanGiuaLabel(lb1, Panel8);
            if (Panel9 != null && lb2 != null) CanGiuaLabel(lb2, Panel9);
            if (Panel10 != null && lb3 != null) CanGiuaLabel(lb3, Panel10);
            if (Panel8 != null && lb1a != null) CanGiuaLabel(lb1a, Panel8);
            if (Panel9 != null && lb1b != null) CanGiuaLabel(lb1b, Panel9);
            if (Panel10 != null && lb1c != null) CanGiuaLabel(lb1c, Panel10);

            // Hiện Dashboard
            if (panelDashboard != null) panelDashboard.Visible = true;

            // Cập nhật tên người dùng
            if (lblXinChao != null)
            {
                lblXinChao.Text = "Xin Chào: " + _taiKhoan;
            }
        }

        // =============================================================
        // PHÂN QUYỀN (ĐÃ CHỈNH SỬA HỢP LÝ HƠN)
        // =============================================================
        private void PhanQuyen()
        {
            // Mặc định: Admin (QuanTri) sẽ nhìn thấy tất cả, không cần if cho Admin.

            // 1. QUYỀN HỌC SINH (Hạn chế nhất)
            if (string.Equals(_vaiTro, "HocSinh", StringComparison.OrdinalIgnoreCase))
            {
                // Ẩn toàn bộ chức năng quản lý, nhập liệu, cấu hình
                AnNut(btnGiaoVien);
                AnNut(btnHocSinh);
                AnNut(btnLopHoc);
                AnNut(btnMonHoc);
                AnNut(btnPhanCong);
                AnNut(btnNhapDiem);
                AnNut(btnHanhKiem);
                AnNut(btnTongKet);
                AnNut(btnTaiKhoan);

                // Học sinh cũng không nên xem Thống kê báo cáo toàn trường
                AnNut(btnThongKe);

                // CHỈ GIỮ LẠI: TrangChu, TraCuu
            }
            // 2. QUYỀN GIÁO VIÊN (Tác nghiệp chuyên môn)
            else if (string.Equals(_vaiTro, "GiaoVien", StringComparison.OrdinalIgnoreCase))
            {
                // Ẩn các chức năng Quản trị hệ thống & Cấu hình (Chỉ Admin mới được làm)
                AnNut(btnTaiKhoan); // Quản lý user
                AnNut(btnGiaoVien); // Quản lý nhân sự giáo viên (Thêm/Xóa GV khác)
                AnNut(btnPhanCong); // Phân công ai dạy lớp nào (Do BGH làm)
                AnNut(btnMonHoc);   // Thêm bớt môn học trong trường
                AnNut(btnLopHoc);   // Thêm bớt lớp học

                // Giáo viên ĐƯỢC PHÉP truy cập:
                // - Quản lý Học sinh (btnHocSinh): Để xem danh sách lớp chủ nhiệm
                // - Nhập điểm (btnNhapDiem): Nghiệp vụ chính
                // - Hạnh kiểm (btnHanhKiem): Nghiệp vụ chính
                // - Tổng kết (btnTongKet): Xem kết quả
                // - Thống kê (btnThongKe): Xem báo cáo
                // - Tra cứu (btnTraCuu)
            }
        }

        private void AnNut(Button btn)
        {
            if (btn != null) btn.Visible = false;
        }

        // =============================================================
        // CẬP NHẬT SỐ LIỆU TỪ BUS
        // =============================================================

        private void CapNhatSoLieuTongQuan()
        {
            try
            {
                // Lấy dữ liệu từ lớp BUS
                int tongGV = busThongKe.LayTongGiaoVien();
                int tongHS = busThongKe.LayTongHocSinh();
                int tongLop = busThongKe.LayTongLop();

                // Hiển thị lên giao diện
                lb1b.Text = tongGV.ToString(); // Giáo viên (Cam)
                lb1a.Text = tongHS.ToString(); // Học sinh (Xanh lá)
                lb1c.Text = tongLop.ToString(); // Lớp học (Tím)
            }
            catch (Exception ex)
            {
                // Không hiện popup lỗi khi load dashboard để tránh khó chịu
                Console.WriteLine("Lỗi lấy số liệu: " + ex.Message);
            }
        }

        private void TaoBieuDoSiSoLop()
        {
            if (cartesianChart2 == null) return;

            // Xóa dữ liệu cũ
            cartesianChart2.Series.Clear();
            cartesianChart2.AxisX.Clear();
            cartesianChart2.AxisY.Clear();

            // Tạo các danh sách chứa dữ liệu
            List<string> tenLopList = new List<string>();
            ChartValues<int> namList = new ChartValues<int>();
            ChartValues<int> nuList = new ChartValues<int>();

            try
            {
                DataTable dt = busThongKe.LayDuLieuBieuDo();

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        tenLopList.Add(row["TenLop"].ToString());

                        int soNam = row["SoNam"] != DBNull.Value ? Convert.ToInt32(row["SoNam"]) : 0;
                        int soNu = row["SoNu"] != DBNull.Value ? Convert.ToInt32(row["SoNu"]) : 0;

                        namList.Add(soNam);
                        nuList.Add(soNu);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi biểu đồ: " + ex.Message);
            }

            // Định nghĩa màu sắc
            var mauNam = new SolidColorBrush(System.Windows.Media.Color.FromRgb(41, 86, 154)); // Xanh đậm
            var mauNu = new SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 105, 180)); // Hồng

            // Tạo bộ dữ liệu (Series)
            cartesianChart2.Series = new SeriesCollection
            {
                new ColumnSeries
                {
                    Title = "Nam",
                    Values = namList,
                    Fill = mauNam,
                    DataLabels = true,
                    MaxColumnWidth = 35
                },
                new ColumnSeries
                {
                    Title = "Nữ",
                    Values = nuList,
                    Fill = mauNu,
                    DataLabels = true,
                    MaxColumnWidth = 35
                }
            };

            // Trục X
            cartesianChart2.AxisX.Add(new Axis
            {
                Title = "Lớp",
                Labels = tenLopList,
                Separator = new Separator { Step = 1, IsEnabled = false }
            });

            // Trục Y
            cartesianChart2.AxisY.Add(new Axis
            {
                Title = "Số lượng",
                LabelFormatter = value => value.ToString("N0"),
                MinValue = 0
            });

            cartesianChart2.LegendLocation = LegendLocation.Bottom;
        }

        // =============================================================
        // CÁC SỰ KIỆN NÚT VÀ ĐIỀU HƯỚNG
        // =============================================================

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void picThoat_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có muốn đăng xuất không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                this.Hide();
                frmdangnhap login = new frmdangnhap();
                login.ShowDialog();
                this.Close();
            }
        }

        private void ActivateButton(object btnSender)
        {
            if (btnSender != null)
            {
                if (currentButton != (Button)btnSender)
                {
                    DisableButton();
                    System.Drawing.Color colorActive = System.Drawing.Color.FromArgb(41, 86, 154);
                    currentButton = (Button)btnSender;
                    currentButton.BackColor = colorActive;
                    currentButton.ForeColor = System.Drawing.Color.White;
                    currentButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                }
            }
        }

        private void DisableButton()
        {
            if (currentButton != null)
            {
                currentButton.BackColor = System.Drawing.Color.FromArgb(128, 128, 255);
                currentButton.ForeColor = System.Drawing.Color.White;
                currentButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            }
        }

        private void OpenChildForm(Form childForm, object btnSender)
        {
            if (activeForm != null) activeForm.Close();
            ActivateButton(btnSender);

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            if (panelDashboard != null) panelDashboard.Visible = false;

            this.panelDesktop.Controls.Add(childForm);
            this.panelDesktop.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void Reset()
        {
            DisableButton();
            currentButton = null;
            if (panelDashboard != null) panelDashboard.Visible = true;
        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            if (activeForm != null) activeForm.Close();
            Reset();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            btnTrangChu_Click(sender, e);
        }

        private void btnMonHoc_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmMonHoc(), sender);
        }

        private void btnHocSinh_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
        }

        private void btnHocSinh_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new frmHocSinhPhuHuynh(), sender);
        }

        private void CanGiuaLabel(Label lbl, Panel parentPanel)
        {
            if (lbl != null && parentPanel != null)
            {
                lbl.AutoSize = false;
                lbl.Width = parentPanel.Width;
                lbl.Left = 0;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
            }
        }

        private void btnGiaoVien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmGiaoVien(), sender);
        }

        private void btnLop_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmLop(), sender);
        }

        private void label10_Click(object sender, EventArgs e) { }

        private void btnPhanCong_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmPhanCong(), sender);
        }

        private void btnNhapDiem_Click(object sender, EventArgs e)
        {
            frmNhapDiem frm = new frmNhapDiem(_taiKhoan);
            OpenChildForm(frm, sender);
        }

        private void btnHanhKiem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHanhKiem(), sender);
        }

        private void btnTongKet_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmKetQua(), sender);
        }

        private void btnTraCuu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmTraCuu(_taiKhoan), sender);
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmThongKe(), sender);
        }

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmTaiKhoan(), sender);
        }
    }
}