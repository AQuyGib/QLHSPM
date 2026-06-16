using System;
using System.Data;
using System.Drawing; // Chú ý: Dùng System.Drawing
using System.Windows.Forms;
using BUS_QLHSC3;
using LiveCharts;
using LiveCharts.Wpf;

namespace GUI_QLHSC3
{
    public partial class frmThongKe : Form
    {
        private BUS_ThongKe bus = new BUS_ThongKe();

        public frmThongKe()
        {
            InitializeComponent();
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            txtNamHoc.Text = DateTime.Now.Year + "-" + (DateTime.Now.Year + 1);
            DinhDangLuoi();

            // Cấu hình Chart cơ bản
            pieChart1.LegendLocation = LegendLocation.Bottom;
            cartesianChart1.AxisX.Add(new Axis { Title = "Xếp loại", Labels = new string[] { } });
            cartesianChart1.AxisY.Add(new Axis { Title = "Số lượng", LabelFormatter = value => value.ToString("N0") });
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            string namHoc = txtNamHoc.Text.Trim();

            if (rdHocLuc.Checked)
            {
                // 1. Thống kê Học Lực (Pie Chart)
                DataTable dt = bus.LayTK_HocLuc(namHoc);

                // Hiển thị lưới số liệu
                dgvChiTiet.DataSource = dt;
                labelChartTitle.Text = "BIỂU ĐỒ TỈ LỆ HỌC LỰC - NĂM " + namHoc;

                // Vẽ biểu đồ tròn
                pieChart1.Visible = true;
                cartesianChart1.Visible = false;

                SeriesCollection series = new SeriesCollection();
                foreach (DataRow row in dt.Rows)
                {
                    string nhan = row["Nhan"].ToString();
                    int soLuong = Convert.ToInt32(row["SoLuong"]);

                    series.Add(new PieSeries
                    {
                        Title = nhan,
                        Values = new ChartValues<int> { soLuong },
                        DataLabels = true,
                        LabelPoint = chartPoint => string.Format("{0} ({1:P})", chartPoint.SeriesView.Title, chartPoint.Participation)
                    });
                }
                pieChart1.Series = series;
            }
            else
            {
                // 2. Thống kê Hạnh Kiểm (Column Chart)
                DataTable dt = bus.LayTK_HanhKiem(namHoc);

                // Hiển thị lưới số liệu
                dgvChiTiet.DataSource = dt;
                labelChartTitle.Text = "BIỂU ĐỒ PHÂN BỐ HẠNH KIỂM - NĂM " + namHoc;

                // Vẽ biểu đồ cột
                pieChart1.Visible = false;
                cartesianChart1.Visible = true;

                // Chuẩn bị trục X và Dữ liệu
                var labels = new System.Collections.Generic.List<string>();
                var values = new ChartValues<int>();

                foreach (DataRow row in dt.Rows)
                {
                    labels.Add(row["Nhan"].ToString());
                    values.Add(Convert.ToInt32(row["SoLuong"]));
                }

                // Cập nhật trục X
                cartesianChart1.AxisX[0].Labels = labels;

                // Cập nhật cột
                cartesianChart1.Series = new SeriesCollection
                {
                    new ColumnSeries
                    {
                        Title = "Số lượng",
                        Values = values,
                        DataLabels = true,
                        Fill = System.Windows.Media.Brushes.DodgerBlue
                    }
                };
            }
        }

        private void DinhDangLuoi()
        {
            dgvChiTiet.BackgroundColor = System.Drawing.Color.White;
            dgvChiTiet.BorderStyle = BorderStyle.None;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(41, 86, 154);
            dgvChiTiet.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvChiTiet.EnableHeadersVisualStyles = false;
        }
    }
}