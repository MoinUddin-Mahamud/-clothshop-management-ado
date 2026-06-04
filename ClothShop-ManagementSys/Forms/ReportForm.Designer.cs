namespace ClothShop_ManagementSys.Forms
{
    partial class ReportForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panel1       = new System.Windows.Forms.Panel();
            this.labelTitle   = new System.Windows.Forms.Label();
            this.lblSubtitle  = new System.Windows.Forms.Label();
            this.pictureBox1  = new System.Windows.Forms.PictureBox();
            this.btnLogOut    = new System.Windows.Forms.Button();
            this.btnBackDbrd  = new System.Windows.Forms.Button();
            this.lblSummary   = new System.Windows.Forms.Label();
            this.dtpFrom      = new System.Windows.Forms.DateTimePicker();
            this.dtpTo        = new System.Windows.Forms.DateTimePicker();
            this.btnFilter    = new System.Windows.Forms.Button();
            this.btnExport    = new System.Windows.Forms.Button();
            this.lblFrom      = new System.Windows.Forms.Label();
            this.lblTo        = new System.Windows.Forms.Label();
            this.dgvReport    = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();

            // panel1
            this.panel1.BackColor = System.Drawing.Color.FromArgb(192, 192, 0);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.lblSubtitle);
            this.panel1.Controls.Add(this.labelTitle);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1026, 87);
            this.panel1.TabIndex = 0;

            // pictureBox1
            this.pictureBox1.Image = global::ClothShop_ManagementSys.Properties.Resources.log;
            this.pictureBox1.Location = new System.Drawing.Point(0, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(122, 81);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;

            // labelTitle
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Monotype Corsiva", 18F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            this.labelTitle.Location = new System.Drawing.Point(128, 12);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(137, 28);
            this.labelTitle.TabIndex = 8;
            this.labelTitle.Text = "One Fashion.";

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblSubtitle.Location = new System.Drawing.Point(141, 40);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(147, 15);
            this.lblSubtitle.TabIndex = 9;
            this.lblSubtitle.Text = "Choose Your Fashion.";

            // btnLogOut
            this.btnLogOut.BackColor = System.Drawing.Color.FromArgb(230, 76, 60);
            this.btnLogOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogOut.FlatAppearance.BorderSize = 0;
            this.btnLogOut.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogOut.ForeColor = System.Drawing.Color.White;
            this.btnLogOut.Location = new System.Drawing.Point(921, 95);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Size = new System.Drawing.Size(90, 35);
            this.btnLogOut.TabIndex = 1;
            this.btnLogOut.Text = "Close";
            this.btnLogOut.UseVisualStyleBackColor = false;

            // btnBackDbrd
            this.btnBackDbrd.BackColor = System.Drawing.Color.LimeGreen;
            this.btnBackDbrd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackDbrd.FlatAppearance.BorderSize = 0;
            this.btnBackDbrd.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnBackDbrd.ForeColor = System.Drawing.Color.White;
            this.btnBackDbrd.Location = new System.Drawing.Point(760, 95);
            this.btnBackDbrd.Name = "btnBackDbrd";
            this.btnBackDbrd.Size = new System.Drawing.Size(150, 35);
            this.btnBackDbrd.TabIndex = 2;
            this.btnBackDbrd.Text = "Back To Dashboard";
            this.btnBackDbrd.UseVisualStyleBackColor = false;

            // lblFrom
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFrom.Location = new System.Drawing.Point(15, 105);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Text = "From:";

            // dtpFrom
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(60, 100);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(120, 22);
            this.dtpFrom.TabIndex = 3;

            // lblTo
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTo.Location = new System.Drawing.Point(195, 105);
            this.lblTo.Name = "lblTo";
            this.lblTo.Text = "To:";

            // dtpTo
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(218, 100);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(120, 22);
            this.dtpTo.TabIndex = 4;

            // btnFilter
            this.btnFilter.BackColor = System.Drawing.Color.FromArgb(33, 150, 243);
            this.btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilter.FlatAppearance.BorderSize = 0;
            this.btnFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnFilter.ForeColor = System.Drawing.Color.White;
            this.btnFilter.Location = new System.Drawing.Point(350, 97);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(80, 28);
            this.btnFilter.TabIndex = 5;
            this.btnFilter.Text = "Filter";
            this.btnFilter.UseVisualStyleBackColor = false;

            // btnExport
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(56, 142, 60);
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(442, 97);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(100, 28);
            this.btnExport.TabIndex = 6;
            this.btnExport.Text = "Export CSV";
            this.btnExport.UseVisualStyleBackColor = false;

            // lblSummary
            this.lblSummary.AutoSize = true;
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(33, 45, 62);
            this.lblSummary.Location = new System.Drawing.Point(15, 140);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(200, 15);
            this.lblSummary.TabIndex = 7;
            this.lblSummary.Text = "Summary will appear here";

            // dgvReport
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReport.Location = new System.Drawing.Point(15, 165);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.Size = new System.Drawing.Size(996, 470);
            this.dgvReport.TabIndex = 8;

            // ReportForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 248, 252);
            this.ClientSize = new System.Drawing.Size(1026, 656);
            this.Controls.Add(this.dgvReport);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.btnBackDbrd);
            this.Controls.Add(this.btnLogOut);
            this.Controls.Add(this.panel1);
            this.Name = "ReportForm";
            this.Text = "Report";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnLogOut;
        private System.Windows.Forms.Button btnBackDbrd;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DataGridView dgvReport;
    }
}
