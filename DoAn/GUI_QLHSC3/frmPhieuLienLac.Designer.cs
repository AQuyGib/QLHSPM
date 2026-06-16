namespace GUI_QLHSC3
{
    partial class frmPhieuLienLac
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.crvPhieuLienLac = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.rptPhieuLienLac1 = new GUI_QLHSC3.rptPhieuLienLac();
            this.SuspendLayout();
            // 
            // crvPhieuLienLac
            // 
            this.crvPhieuLienLac.ActiveViewIndex = 0;
            this.crvPhieuLienLac.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crvPhieuLienLac.Cursor = System.Windows.Forms.Cursors.Default;
            this.crvPhieuLienLac.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crvPhieuLienLac.Location = new System.Drawing.Point(0, 0);
            this.crvPhieuLienLac.Name = "crvPhieuLienLac";
            this.crvPhieuLienLac.ReportSource = this.rptPhieuLienLac1;
            this.crvPhieuLienLac.ShowGroupTreeButton = false;
            this.crvPhieuLienLac.Size = new System.Drawing.Size(800, 450);
            this.crvPhieuLienLac.TabIndex = 0;
            // 
            // frmPhieuLienLac
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.crvPhieuLienLac);
            this.Name = "frmPhieuLienLac";
            this.Text = "frmPhieuLienLac";
            this.ResumeLayout(false);

        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer crvPhieuLienLac;
        private rptPhieuLienLac rptPhieuLienLac1;
    }
}