using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class RoundedPanel : Panel
{
    // Độ bo tròn (Radius)
    public int BorderRadius { get; set; } = 30;

    // Góc độ Gradient
    public float GradientAngle { get; set; } = 90F;

    // Màu Gradient
    public Color GradientTopColor { get; set; } = Color.DodgerBlue;
    public Color GradientBottomColor { get; set; } = Color.Violet; // Đổi màu để thấy rõ hiệu ứng

    public RoundedPanel()
    {
        // Quan trọng: Để nền trong suốt giúp 4 góc bo không bị lộ màu nền chữ nhật
        this.BackColor = Color.Transparent;

        // Giảm giật hình khi vẽ lại
        this.DoubleBuffered = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        // Tạo hình chữ nhật bo góc
        // Trừ đi 1 pixel (width - 1, height - 1) để viền không bị cắt mất khi vẽ
        RectangleF rect = new RectangleF(0, 0, this.Width, this.Height);

        using (GraphicsPath path = GetRoundPath(rect, BorderRadius))
        using (LinearGradientBrush brush = new LinearGradientBrush(rect, this.GradientTopColor, this.GradientBottomColor, this.GradientAngle))
        {
            // Bước 1: Vẽ nền Gradient
            e.Graphics.FillPath(brush, path);

            // Bước 2 (Tùy chọn): Nếu muốn click xuyên qua phần bo góc (không click vào góc vuông)
            // thì bỏ comment dòng dưới đây. Tuy nhiên nó sẽ làm viền hơi răng cưa một chút.
            // this.Region = new Region(path); 
        }
    }

    // Hàm toán học vẽ bo góc (đã sửa lỗi Radius/Diameter)
    private GraphicsPath GetRoundPath(RectangleF Rect, int radius)
    {
        // Đường kính góc bo = Bán kính * 2
        float diameter = radius * 2;
        Size size = new Size((int)diameter, (int)diameter);
        RectangleF arc = new RectangleF(Rect.Location, size);
        GraphicsPath path = new GraphicsPath();

        // Nếu radius = 0 thì trả về hình chữ nhật thường
        if (radius == 0)
        {
            path.AddRectangle(Rect);
            return path;
        }

        // Góc trên bên trái
        path.AddArc(arc, 180, 90);

        // Góc trên bên phải
        arc.X = Rect.Right - diameter;
        path.AddArc(arc, 270, 90);

        // Góc dưới bên phải
        arc.Y = Rect.Bottom - diameter;
        path.AddArc(arc, 0, 90);

        // Góc dưới bên trái
        arc.X = Rect.Left;
        path.AddArc(arc, 90, 90);

        path.CloseFigure();
        return path;
    }

    // Vẽ lại khi thay đổi kích thước
    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);
        this.Invalidate();
    }
}