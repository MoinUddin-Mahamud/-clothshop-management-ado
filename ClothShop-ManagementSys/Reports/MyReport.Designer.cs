namespace ClothShop_ManagementSys.Reports
{
    partial class MyReport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader              = new System.Windows.Forms.Panel();
            this.pictureBoxLogo         = new System.Windows.Forms.PictureBox();
            this.lblCompanyName         = new System.Windows.Forms.Label();
            this.lblCompanyTagline      = new System.Windows.Forms.Label();
            this.lblReportTitle         = new System.Windows.Forms.Label();
            this.lblPrintDate           = new System.Windows.Forms.Label();
            this.crystalReportViewer1   = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.CrystalReport11        = new ClothShop_ManagementSys.Reports.CrystalReport1();

            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            this.SuspendLayout();

            // ── pnlHeader ─────────────────────────────────────────────────────
            this.pnlHeader.BackColor  = System.Drawing.Color.FromArgb(33, 45, 62);
            this.pnlHeader.Dock       = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height     = 90;
            this.pnlHeader.Name       = "pnlHeader";
            this.pnlHeader.TabIndex   = 0;
            this.pnlHeader.Controls.Add(this.pictureBoxLogo);
            this.pnlHeader.Controls.Add(this.lblCompanyName);
            this.pnlHeader.Controls.Add(this.lblCompanyTagline);
            this.pnlHeader.Controls.Add(this.lblReportTitle);
            this.pnlHeader.Controls.Add(this.lblPrintDate);

            // ── pictureBoxLogo ────────────────────────────────────────────────
            this.pictureBoxLogo.Image    = global::ClothShop_ManagementSys.Properties.Resources.log;
            this.pictureBoxLogo.Location = new System.Drawing.Point(10, 5);
            this.pictureBoxLogo.Size     = new System.Drawing.Size(110, 78);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxLogo.Name     = "pictureBoxLogo";
            this.pictureBoxLogo.TabIndex = 1;
            this.pictureBoxLogo.TabStop  = false;

            // ── lblCompanyName ────────────────────────────────────────────────
            this.lblCompanyName.AutoSize  = true;
            this.lblCompanyName.Font      = new System.Drawing.Font("Monotype Corsiva", 22F,
                System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic,
                System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompanyName.ForeColor = System.Drawing.Color.FromArgb(255, 215, 0);  // gold
            this.lblCompanyName.Location  = new System.Drawing.Point(130, 8);
            this.lblCompanyName.Name      = "lblCompanyName";
            this.lblCompanyName.Text      = "One Fashion.";
            this.lblCompanyName.TabIndex  = 2;

            // ── lblCompanyTagline ─────────────────────────────────────────────
            this.lblCompanyTagline.AutoSize  = true;
            this.lblCompanyTagline.Font      = new System.Drawing.Font("Segoe UI", 10F,
                System.Drawing.FontStyle.Regular);
            this.lblCompanyTagline.ForeColor = System.Drawing.Color.Silver;
            this.lblCompanyTagline.Location  = new System.Drawing.Point(133, 48);
            this.lblCompanyTagline.Name      = "lblCompanyTagline";
            this.lblCompanyTagline.Text      = "Choose Your Fashion.";
            this.lblCompanyTagline.TabIndex  = 3;

            // ── lblReportTitle ────────────────────────────────────────────────
            this.lblReportTitle.Font      = new System.Drawing.Font("Segoe UI Semibold", 13F,
                System.Drawing.FontStyle.Bold);
            this.lblReportTitle.ForeColor = System.Drawing.Color.White;
            this.lblReportTitle.Location  = new System.Drawing.Point(133, 66);
            this.lblReportTitle.AutoSize  = true;
            this.lblReportTitle.Name      = "lblReportTitle";
            this.lblReportTitle.Text      = "Sales Report";
            this.lblReportTitle.TabIndex  = 4;

            // ── lblPrintDate ──────────────────────────────────────────────────
            this.lblPrintDate.AutoSize  = true;
            this.lblPrintDate.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPrintDate.ForeColor = System.Drawing.Color.Silver;
            this.lblPrintDate.Location  = new System.Drawing.Point(950, 10);
            this.lblPrintDate.Name      = "lblPrintDate";
            this.lblPrintDate.Text      = "Printed: " + System.DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            this.lblPrintDate.TabIndex  = 5;
            this.lblPrintDate.Anchor    = System.Windows.Forms.AnchorStyles.Top
                                        | System.Windows.Forms.AnchorStyles.Right;

            // ── crystalReportViewer1 ──────────────────────────────────────────
            this.crystalReportViewer1.ActiveViewIndex   = 0;
            this.crystalReportViewer1.BorderStyle        = System.Windows.Forms.BorderStyle.None;
            this.crystalReportViewer1.Dock               = System.Windows.Forms.DockStyle.Fill;
            this.crystalReportViewer1.Location           = new System.Drawing.Point(0, 90);
            this.crystalReportViewer1.Name               = "crystalReportViewer1";
            this.crystalReportViewer1.ReportSource       = this.CrystalReport11;
            this.crystalReportViewer1.TabIndex           = 6;

            // ── MyReport Form ─────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(1280, 800);
            this.MinimumSize         = new System.Drawing.Size(1000, 650);
            this.WindowState         = System.Windows.Forms.FormWindowState.Maximized;
            this.BackColor           = System.Drawing.Color.FromArgb(245, 248, 252);
            this.Controls.Add(this.crystalReportViewer1);
            this.Controls.Add(this.pnlHeader);
            this.Name    = "MyReport";
            this.Text    = "One Fashion — Report";

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel              pnlHeader;
        private System.Windows.Forms.PictureBox         pictureBoxLogo;
        private System.Windows.Forms.Label              lblCompanyName;
        private System.Windows.Forms.Label              lblCompanyTagline;
        private System.Windows.Forms.Label              lblReportTitle;
        private System.Windows.Forms.Label              lblPrintDate;
        private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewer1;
        private CrystalReport1 CrystalReport11;
    }
}
