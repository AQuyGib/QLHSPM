namespace GUI_QLHSC3
{
    partial class frmHanhKiem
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
            this.rtbNhanXet = new System.Windows.Forms.RichTextBox();
            this.cbXepLoai = new System.Windows.Forms.ComboBox();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.txtMaHS = new System.Windows.Forms.TextBox();
            this.labelNhanXet = new System.Windows.Forms.Label();
            this.labelXepLoai = new System.Windows.Forms.Label();
            this.labelHoTen = new System.Windows.Forms.Label();
            this.labelMaHS = new System.Windows.Forms.Label();
            this.gbLoc = new System.Windows.Forms.GroupBox();
            this.cbHocKy = new System.Windows.Forms.ComboBox();
            this.cbLop = new System.Windows.Forms.ComboBox();
            this.txtNamHoc = new System.Windows.Forms.TextBox();
            this.labelNamHoc = new System.Windows.Forms.Label();
            this.labelHocKy = new System.Windows.Forms.Label();
            this.labelLop = new System.Windows.Forms.Label();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnReSet = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.panelCenter = new System.Windows.Forms.Panel();
            this.dgvHanhKiem = new System.Windows.Forms.DataGridView();
            this.panelTop.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.gbLoc.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.panelCenter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHanhKiem)).BeginInit();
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
            this.labelTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(86)))), ((int)(((byte)(154)))));
            this.labelTitle.Location = new System.Drawing.Point(850, 9);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(294, 37);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "XẾP LOẠI HẠNH KIỂM";
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.White;
            this.panelLeft.Controls.Add(this.rtbNhanXet);
            this.panelLeft.Controls.Add(this.cbXepLoai);
            this.panelLeft.Controls.Add(this.txtHoTen);
            this.panelLeft.Controls.Add(this.txtMaHS);
            this.panelLeft.Controls.Add(this.labelNhanXet);
            this.panelLeft.Controls.Add(this.labelXepLoai);
            this.panelLeft.Controls.Add(this.labelHoTen);
            this.panelLeft.Controls.Add(this.labelMaHS);
            this.panelLeft.Controls.Add(this.gbLoc);
            this.panelLeft.Controls.Add(this.panelButtons);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 60);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(460, 693);
            this.panelLeft.TabIndex = 1;
            // 
            // rtbNhanXet
            // 
            this.rtbNhanXet.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.rtbNhanXet.Location = new System.Drawing.Point(23, 440);
            this.rtbNhanXet.Name = "rtbNhanXet";
            this.rtbNhanXet.Size = new System.Drawing.Size(417, 96);
            this.rtbNhanXet.TabIndex = 8;
            this.rtbNhanXet.Text = "";
            // 
            // cbXepLoai
            // 
            this.cbXepLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbXepLoai.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.cbXepLoai.FormattingEnabled = true;
            this.cbXepLoai.Location = new System.Drawing.Point(145, 360);
            this.cbXepLoai.Name = "cbXepLoai";
            this.cbXepLoai.Size = new System.Drawing.Size(295, 39);
            this.cbXepLoai.TabIndex = 7;
            // 
            // txtHoTen
            // 
            this.txtHoTen.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtHoTen.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.txtHoTen.Location = new System.Drawing.Point(145, 305);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.ReadOnly = true;
            this.txtHoTen.Size = new System.Drawing.Size(295, 39);
            this.txtHoTen.TabIndex = 6;
            // 
            // txtMaHS
            // 
            this.txtMaHS.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtMaHS.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.txtMaHS.Location = new System.Drawing.Point(145, 250);
            this.txtMaHS.Name = "txtMaHS";
            this.txtMaHS.ReadOnly = true;
            this.txtMaHS.Size = new System.Drawing.Size(295, 39);
            this.txtMaHS.TabIndex = 5;
            // 
            // labelNhanXet
            // 
            this.labelNhanXet.AutoSize = true;
            this.labelNhanXet.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.labelNhanXet.Location = new System.Drawing.Point(19, 409);
            this.labelNhanXet.Name = "labelNhanXet";
            this.labelNhanXet.Size = new System.Drawing.Size(96, 28);
            this.labelNhanXet.TabIndex = 4;
            this.labelNhanXet.Text = "Nhận xét:";
            // 
            // labelXepLoai
            // 
            this.labelXepLoai.AutoSize = true;
            this.labelXepLoai.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.labelXepLoai.Location = new System.Drawing.Point(19, 365);
            this.labelXepLoai.Name = "labelXepLoai";
            this.labelXepLoai.Size = new System.Drawing.Size(88, 28);
            this.labelXepLoai.TabIndex = 4;
            this.labelXepLoai.Text = "Xếp loại:";
            // 
            // labelHoTen
            // 
            this.labelHoTen.AutoSize = true;
            this.labelHoTen.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.labelHoTen.Location = new System.Drawing.Point(19, 310);
            this.labelHoTen.Name = "labelHoTen";
            this.labelHoTen.Size = new System.Drawing.Size(100, 28);
            this.labelHoTen.TabIndex = 4;
            this.labelHoTen.Text = "Họ và tên:";
            // 
            // labelMaHS
            // 
            this.labelMaHS.AutoSize = true;
            this.labelMaHS.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.labelMaHS.Location = new System.Drawing.Point(19, 255);
            this.labelMaHS.Name = "labelMaHS";
            this.labelMaHS.Size = new System.Drawing.Size(73, 28);
            this.labelMaHS.TabIndex = 4;
            this.labelMaHS.Text = "Mã HS:";
            // 
            // gbLoc
            // 
            this.gbLoc.Controls.Add(this.cbHocKy);
            this.gbLoc.Controls.Add(this.cbLop);
            this.gbLoc.Controls.Add(this.txtNamHoc);
            this.gbLoc.Controls.Add(this.labelNamHoc);
            this.gbLoc.Controls.Add(this.labelHocKy);
            this.gbLoc.Controls.Add(this.labelLop);
            this.gbLoc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbLoc.Location = new System.Drawing.Point(12, 16);
            this.gbLoc.Name = "gbLoc";
            this.gbLoc.Size = new System.Drawing.Size(428, 210);
            this.gbLoc.TabIndex = 3;
            this.gbLoc.TabStop = false;
            this.gbLoc.Text = "THÔNG TIN LỚP HỌC";
            // 
            // cbHocKy
            // 
            this.cbHocKy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbHocKy.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.cbHocKy.FormattingEnabled = true;
            this.cbHocKy.Location = new System.Drawing.Point(133, 90);
            this.cbHocKy.Name = "cbHocKy";
            this.cbHocKy.Size = new System.Drawing.Size(276, 38);
            this.cbHocKy.TabIndex = 2;
            // 
            // cbLop
            // 
            this.cbLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbLop.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.cbLop.FormattingEnabled = true;
            this.cbLop.Location = new System.Drawing.Point(133, 40);
            this.cbLop.Name = "cbLop";
            this.cbLop.Size = new System.Drawing.Size(276, 38);
            this.cbLop.TabIndex = 1;
            // 
            // txtNamHoc
            // 
            this.txtNamHoc.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.txtNamHoc.Location = new System.Drawing.Point(133, 140);
            this.txtNamHoc.Name = "txtNamHoc";
            this.txtNamHoc.Size = new System.Drawing.Size(276, 36);
            this.txtNamHoc.TabIndex = 3;
            // 
            // labelNamHoc
            // 
            this.labelNamHoc.AutoSize = true;
            this.labelNamHoc.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.labelNamHoc.Location = new System.Drawing.Point(15, 143);
            this.labelNamHoc.Name = "labelNamHoc";
            this.labelNamHoc.Size = new System.Drawing.Size(95, 28);
            this.labelNamHoc.TabIndex = 0;
            this.labelNamHoc.Text = "Năm học:";
            // 
            // labelHocKy
            // 
            this.labelHocKy.AutoSize = true;
            this.labelHocKy.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.labelHocKy.Location = new System.Drawing.Point(15, 93);
            this.labelHocKy.Name = "labelHocKy";
            this.labelHocKy.Size = new System.Drawing.Size(76, 28);
            this.labelHocKy.TabIndex = 0;
            this.labelHocKy.Text = "Học kỳ:";
            // 
            // labelLop
            // 
            this.labelLop.AutoSize = true;
            this.labelLop.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.labelLop.Location = new System.Drawing.Point(15, 43);
            this.labelLop.Name = "labelLop";
            this.labelLop.Size = new System.Drawing.Size(86, 28);
            this.labelLop.TabIndex = 0;
            this.labelLop.Text = "Lớp học:";
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnReSet);
            this.panelButtons.Controls.Add(this.btnXoa);
            this.panelButtons.Controls.Add(this.btnSua);
            this.panelButtons.Controls.Add(this.btnThem);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(0, 593);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(460, 100);
            this.panelButtons.TabIndex = 2;
            // 
            // btnReSet
            // 
            this.btnReSet.BackColor = System.Drawing.Color.Gray;
            this.btnReSet.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnReSet.FlatAppearance.BorderSize = 0;
            this.btnReSet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReSet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReSet.ForeColor = System.Drawing.Color.White;
            this.btnReSet.Location = new System.Drawing.Point(345, 0);
            this.btnReSet.Name = "btnReSet";
            this.btnReSet.Size = new System.Drawing.Size(115, 100);
            this.btnReSet.TabIndex = 3;
            this.btnReSet.Text = "Làm mới";
            this.btnReSet.UseVisualStyleBackColor = false;
            this.btnReSet.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.IndianRed;
            this.btnXoa.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnXoa.FlatAppearance.BorderSize = 0;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.Location = new System.Drawing.Point(230, 0);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(115, 100);
            this.btnXoa.TabIndex = 2;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.Orange;
            this.btnSua.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnSua.FlatAppearance.BorderSize = 0;
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.Location = new System.Drawing.Point(115, 0);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(115, 100);
            this.btnSua.TabIndex = 1;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.SeaGreen;
            this.btnThem.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(0, 0);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(115, 100);
            this.btnThem.TabIndex = 0;
            this.btnThem.Text = "Cập nhật";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // panelCenter
            // 
            this.panelCenter.Controls.Add(this.dgvHanhKiem);
            this.panelCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCenter.Location = new System.Drawing.Point(460, 60);
            this.panelCenter.Name = "panelCenter";
            this.panelCenter.Size = new System.Drawing.Size(740, 693);
            this.panelCenter.TabIndex = 2;
            // 
            // dgvHanhKiem
            // 
            this.dgvHanhKiem.BackgroundColor = System.Drawing.Color.White;
            this.dgvHanhKiem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHanhKiem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHanhKiem.Location = new System.Drawing.Point(0, 0);
            this.dgvHanhKiem.Name = "dgvHanhKiem";
            this.dgvHanhKiem.RowHeadersWidth = 51;
            this.dgvHanhKiem.RowTemplate.Height = 24;
            this.dgvHanhKiem.Size = new System.Drawing.Size(740, 693);
            this.dgvHanhKiem.TabIndex = 0;
            this.dgvHanhKiem.Click += new System.EventHandler(this.dgvHanhKiem_Click);
            // 
            // frmHanhKiem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 753);
            this.Controls.Add(this.panelCenter);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelTop);
            this.Name = "frmHanhKiem";
            this.Text = "Quản Lý Hạnh Kiểm";
            this.Load += new System.EventHandler(this.frmHanhKiem_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            this.gbLoc.ResumeLayout(false);
            this.gbLoc.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.panelCenter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHanhKiem)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelCenter;
        private System.Windows.Forms.DataGridView dgvHanhKiem;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnReSet;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.GroupBox gbLoc;
        private System.Windows.Forms.ComboBox cbHocKy;
        private System.Windows.Forms.ComboBox cbLop;
        private System.Windows.Forms.TextBox txtNamHoc;
        private System.Windows.Forms.Label labelNamHoc;
        private System.Windows.Forms.Label labelHocKy;
        private System.Windows.Forms.Label labelLop;
        private System.Windows.Forms.RichTextBox rtbNhanXet;
        private System.Windows.Forms.ComboBox cbXepLoai;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.TextBox txtMaHS;
        private System.Windows.Forms.Label labelNhanXet;
        private System.Windows.Forms.Label labelXepLoai;
        private System.Windows.Forms.Label labelHoTen;
        private System.Windows.Forms.Label labelMaHS;
    }
}