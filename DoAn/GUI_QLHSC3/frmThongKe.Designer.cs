namespace GUI_QLHSC3
{
    partial class frmThongKe
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.gbLoc = new System.Windows.Forms.GroupBox();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.rdHanhKiem = new System.Windows.Forms.RadioButton();
            this.rdHocLuc = new System.Windows.Forms.RadioButton();
            this.txtNamHoc = new System.Windows.Forms.TextBox();
            this.labelNamHoc = new System.Windows.Forms.Label();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.panelChart = new System.Windows.Forms.Panel();
            this.pieChart1 = new LiveCharts.WinForms.PieChart();
            this.cartesianChart1 = new LiveCharts.WinForms.CartesianChart();
            this.labelChartTitle = new System.Windows.Forms.Label();
            this.panelTop.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.gbLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.panelChart.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.labelTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1200, 60);
            this.panelTop.TabIndex = 0;
            // 
            // labelTitle
            // 
            this.labelTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(86)))), ((int)(((byte)(154)))));
            this.labelTitle.Location = new System.Drawing.Point(0, 0);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(1200, 60);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "BÁO CÁO & THỐNG KÊ";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.White;
            this.panelLeft.Controls.Add(this.dgvChiTiet);
            this.panelLeft.Controls.Add(this.gbLoc);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 60);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(400, 693);
            this.panelLeft.TabIndex = 1;
            // 
            // gbLoc
            // 
            this.gbLoc.Controls.Add(this.btnThongKe);
            this.gbLoc.Controls.Add(this.rdHanhKiem);
            this.gbLoc.Controls.Add(this.rdHocLuc);
            this.gbLoc.Controls.Add(this.txtNamHoc);
            this.gbLoc.Controls.Add(this.labelNamHoc);
            this.gbLoc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbLoc.Location = new System.Drawing.Point(12, 16);
            this.gbLoc.Name = "gbLoc";
            this.gbLoc.Size = new System.Drawing.Size(370, 220);
            this.gbLoc.TabIndex = 0;
            this.gbLoc.TabStop = false;
            this.gbLoc.Text = "Tùy chọn thống kê";
            // 
            // btnThongKe
            // 
            this.btnThongKe.BackColor = System.Drawing.Color.SeaGreen;
            this.btnThongKe.FlatAppearance.BorderSize = 0;
            this.btnThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongKe.ForeColor = System.Drawing.Color.White;
            this.btnThongKe.Location = new System.Drawing.Point(20, 150);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(330, 50);
            this.btnThongKe.TabIndex = 4;
            this.btnThongKe.Text = "Xem Biểu Đồ";
            this.btnThongKe.UseVisualStyleBackColor = false;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // rdHanhKiem
            // 
            this.rdHanhKiem.AutoSize = true;
            this.rdHanhKiem.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.rdHanhKiem.Location = new System.Drawing.Point(20, 105);
            this.rdHanhKiem.Name = "rdHanhKiem";
            this.rdHanhKiem.Size = new System.Drawing.Size(201, 29);
            this.rdHanhKiem.TabIndex = 3;
            this.rdHanhKiem.Text = "Thống kê Hạnh Kiểm";
            this.rdHanhKiem.UseVisualStyleBackColor = true;
            // 
            // rdHocLuc
            // 
            this.rdHocLuc.AutoSize = true;
            this.rdHocLuc.Checked = true;
            this.rdHocLuc.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.rdHocLuc.Location = new System.Drawing.Point(20, 70);
            this.rdHocLuc.Name = "rdHocLuc";
            this.rdHocLuc.Size = new System.Drawing.Size(176, 29);
            this.rdHocLuc.TabIndex = 2;
            this.rdHocLuc.TabStop = true;
            this.rdHocLuc.Text = "Thống kê Học Lực";
            this.rdHocLuc.UseVisualStyleBackColor = true;
            // 
            // txtNamHoc
            // 
            this.txtNamHoc.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtNamHoc.Location = new System.Drawing.Point(120, 30);
            this.txtNamHoc.Name = "txtNamHoc";
            this.txtNamHoc.Size = new System.Drawing.Size(230, 32);
            this.txtNamHoc.TabIndex = 1;
            // 
            // labelNamHoc
            // 
            this.labelNamHoc.AutoSize = true;
            this.labelNamHoc.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.labelNamHoc.Location = new System.Drawing.Point(15, 33);
            this.labelNamHoc.Name = "labelNamHoc";
            this.labelNamHoc.Size = new System.Drawing.Size(92, 25);
            this.labelNamHoc.TabIndex = 0;
            this.labelNamHoc.Text = "Năm học:";
            // 
            // dgvChiTiet
            // 
            this.dgvChiTiet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiTiet.Location = new System.Drawing.Point(12, 250);
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.RowHeadersWidth = 51;
            this.dgvChiTiet.RowTemplate.Height = 24;
            this.dgvChiTiet.Size = new System.Drawing.Size(370, 431);
            this.dgvChiTiet.TabIndex = 1;
            // 
            // panelChart
            // 
            this.panelChart.BackColor = System.Drawing.Color.White;
            this.panelChart.Controls.Add(this.labelChartTitle);
            this.panelChart.Controls.Add(this.pieChart1);
            this.panelChart.Controls.Add(this.cartesianChart1);
            this.panelChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelChart.Location = new System.Drawing.Point(400, 60);
            this.panelChart.Name = "panelChart";
            this.panelChart.Padding = new System.Windows.Forms.Padding(20);
            this.panelChart.Size = new System.Drawing.Size(800, 693);
            this.panelChart.TabIndex = 2;
            // 
            // pieChart1
            // 
            this.pieChart1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pieChart1.Location = new System.Drawing.Point(20, 20);
            this.pieChart1.Name = "pieChart1";
            this.pieChart1.Size = new System.Drawing.Size(760, 653);
            this.pieChart1.TabIndex = 0;
            this.pieChart1.Text = "pieChart1";
            // 
            // cartesianChart1
            // 
            this.cartesianChart1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cartesianChart1.Location = new System.Drawing.Point(20, 20);
            this.cartesianChart1.Name = "cartesianChart1";
            this.cartesianChart1.Size = new System.Drawing.Size(760, 653);
            this.cartesianChart1.TabIndex = 1;
            this.cartesianChart1.Text = "cartesianChart1";
            this.cartesianChart1.Visible = false;
            // 
            // labelChartTitle
            // 
            this.labelChartTitle.AutoSize = true;
            this.labelChartTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.labelChartTitle.Location = new System.Drawing.Point(20, 10);
            this.labelChartTitle.Name = "labelChartTitle";
            this.labelChartTitle.Size = new System.Drawing.Size(0, 32);
            this.labelChartTitle.TabIndex = 2;
            // 
            // frmThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 753);
            this.Controls.Add(this.panelChart);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelTop);
            this.Name = "frmThongKe";
            this.Text = "Thống Kê Báo Cáo";
            this.Load += new System.EventHandler(this.frmThongKe_Load);
            this.panelTop.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            this.gbLoc.ResumeLayout(false);
            this.gbLoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.panelChart.ResumeLayout(false);
            this.panelChart.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.GroupBox gbLoc;
        private System.Windows.Forms.RadioButton rdHanhKiem;
        private System.Windows.Forms.RadioButton rdHocLuc;
        private System.Windows.Forms.TextBox txtNamHoc;
        private System.Windows.Forms.Label labelNamHoc;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.Panel panelChart;
        private LiveCharts.WinForms.PieChart pieChart1;
        private LiveCharts.WinForms.CartesianChart cartesianChart1;
        private System.Windows.Forms.Label labelChartTitle;
    }
}