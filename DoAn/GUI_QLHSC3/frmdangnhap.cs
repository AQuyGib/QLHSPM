using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS_QLHSC3;
using ET_QLHSC3;

namespace GUI_QLHSC3
{
    public partial class frmdangnhap : Form
    {
        BUS_TaiKhoan bus = new BUS_TaiKhoan();

        public frmdangnhap()
        {
            InitializeComponent();
        }

        // 1. SỰ KIỆN FORM LOAD
        private void frmdangnhap_Load(object sender, EventArgs e)
        {
            // Thiết lập ký tự ẩn mật khẩu là chấm tròn đen (nhìn đẹp hơn dấu *)
            txtMatKhau.PasswordChar = '●';
            rdhocsinh.Checked = true;

            // Gọi hàm căn giữa ngay khi mở form
            CanGiuaPanel();
        }

        // 2. SỰ KIỆN FORM RESIZE
        private void frmdangnhap_Resize(object sender, EventArgs e)
        {
            CanGiuaPanel();
        }

        // 3. HÀM TÍNH TOÁN VỊ TRÍ CĂN GIỮA
        private void CanGiuaPanel()
        {
            if (panel1 != null)
            {
                panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
                panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
            }
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string taikhoan = txtTaiKhoan.Text.Trim();
            string matkhau = txtMatKhau.Text.Trim();
            string vaitro = "";

            if (string.IsNullOrEmpty(taikhoan))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTaiKhoan.Focus();
                return;
            }
            if (string.IsNullOrEmpty(matkhau))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return;
            }

            if (rdadmin.Checked) vaitro = "QuanTri";
            else if (rdgiaovien.Checked) vaitro = "GiaoVien";
            else if (rdhocsinh.Checked) vaitro = "HocSinh";
            else
            {
                MessageBox.Show("Vui lòng chọn vai trò đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ET_TaiKhoan et = new ET_TaiKhoan(taikhoan, matkhau, vaitro);

            if (bus.CheckLogin(et) == true)
            {
                // Thông báo ngắn gọn hơn để trải nghiệm mượt hơn
                MessageBox.Show("Đăng nhập thành công!", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);

                trangchu f = new trangchu(vaitro, taikhoan);
                this.Hide();
                f.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMatKhau.Clear();
                txtMatKhau.Focus();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            // Nút X nhỏ góc trên cùng
            DialogResult dr = MessageBox.Show("Bạn có muốn thoát chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHienMatKhau.Checked)
                txtMatKhau.PasswordChar = '\0';
            else
                txtMatKhau.PasswordChar = '●'; // Dùng chấm tròn thay vì dấu *
        }

        private void llbquen_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Mở form Quên mật khẩu dưới dạng Dialog (cửa sổ con)
            frmQuenMatKhau f = new frmQuenMatKhau();
            f.ShowDialog();
        }
    }
}