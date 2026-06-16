using System;
using System.Windows.Forms;
using BUS_QLHSC3;

namespace GUI_QLHSC3
{
    public partial class frmQuenMatKhau : Form
    {
        // Khởi tạo lớp BUS để gọi xuống CSDL
        private BUS_TaiKhoan bus = new BUS_TaiKhoan();

        public frmQuenMatKhau()
        {
            InitializeComponent();
        }

        // Sự kiện khi bấm nút "Lấy lại mật khẩu"
        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string email = txtEmail.Text.Trim();

            // 1. Kiểm tra nhập liệu
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập và Email!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2. Gọi BUS kiểm tra và reset mật khẩu
                // Hàm ResetMatKhau trả về true nếu thông tin khớp và reset thành công
                if (bus.ResetMatKhau(user, email))
                {
                    MessageBox.Show("Xác thực thành công!\n\nMật khẩu của bạn đã được đặt lại là: 123456\nVui lòng đăng nhập và đổi mật khẩu mới ngay.",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); // Đóng form sau khi thành công
                }
                else
                {
                    MessageBox.Show("Thông tin không chính xác!\nTên đăng nhập hoặc Email không tồn tại trong hệ thống.",
                        "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện khi bấm nút "Thoát"
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}