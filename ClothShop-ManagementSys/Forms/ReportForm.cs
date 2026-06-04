using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ClothShop_ManagementSys.Forms
{
    

    public partial class ReportForm : Form
    {
        private string _reportType = "Sales";
        private DataTable _currentData;

        public ReportForm()
        {
            InitializeComponent();
            btnBackDbrd.Click  += BtnBackDbrd_Click;
            btnLogOut.Click    += (s, e) => this.Close();
            btnExport.Click    += BtnExport_Click;
            btnFilter.Click    += BtnFilter_Click;
            Load += ReportForm_Load;
        }

        public void SetReportType(string reportType)
        {
            _reportType = reportType;
            if (IsHandleCreated) LoadReport();
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            SetupGrid();
            SetupDateFilters();
            LoadReport();
        }

        private void SetupGrid()
        {
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.BackgroundColor     = Color.White;
            dgvReport.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 45, 62);
            dgvReport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReport.EnableHeadersVisualStyles = false;
            dgvReport.DefaultCellStyle.SelectionBackColor = Color.FromArgb(227, 242, 253);
            dgvReport.ReadOnly    = true;
            dgvReport.AllowUserToAddRows = false;
            dgvReport.RowPostPaint += DgvReport_RowPostPaint;
        }

        private void SetupDateFilters()
        {
            dtpFrom.Value = DateTime.Today.AddMonths(-1);
            dtpTo.Value   = DateTime.Today;
        }

        private void LoadReport()
        {
            try
            {
                this.Text      = _reportType + " Report";
                labelTitle.Text = _reportType + " Report";

                switch (_reportType)
                {
                    case "Sales":
                        _currentData = DataAccess.Query(@"
                            SELECT SaleId, CustomerName, Phone,
                                   CONVERT(VARCHAR, SaleDate, 103) AS [Date],
                                   OrderStatus, ProductName,
                                   Quantity, UnitPrice, Amount,
                                   DiscountAmount, NetAmount
                            FROM vw_SalesReport
                            WHERE CAST(SaleDate AS DATE) BETWEEN @from AND @to
                            ORDER BY SaleId DESC",
                            new SqlParameter("@from", dtpFrom.Value.Date),
                            new SqlParameter("@to",   dtpTo.Value.Date));
                        lblSummary.Text =
                            $"Total Orders: {_currentData.AsEnumerable().Select(r => r["SaleId"]).Distinct().Count()}" +
                            $"   |   Total Revenue: ৳{_currentData.AsEnumerable().Sum(r => Convert.ToDecimal(r["NetAmount"])):N2}";
                        break;

                    case "Stock":
                        _currentData = DataAccess.Query(@"
                            SELECT p.ProductId, p.ProductName, p.Size, p.Color,
                                   p.UnitPrice, p.StockQty,
                                   c.CategoryName,
                                   CASE WHEN p.StockQty < 10 THEN 'LOW' ELSE 'OK' END AS StockStatus
                            FROM ClothProduct p
                            INNER JOIN ClothCategory c ON p.CategoryId = c.CategoryId
                            ORDER BY p.StockQty ASC");
                        int lowCount = _currentData.AsEnumerable()
                            .Count(r => r["StockStatus"].ToString() == "LOW");
                        lblSummary.Text =
                            $"Total Products: {_currentData.Rows.Count}" +
                            $"   |   Low Stock (< 10): {lowCount}";
                        break;

                    case "Customer":
                        _currentData = DataAccess.Query(@"
                            SELECT CustomerName, Phone, Email,
                                   TotalOrders, TotalSpent,
                                   CONVERT(VARCHAR, LastPurchaseDate, 103) AS [Last Purchase]
                            FROM vw_CustomerSalesHistory
                            ORDER BY TotalSpent DESC");
                        lblSummary.Text =
                            $"Total Customers: {_currentData.Rows.Count}" +
                            $"   |   Total Spent: ৳{_currentData.AsEnumerable().Sum(r => r["TotalSpent"] == DBNull.Value ? 0 : Convert.ToDecimal(r["TotalSpent"])):N2}";
                        break;
                }

                dgvReport.DataSource = _currentData;
                dgvReport.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading report: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Highlight low-stock rows in red
        private void DgvReport_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            if (_reportType != "Stock") return;
            var row = dgvReport.Rows[e.RowIndex];
            if (row.Cells["StockStatus"]?.Value?.ToString() == "LOW")
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235);
                row.DefaultCellStyle.ForeColor = Color.DarkRed;
            }
        }

        private void BtnFilter_Click(object sender, EventArgs e) => LoadReport();

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (_currentData == null || _currentData.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter   = "CSV Files|*.csv";
                sfd.FileName = $"{_reportType}_Report_{DateTime.Today:yyyyMMdd}.csv";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    var sb = new System.Text.StringBuilder();

                    // Header row
                    var headers = _currentData.Columns.Cast<DataColumn>()
                        .Select(c => "\"" + c.ColumnName + "\"");
                    sb.AppendLine(string.Join(",", headers));

                    // Data rows
                    foreach (DataRow row in _currentData.Rows)
                    {
                        var fields = row.ItemArray
                            .Select(f => "\"" + (f?.ToString() ?? "") + "\"");
                        sb.AppendLine(string.Join(",", fields));
                    }

                    System.IO.File.WriteAllText(sfd.FileName, sb.ToString(),
                        System.Text.Encoding.UTF8);
                    MessageBox.Show("Exported successfully!", "Done",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Export failed: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnBackDbrd_Click(object sender, EventArgs e)
        {
            this.Hide();
            var mainForm = Application.OpenForms.OfType<MainForm>().FirstOrDefault();
            if (mainForm != null) { mainForm.Show(); mainForm.BringToFront(); }
            else new MainForm().Show();
        }
    }
}
