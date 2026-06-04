using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace ClothShop_ManagementSys.Reports
{
    
    public partial class MyReport : Form
    {
        private string _reportType;

        public MyReport(string reportType = "Sales")
        {
            _reportType = reportType;
            InitializeComponent();
            this.Text = "One Fashion — " + reportType + " Report";
            // Update the header label set in the Designer
            lblReportTitle.Text = reportType + " Report";
            lblPrintDate.Text   = "Printed: " + DateTime.Now.ToString("dd/MM/yyyy  HH:mm");
            Load += MyReport_Load;
        }

        private void MyReport_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = LoadData();

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("No data found for the selected report.",
                        "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                CrystalReport1 report = new CrystalReport1();
                report.SetDataSource(dt);

                crystalReportViewer1.ReportSource           = report;
                crystalReportViewer1.ShowGroupTreeButton    = false;
                crystalReportViewer1.ShowParameterPanelButton = false;
                crystalReportViewer1.ToolPanelView =
                    CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                crystalReportViewer1.RefreshReport();
                crystalReportViewer1.Zoom(100);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Crystal Report:\n" + ex.Message,
                    "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable LoadData()
        {
            switch (_reportType)
            {
                case "Sales":
                    
                    return DataAccess.Query(@"
                        SELECT TOP 200
                            s.SaleId,
                            c.CustomerName,
                            c.Phone,
                            CONVERT(VARCHAR, s.SaleDate, 103)   AS SaleDate,
                            s.OrderStatus,
                            p.ProductName,
                            sd.Quantity,
                            sd.UnitPrice,
                            sd.Amount,
                            ISNULL(s.DiscountAmount, 0)         AS DiscountAmount,
                            s.TotalAmount
                        FROM Sales s
                        INNER JOIN Customer     c  ON s.CustomerId  = c.CustomerId
                        INNER JOIN SalesDetails sd ON s.SaleId      = sd.SaleId
                        INNER JOIN ClothProduct p  ON sd.ProductId  = p.ProductId
                        ORDER BY s.SaleId DESC");

                case "Stock":
                    return DataAccess.Query(@"
                        SELECT
                            p.ProductId,
                            p.ProductName,
                            p.Size,
                            p.Color,
                            p.UnitPrice,
                            p.StockQty,
                            c.CategoryName,
                            CASE WHEN p.StockQty < 10 THEN 'LOW STOCK'
                                 ELSE 'OK' END AS StockStatus
                        FROM ClothProduct p
                        INNER JOIN ClothCategory c ON p.CategoryId = c.CategoryId
                        ORDER BY p.StockQty ASC");

                case "Customer":
                    return DataAccess.Query(@"
                        SELECT
                            c.CustomerId,
                            c.CustomerName,
                            c.Phone,
                            c.Email,
                            COUNT(DISTINCT s.SaleId)             AS TotalOrders,
                            ISNULL(SUM(s.TotalAmount), 0)        AS TotalSpent,
                            CONVERT(VARCHAR, MAX(s.SaleDate), 103) AS LastPurchaseDate
                        FROM Customer c
                        LEFT JOIN Sales s ON c.CustomerId = s.CustomerId
                        GROUP BY c.CustomerId, c.CustomerName, c.Phone, c.Email
                        ORDER BY TotalSpent DESC");

                default:
                    return new DataTable();
            }
        }
    }
}
