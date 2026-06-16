namespace GUI_QLHSC3
{
    partial class frmNhapDiem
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
            this.panelLeft = new System.Windows.Forms.Panel();
            this.panelButton = new System.Windows.Forms.Panel();
            this.btnInbangdiem = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnXem = new System.Windows.Forms.Button();
            this.txtNamHoc = new System.Windows.Forms.TextBox();
            this.cbHocKy = new System.Windows.Forms.ComboBox();
            this.cbMonHoc = new System.Windows.Forms.ComboBox();
            this.cbLop = new System.Windows.Forms.ComboBox();
            this.labelNamHoc = new System.Windows.Forms.Label();
            this.labelHocKy = new System.Windows.Forms.Label();
            this.labelMonHoc = new System.Windows.Forms.Label();
            this.labelLop = new System.Windows.Forms.Label();
            this.labelTitleLeft = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelHeader = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.dgvNhapDiem = new System.Windows.Forms.DataGridView();
            this.panelLeft.SuspendLayout();
            this.panelButton.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhapDiem)).BeginInit();
            this.SuspendLayout();
            // 
            // panelLeft
            // 
            this.panelLeft.BackColor = System.Drawing.Color.White;
            this.panelLeft.Controls.Add(this.panelButton);
            this.panelLeft.Controls.Add(this.txtNamHoc);
            this.panelLeft.Controls.Add(this.cbHocKy);
            this.panelLeft.Controls.Add(this.cbMonHoc);
            this.panelLeft.Controls.Add(this.cbLop);
            this.panelLeft.Controls.Add(this.labelNamHoc);
            this.panelLeft.Controls.Add(this.labelHocKy);
            this.panelLeft.Controls.Add(this.labelMonHoc);
            this.panelLeft.Controls.Add(this.labelLop);
            this.panelLeft.Controls.Add(this.labelTitleLeft);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 60);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(400, 700);
            this.panelLeft.TabIndex = 0;
            // 
            // panelButton
            // 
            this.panelButton.Controls.Add(this.btnInbangdiem);
            this.panelButton.Controls.Add(this.btnThoat);
            this.panelButton.Controls.Add(this.btnLuu);
            this.panelButton.Controls.Add(this.btnXem);
            this.panelButton.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButton.Location = new System.Drawing.Point(0, 523);
            this.panelButton.Name = "panelButton";
            this.panelButton.Size = new System.Drawing.Size(400, 177);
            this.panelButton.TabIndex = 9;
            // 
            // btnInbangdiem
            // 
            this.btnInbangdiem.BackColor = System.Drawing.Color.Gray;
            this.btnInbangdiem.FlatAppearance.BorderSize = 0;
            this.btnInbangdiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInbangdiem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnInbangdiem.ForeColor = System.Drawing.Color.White;
            this.btnInbangdiem.Location = new System.Drawing.Point(20, 122);
            this.btnInbangdiem.Name = "btnInbangdiem";
            this.btnInbangdiem.Size = new System.Drawing.Size(350, 50);
            this.btnInbangdiem.TabIndex = 11;
            this.btnInbangdiem.Text = "In Bảng Điểm";
            this.btnInbangdiem.UseVisualStyleBackColor = false;
            this.btnInbangdiem.Click += new System.EventHandler(this.btnInbangdiem_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.BackColor = System.Drawing.Color.Crimson;
            this.btnThoat.FlatAppearance.BorderSize = 0;
            this.btnThoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThoat.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnThoat.ForeColor = System.Drawing.Color.White;
            this.btnThoat.Location = new System.Drawing.Point(205, 66);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(165, 50);
            this.btnThoat.TabIndex = 2;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(20, 66);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(165, 50);
            this.btnLuu.TabIndex = 1;
            this.btnLuu.Text = "Lưu Điểm";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnXem
            // 
            this.btnXem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(86)))), ((int)(((byte)(154)))));
            this.btnXem.FlatAppearance.BorderSize = 0;
            this.btnXem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnXem.ForeColor = System.Drawing.Color.White;
            this.btnXem.Location = new System.Drawing.Point(20, 10);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(350, 50);
            this.btnXem.TabIndex = 0;
            this.btnXem.Text = "Xem Bảng Điểm";
            this.btnXem.UseVisualStyleBackColor = false;
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click);
            // 
            // txtNamHoc
            // 
            this.txtNamHoc.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.txtNamHoc.Location = new System.Drawing.Point(20, 385);
            this.txtNamHoc.Name = "txtNamHoc";
            this.txtNamHoc.Size = new System.Drawing.Size(350, 39);
            this.txtNamHoc.TabIndex = 8;
            // 
            // cbHocKy
            // 
            this.cbHocKy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbHocKy.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.cbHocKy.FormattingEnabled = true;
            this.cbHocKy.Items.AddRange(new object[] {
            "1",
            "2"});
            this.cbHocKy.Location = new System.Drawing.Point(20, 295);
            this.cbHocKy.Name = "cbHocKy";
            this.cbHocKy.Size = new System.Drawing.Size(350, 39);
            this.cbHocKy.TabIndex = 6;
            // 
            // cbMonHoc
            // 
            this.cbMonHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbMonHoc.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.cbMonHoc.FormattingEnabled = true;
            this.cbMonHoc.Location = new System.Drawing.Point(20, 205);
            this.cbMonHoc.Name = "cbMonHoc";
            this.cbMonHoc.Size = new System.Drawing.Size(350, 39);
            this.cbMonHoc.TabIndex = 4;
            // 
            // cbLop
            // 
            this.cbLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbLop.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.cbLop.FormattingEnabled = true;
            this.cbLop.Location = new System.Drawing.Point(20, 115);
            this.cbLop.Name = "cbLop";
            this.cbLop.Size = new System.Drawing.Size(350, 39);
            this.cbLop.TabIndex = 2;
            // 
            // labelNamHoc
            // 
            this.labelNamHoc.AutoSize = true;
            this.labelNamHoc.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.labelNamHoc.Location = new System.Drawing.Point(20, 350);
            this.labelNamHoc.Name = "labelNamHoc";
            this.labelNamHoc.Size = new System.Drawing.Size(119, 32);
            this.labelNamHoc.TabIndex = 7;
            this.labelNamHoc.Text = "Năm Học:";
            // 
            // labelHocKy
            // 
            this.labelHocKy.AutoSize = true;
            this.labelHocKy.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.labelHocKy.Location = new System.Drawing.Point(20, 260);
            this.labelHocKy.Name = "labelHocKy";
            this.labelHocKy.Size = new System.Drawing.Size(93, 32);
            this.labelHocKy.TabIndex = 5;
            this.labelHocKy.Text = "Học Kỳ:";
            // 
            // labelMonHoc
            // 
            this.labelMonHoc.AutoSize = true;
            this.labelMonHoc.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.labelMonHoc.Location = new System.Drawing.Point(20, 170);
            this.labelMonHoc.Name = "labelMonHoc";
            this.labelMonHoc.Size = new System.Drawing.Size(118, 32);
            this.labelMonHoc.TabIndex = 3;
            this.labelMonHoc.Text = "Môn Học:";
            // 
            // labelLop
            // 
            this.labelLop.AutoSize = true;
            this.labelLop.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.labelLop.Location = new System.Drawing.Point(20, 80);
            this.labelLop.Name = "labelLop";
            this.labelLop.Size = new System.Drawing.Size(58, 32);
            this.labelLop.TabIndex = 1;
            this.labelLop.Text = "Lớp:";
            // 
            // labelTitleLeft
            // 
            this.labelTitleLeft.AutoSize = true;
            this.labelTitleLeft.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitleLeft.Location = new System.Drawing.Point(100, 20);
            this.labelTitleLeft.Name = "labelTitleLeft";
            this.labelTitleLeft.Size = new System.Drawing.Size(214, 37);
            this.labelTitleLeft.TabIndex = 0;
            this.labelTitleLeft.Text = "THÔNG TIN LỌC";
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.SystemColors.Control;
            this.panelHeader.Controls.Add(this.labelHeader);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1200, 60);
            this.panelHeader.TabIndex = 1;
            // 
            // labelHeader
            // 
            this.labelHeader.AutoSize = true;
            this.labelHeader.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.labelHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(86)))), ((int)(((byte)(154)))));
            this.labelHeader.Location = new System.Drawing.Point(500, 9);
            this.labelHeader.Name = "labelHeader";
            this.labelHeader.Size = new System.Drawing.Size(317, 46);
            this.labelHeader.TabIndex = 0;
            this.labelHeader.Text = "QUẢN LÝ ĐIỂM SỐ";
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.dgvNhapDiem);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(400, 60);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(800, 700);
            this.panelMain.TabIndex = 2;
            // 
            // dgvNhapDiem
            // 
            this.dgvNhapDiem.BackgroundColor = System.Drawing.Color.White;
            this.dgvNhapDiem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNhapDiem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNhapDiem.Location = new System.Drawing.Point(0, 0);
            this.dgvNhapDiem.Name = "dgvNhapDiem";
            this.dgvNhapDiem.RowHeadersWidth = 51;
            this.dgvNhapDiem.RowTemplate.Height = 24;
            this.dgvNhapDiem.Size = new System.Drawing.Size(800, 700);
            this.dgvNhapDiem.TabIndex = 0;
            // 
            // frmNhapDiem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 760);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelHeader);
            this.Name = "frmNhapDiem";
            this.Text = "Nhập Điểm Chi Tiết";
            this.Load += new System.EventHandler(this.frmNhapDiem_Load);
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            this.panelButton.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhapDiem)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion`

        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.DataGridView dgvNhapDiem;
        private System.Windows.Forms.Label labelTitleLeft;
        private System.Windows.Forms.Label labelHeader;
        private System.Windows.Forms.Label labelLop;
        private System.Windows.Forms.ComboBox cbLop;
        private System.Windows.Forms.Label labelMonHoc;
        private System.Windows.Forms.ComboBox cbMonHoc;
        private System.Windows.Forms.Label labelHocKy;
        private System.Windows.Forms.ComboBox cbHocKy;
        private System.Windows.Forms.Label labelNamHoc;
        private System.Windows.Forms.TextBox txtNamHoc;
        private System.Windows.Forms.Panel panelButton;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnInbangdiem;
    }
}