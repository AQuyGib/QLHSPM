    namespace GUI_QLHSC3
    {
        partial class frmPhanCong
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
                this.dgvPhanCong = new System.Windows.Forms.DataGridView();
                this.panel1 = new System.Windows.Forms.Panel();
                this.panel3 = new System.Windows.Forms.Panel();
                this.btnReSet = new System.Windows.Forms.Button();
                this.btnXoa = new System.Windows.Forms.Button();
                this.btnThem = new System.Windows.Forms.Button();
                this.txtNamHoc = new System.Windows.Forms.TextBox();
                this.cbLop = new System.Windows.Forms.ComboBox();
                this.cbMonHoc = new System.Windows.Forms.ComboBox();
                this.cbGiaoVien = new System.Windows.Forms.ComboBox();
                this.label7 = new System.Windows.Forms.Label();
                this.label6 = new System.Windows.Forms.Label();
                this.label4 = new System.Windows.Forms.Label();
                this.label3 = new System.Windows.Forms.Label();
                this.label2 = new System.Windows.Forms.Label();
                this.panel4 = new System.Windows.Forms.Panel();
                this.btnTimKiem = new System.Windows.Forms.Button();
                this.txtTimKiem = new System.Windows.Forms.TextBox();
                this.panel2 = new System.Windows.Forms.Panel();
                this.label1 = new System.Windows.Forms.Label();
                this.panel5 = new System.Windows.Forms.Panel();
                ((System.ComponentModel.ISupportInitialize)(this.dgvPhanCong)).BeginInit();
                this.panel1.SuspendLayout();
                this.panel3.SuspendLayout();
                this.panel4.SuspendLayout();
                this.panel2.SuspendLayout();
                this.panel5.SuspendLayout();
                this.SuspendLayout();
                // 
                // dgvPhanCong
                // 
                this.dgvPhanCong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                this.dgvPhanCong.Dock = System.Windows.Forms.DockStyle.Fill;
                this.dgvPhanCong.Location = new System.Drawing.Point(0, 72);
                this.dgvPhanCong.Name = "dgvPhanCong";
                this.dgvPhanCong.RowHeadersWidth = 51;
                this.dgvPhanCong.Size = new System.Drawing.Size(812, 568);
                this.dgvPhanCong.TabIndex = 2;
                this.dgvPhanCong.Click += new System.EventHandler(this.dgvPhanCong_Click);
                // 
                // panel1
                // 
                this.panel1.BackColor = System.Drawing.Color.White;
                this.panel1.Controls.Add(this.panel3);
                this.panel1.Controls.Add(this.txtNamHoc);
                this.panel1.Controls.Add(this.cbLop);
                this.panel1.Controls.Add(this.cbMonHoc);
                this.panel1.Controls.Add(this.cbGiaoVien);
                this.panel1.Controls.Add(this.label7);
                this.panel1.Controls.Add(this.label6);
                this.panel1.Controls.Add(this.label4);
                this.panel1.Controls.Add(this.label3);
                this.panel1.Controls.Add(this.label2);
                this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
                this.panel1.Location = new System.Drawing.Point(0, 60);
                this.panel1.Name = "panel1";
                this.panel1.Size = new System.Drawing.Size(388, 640);
                this.panel1.TabIndex = 3;
                // 
                // panel3
                // 
                this.panel3.Controls.Add(this.btnReSet);
                this.panel3.Controls.Add(this.btnXoa);
                this.panel3.Controls.Add(this.btnThem);
                this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
                this.panel3.Location = new System.Drawing.Point(0, 540);
                this.panel3.Name = "panel3";
                this.panel3.Size = new System.Drawing.Size(388, 100);
                this.panel3.TabIndex = 14;
                // 
                // btnReSet
                // 
                this.btnReSet.BackColor = System.Drawing.Color.Gray;
                this.btnReSet.Dock = System.Windows.Forms.DockStyle.Left;
                this.btnReSet.FlatAppearance.BorderSize = 0;
                this.btnReSet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.btnReSet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.btnReSet.ForeColor = System.Drawing.Color.White;
                this.btnReSet.Image = global::GUI_QLHSC3.Properties.Resources.icons8_reset_24;
                this.btnReSet.Location = new System.Drawing.Point(258, 0);
                this.btnReSet.Name = "btnReSet";
                this.btnReSet.Size = new System.Drawing.Size(129, 100);
                this.btnReSet.TabIndex = 4;
                this.btnReSet.Text = "Làm Mới";
                this.btnReSet.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
                this.btnReSet.UseVisualStyleBackColor = false;
                this.btnReSet.Click += new System.EventHandler(this.btnLamMoi_Click);
                // 
                // btnXoa
                // 
                this.btnXoa.BackColor = System.Drawing.Color.Crimson;
                this.btnXoa.Dock = System.Windows.Forms.DockStyle.Left;
                this.btnXoa.FlatAppearance.BorderSize = 0;
                this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.btnXoa.ForeColor = System.Drawing.Color.White;
                this.btnXoa.Image = global::GUI_QLHSC3.Properties.Resources.icons8_x_24;
                this.btnXoa.Location = new System.Drawing.Point(129, 0);
                this.btnXoa.Name = "btnXoa";
                this.btnXoa.Size = new System.Drawing.Size(129, 100);
                this.btnXoa.TabIndex = 4;
                this.btnXoa.Text = "Hủy Phân Công";
                this.btnXoa.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
                this.btnXoa.UseVisualStyleBackColor = false;
                this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
                // 
                // btnThem
                // 
                this.btnThem.BackColor = System.Drawing.Color.MediumSeaGreen;
                this.btnThem.Dock = System.Windows.Forms.DockStyle.Left;
                this.btnThem.FlatAppearance.BorderSize = 0;
                this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                this.btnThem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.btnThem.ForeColor = System.Drawing.Color.White;
                this.btnThem.Image = global::GUI_QLHSC3.Properties.Resources.icons8_add_24;
                this.btnThem.Location = new System.Drawing.Point(0, 0);
                this.btnThem.Name = "btnThem";
                this.btnThem.Size = new System.Drawing.Size(129, 100);
                this.btnThem.TabIndex = 4;
                this.btnThem.Text = "Phân Công";
                this.btnThem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
                this.btnThem.UseVisualStyleBackColor = false;
                this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
                // 
                // txtNamHoc
                // 
                this.txtNamHoc.Font = new System.Drawing.Font("Segoe UI", 12F);
                this.txtNamHoc.Location = new System.Drawing.Point(20, 380);
                this.txtNamHoc.Name = "txtNamHoc";
                this.txtNamHoc.Size = new System.Drawing.Size(350, 34);
                this.txtNamHoc.TabIndex = 1;
                // 
                // cbLop
                // 
                this.cbLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
                this.cbLop.Font = new System.Drawing.Font("Segoe UI", 12F);
                this.cbLop.Location = new System.Drawing.Point(20, 290);
                this.cbLop.Name = "cbLop";
                this.cbLop.Size = new System.Drawing.Size(350, 36);
                this.cbLop.TabIndex = 2;
                // 
                // cbMonHoc
                // 
                this.cbMonHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
                this.cbMonHoc.Font = new System.Drawing.Font("Segoe UI", 12F);
                this.cbMonHoc.Location = new System.Drawing.Point(20, 200);
                this.cbMonHoc.Name = "cbMonHoc";
                this.cbMonHoc.Size = new System.Drawing.Size(350, 36);
                this.cbMonHoc.TabIndex = 3;
                // 
                // cbGiaoVien
                // 
                this.cbGiaoVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
                this.cbGiaoVien.Font = new System.Drawing.Font("Segoe UI", 12F);
                this.cbGiaoVien.Location = new System.Drawing.Point(20, 110);
                this.cbGiaoVien.Name = "cbGiaoVien";
                this.cbGiaoVien.Size = new System.Drawing.Size(350, 36);
                this.cbGiaoVien.TabIndex = 4;
                // 
                // label7
                // 
                this.label7.AutoSize = true;
                this.label7.Font = new System.Drawing.Font("Segoe UI", 12F);
                this.label7.Location = new System.Drawing.Point(20, 350);
                this.label7.Name = "label7";
                this.label7.Size = new System.Drawing.Size(98, 28);
                this.label7.TabIndex = 5;
                this.label7.Text = "Năm Học:";
                // 
                // label6
                // 
                this.label6.AutoSize = true;
                this.label6.Font = new System.Drawing.Font("Segoe UI", 12F);
                this.label6.Location = new System.Drawing.Point(20, 260);
                this.label6.Name = "label6";
                this.label6.Size = new System.Drawing.Size(49, 28);
                this.label6.TabIndex = 6;
                this.label6.Text = "Lớp:";
                // 
                // label4
                // 
                this.label4.AutoSize = true;
                this.label4.Font = new System.Drawing.Font("Segoe UI", 12F);
                this.label4.Location = new System.Drawing.Point(20, 80);
                this.label4.Name = "label4";
                this.label4.Size = new System.Drawing.Size(100, 28);
                this.label4.TabIndex = 7;
                this.label4.Text = "Giáo Viên:";
                // 
                // label3
                // 
                this.label3.AutoSize = true;
                this.label3.Font = new System.Drawing.Font("Segoe UI", 12F);
                this.label3.Location = new System.Drawing.Point(20, 170);
                this.label3.Name = "label3";
                this.label3.Size = new System.Drawing.Size(97, 28);
                this.label3.TabIndex = 8;
                this.label3.Text = "Môn Học:";
                // 
                // label2
                // 
                this.label2.AutoSize = true;
                this.label2.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
                this.label2.Location = new System.Drawing.Point(120, 20);
                this.label2.Name = "label2";
                this.label2.Size = new System.Drawing.Size(156, 35);
                this.label2.TabIndex = 9;
                this.label2.Text = "THÔNG TIN";
                // 
                // panel4
                // 
                this.panel4.Controls.Add(this.btnTimKiem);
                this.panel4.Controls.Add(this.txtTimKiem);
                this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
                this.panel4.Location = new System.Drawing.Point(0, 0);
                this.panel4.Name = "panel4";
                this.panel4.Size = new System.Drawing.Size(812, 72);
                this.panel4.TabIndex = 3;
                // 
                // btnTimKiem
                // 
                this.btnTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
                this.btnTimKiem.Image = global::GUI_QLHSC3.Properties.Resources.icons8_find_24;
                this.btnTimKiem.Location = new System.Drawing.Point(554, 11);
                this.btnTimKiem.Name = "btnTimKiem";
                this.btnTimKiem.Size = new System.Drawing.Size(151, 50);
                this.btnTimKiem.TabIndex = 2;
                this.btnTimKiem.UseVisualStyleBackColor = true;
                // 
                // txtTimKiem
                // 
                this.txtTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
                this.txtTimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.txtTimKiem.Location = new System.Drawing.Point(108, 11);
                this.txtTimKiem.Multiline = true;
                this.txtTimKiem.Name = "txtTimKiem";
                this.txtTimKiem.Size = new System.Drawing.Size(407, 50);
                this.txtTimKiem.TabIndex = 3;
                // 
                // panel2
                // 
                this.panel2.Controls.Add(this.label1);
                this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
                this.panel2.Location = new System.Drawing.Point(0, 0);
                this.panel2.Name = "panel2";
                this.panel2.Size = new System.Drawing.Size(1200, 60);
                this.panel2.TabIndex = 4;
                // 
                // label1
                // 
                this.label1.AutoSize = true;
                this.label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
                this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(86)))), ((int)(((byte)(154)))));
                this.label1.Location = new System.Drawing.Point(450, 15);
                this.label1.Name = "label1";
                this.label1.Size = new System.Drawing.Size(457, 37);
                this.label1.TabIndex = 0;
                this.label1.Text = "QUẢN LÝ PHÂN CÔNG GIẢNG DẠY";
                // 
                // panel5
                // 
                this.panel5.Controls.Add(this.dgvPhanCong);
                this.panel5.Controls.Add(this.panel4);
                this.panel5.Dock = System.Windows.Forms.DockStyle.Fill;
                this.panel5.Location = new System.Drawing.Point(388, 60);
                this.panel5.Name = "panel5";
                this.panel5.Size = new System.Drawing.Size(812, 640);
                this.panel5.TabIndex = 0;
                // 
                // frmPhanCong
                // 
                this.ClientSize = new System.Drawing.Size(1200, 700);
                this.Controls.Add(this.panel5);
                this.Controls.Add(this.panel1);
                this.Controls.Add(this.panel2);
                this.Name = "frmPhanCong";
                this.Text = "Phân Công Giảng Dạy";
                this.Load += new System.EventHandler(this.frmPhanCong_Load);
                ((System.ComponentModel.ISupportInitialize)(this.dgvPhanCong)).EndInit();
                this.panel1.ResumeLayout(false);
                this.panel1.PerformLayout();
                this.panel3.ResumeLayout(false);
                this.panel4.ResumeLayout(false);
                this.panel4.PerformLayout();
                this.panel2.ResumeLayout(false);
                this.panel2.PerformLayout();
                this.panel5.ResumeLayout(false);
                this.ResumeLayout(false);

            }

            #endregion

            private System.Windows.Forms.DataGridView dgvPhanCong;
            private System.Windows.Forms.Panel panel1;
            private System.Windows.Forms.ComboBox cbGiaoVien;
            private System.Windows.Forms.ComboBox cbMonHoc;
            private System.Windows.Forms.ComboBox cbLop;
            private System.Windows.Forms.TextBox txtNamHoc;
            private System.Windows.Forms.Label label4, label3, label6, label7, label2;
            private System.Windows.Forms.Panel panel4;
            private System.Windows.Forms.Panel panel2;
            private System.Windows.Forms.Label label1;
            private System.Windows.Forms.Panel panel5;
            private System.Windows.Forms.Panel panel3;
            private System.Windows.Forms.Button btnReSet;
            private System.Windows.Forms.Button btnXoa;
            private System.Windows.Forms.Button btnThem;
            private System.Windows.Forms.Button btnTimKiem;
            private System.Windows.Forms.TextBox txtTimKiem;
        }
    }