using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ClothShop_ManagementSys.Forms
{
    // Order entry — matches customer by name+phone to prevent duplicates
    public partial class OrderManagement : Form
    {
        private DataTable _orderItems;
        private int? _selectedSaleId;

        public OrderManagement()
        {
            InitializeComponent();
            Load += OrderManagement_Load;
            cmbCategory.SelectedIndexChanged += CmbCategory_SelectedIndexChanged;
            cmbProduct.SelectedIndexChanged  += CmbProduct_SelectedIndexChanged;
            txtQuantity.TextChanged          += TxtQuantity_TextChanged;
            btnAddToOrder.Click  += BtnAddToOrder_Click;
            btnRemoveItem.Click  += BtnRemoveItem_Click;
            btnPlaceOrder.Click  += BtnPlaceOrder_Click;
            btnClear.Click       += (s, e) => ClearOrder();
            btnDeleteOrder.Click += BtnDeleteOrder_Click;
            dgvAllOrders.CellClick += DgvAllOrders_CellClick;
            btnLogOut.Click   += (s, e) => this.Close();
            btnBackDbrd.Click += BtnBackDbrd_Click;
        }

        private void OrderManagement_Load(object sender, EventArgs e)
        { ApplySmartUi(); SetupOrderItemsTable(); LoadCategories(); LoadProducts(); LoadAllOrders(); dateTimePicker1.Value = DateTime.Today; }

        private void ApplySmartUi()
        {
            foreach (var dgv in new[] { dgvOrderItems, dgvAllOrders })
            {
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgv.BackgroundColor = Color.White;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 45, 62);
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgv.EnableHeadersVisualStyles = false;
            }
        }

        private void SetupOrderItemsTable()
        {
            _orderItems = new DataTable();
            _orderItems.Columns.Add("ProductId",    typeof(int));
            _orderItems.Columns.Add("ProductName",  typeof(string));
            _orderItems.Columns.Add("Quantity",     typeof(int));
            _orderItems.Columns.Add("UnitPrice",    typeof(decimal));
            _orderItems.Columns.Add("Amount",       typeof(decimal));
            _orderItems.Columns.Add("AvailableQty", typeof(int));
            dgvOrderItems.DataSource = _orderItems;
        }

        private void LoadCategories()
        {
            var dt = DataAccess.Query("SELECT CategoryId, CategoryName FROM ClothCategory ORDER BY CategoryName");
            cmbCategory.DataSource = dt; cmbCategory.DisplayMember = "CategoryName"; cmbCategory.ValueMember = "CategoryId";
        }

        private void LoadProducts()
        {
            if (!(cmbCategory.SelectedValue is int catId)) { cmbProduct.DataSource = null; return; }
            var dt = DataAccess.Query("SELECT ProductId, ProductName FROM ClothProduct WHERE CategoryId=@cat AND StockQty > 0 ORDER BY ProductName", new SqlParameter("@cat", catId));
            cmbProduct.DataSource = dt; cmbProduct.DisplayMember = "ProductName"; cmbProduct.ValueMember = "ProductId";
        }

        private void CmbCategory_SelectedIndexChanged(object sender, EventArgs e) => LoadProducts();

        private void CmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!(cmbProduct.SelectedValue is int productId)) return;
            var dt = DataAccess.Query("SELECT UnitPrice, StockQty, Color FROM ClothProduct WHERE ProductId=@id", new SqlParameter("@id", productId));
            if (dt.Rows.Count == 0) return;
            var row = dt.Rows[0];
            txtUnit.Text = row["Color"]?.ToString();
            txtUnitPrice.Text = Convert.ToDecimal(row["UnitPrice"]).ToString("0.00");
            lblAvailableQty.Text = $"Available: {row["StockQty"]}";
            txtQuantity.Text = "1";
            UpdateAmount();
        }

        private void TxtQuantity_TextChanged(object sender, EventArgs e) => UpdateAmount();

        private void UpdateAmount()
        {
            if (decimal.TryParse(txtUnitPrice.Text, out var price) && int.TryParse(txtQuantity.Text, out var qty))
                txtAmount.Text = (price * qty).ToString("0.00");
            else txtAmount.Text = "0.00";
        }

        private void BtnAddToOrder_Click(object sender, EventArgs e)
        {
            if (!(cmbProduct.SelectedValue is int productId)) return;
            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0) { MessageBox.Show("Enter a valid quantity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!decimal.TryParse(txtUnitPrice.Text, out decimal price)) { MessageBox.Show("Product price missing.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var available = ParseAvailableQty();
            if (available > 0 && qty > available) { MessageBox.Show($"Only {available} unit(s) in stock.", "Stock Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var existing = _orderItems.AsEnumerable().FirstOrDefault(r => r.Field<int>("ProductId") == productId);
            if (existing != null)
            { existing.SetField("Quantity", qty); existing.SetField("UnitPrice", price); existing.SetField("Amount", price * qty); existing.SetField("AvailableQty", available); }
            else _orderItems.Rows.Add(productId, cmbProduct.Text, qty, price, price * qty, available);
            UpdateTotal();
        }

        private void BtnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvOrderItems.CurrentRow == null) return;
            _orderItems.Rows.RemoveAt(dgvOrderItems.CurrentRow.Index);
            UpdateTotal();
        }

        private void BtnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (!ValidateCustomer()) return;
            if (_orderItems.Rows.Count == 0) { MessageBox.Show("Add at least one product.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            using (var conn = DataAccess.NewConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        int customerId = EnsureCustomer(conn, tran);
                        int saleId = InsertSale(conn, tran, customerId);
                        InsertSaleDetails(conn, tran, saleId);
                        tran.Commit();
                        MessageBox.Show("Order placed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearOrder(); LoadAllOrders();
                    }
                    catch (Exception ex) { tran.Rollback(); MessageBox.Show("Failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                }
            }
        }

        private int EnsureCustomer(SqlConnection conn, SqlTransaction tran)
        {
            using (var cmd = new SqlCommand("SELECT CustomerId FROM Customer WHERE CustomerName=@name AND Phone=@phone", conn, tran))
            {
                cmd.Parameters.AddWithValue("@name", txtCustomerName.Text.Trim());
                cmd.Parameters.AddWithValue("@phone", txtContactNumber.Text.Trim());
                var result = cmd.ExecuteScalar();
                if (result != null) return Convert.ToInt32(result);
            }
            using (var cmd = new SqlCommand("INSERT INTO Customer (CustomerName,Phone,[Address]) VALUES (@name,@phone,@address); SELECT SCOPE_IDENTITY();", conn, tran))
            {
                cmd.Parameters.AddWithValue("@name", txtCustomerName.Text.Trim());
                cmd.Parameters.AddWithValue("@phone", txtContactNumber.Text.Trim());
                cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private int InsertSale(SqlConnection conn, SqlTransaction tran, int customerId)
        {
            using (var cmd = new SqlCommand("INSERT INTO Sales (CustomerId,SaleDate,TotalAmount) VALUES (@cid,@date,@total); SELECT SCOPE_IDENTITY();", conn, tran))
            {
                cmd.Parameters.AddWithValue("@cid", customerId);
                cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value);
                cmd.Parameters.AddWithValue("@total", Convert.ToDecimal(txtTotalAmount.Text));
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private void InsertSaleDetails(SqlConnection conn, SqlTransaction tran, int saleId)
        {
            foreach (DataRow row in _orderItems.Rows)
            {
                using (var cmd = new SqlCommand("INSERT INTO SalesDetails (SaleId,ProductId,Quantity,UnitPrice,Amount) VALUES (@sid,@pid,@qty,@price,@amount)", conn, tran))
                {
                    cmd.Parameters.AddWithValue("@sid",    saleId);
                    cmd.Parameters.AddWithValue("@pid",    row.Field<int>("ProductId"));
                    cmd.Parameters.AddWithValue("@qty",    row.Field<int>("Quantity"));
                    cmd.Parameters.AddWithValue("@price",  row.Field<decimal>("UnitPrice"));
                    cmd.Parameters.AddWithValue("@amount", row.Field<decimal>("Amount"));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void LoadAllOrders()
        {
            try
            {
                var dt = DataAccess.Query(@"SELECT s.SaleId, c.CustomerName, s.SaleDate, s.TotalAmount,
                    (SELECT COUNT(*) FROM SalesDetails sd WHERE sd.SaleId=s.SaleId) AS ItemCount
                    FROM Sales s INNER JOIN Customer c ON s.CustomerId=c.CustomerId ORDER BY s.SaleId DESC");
                dgvAllOrders.DataSource = dt; dgvAllOrders.ClearSelection();
                grpAllOrders.Text = $"All Orders ({dt.Rows.Count}) — click to view";
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void DgvAllOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            _selectedSaleId = Convert.ToInt32(dgvAllOrders.Rows[e.RowIndex].Cells["SaleId"].Value);
            LoadOrderDetails(_selectedSaleId.Value);
        }

        private void LoadOrderDetails(int saleId)
        {
            try
            {
                var dt = DataAccess.Query(@"SELECT sd.ProductId, p.ProductName, sd.Quantity, sd.UnitPrice, sd.Amount, p.StockQty AS AvailableQty
                    FROM SalesDetails sd INNER JOIN ClothProduct p ON sd.ProductId=p.ProductId WHERE sd.SaleId=@saleId",
                    new SqlParameter("@saleId", saleId));
                _orderItems.Clear();
                foreach (DataRow row in dt.Rows)
                    _orderItems.Rows.Add(row["ProductId"], row["ProductName"], row["Quantity"], row["UnitPrice"], row["Amount"], row["AvailableQty"]);
                var info = DataAccess.Query(@"SELECT c.CustomerName, c.Phone, c.Address, s.SaleDate, s.TotalAmount
                    FROM Sales s INNER JOIN Customer c ON s.CustomerId=c.CustomerId WHERE s.SaleId=@saleId",
                    new SqlParameter("@saleId", saleId));
                if (info.Rows.Count > 0)
                {
                    var r = info.Rows[0];
                    txtCustomerName.Text  = r["CustomerName"]?.ToString() ?? "";
                    txtContactNumber.Text = r["Phone"]?.ToString() ?? "";
                    txtAddress.Text       = r["Address"]?.ToString() ?? "";
                    txtTotalAmount.Text   = Convert.ToDecimal(r["TotalAmount"]).ToString("0.00");
                    if (r["SaleDate"] != DBNull.Value) dateTimePicker1.Value = Convert.ToDateTime(r["SaleDate"]);
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnDeleteOrder_Click(object sender, EventArgs e)
        {
            if (_selectedSaleId == null) { MessageBox.Show("Select an order first.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (MessageBox.Show($"Delete order #{_selectedSaleId.Value}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try { DataAccess.Execute("DELETE FROM Sales WHERE SaleId=@id", new SqlParameter("@id", _selectedSaleId.Value)); LoadAllOrders(); ClearOrder(); }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void ClearOrder()
        {
            txtCustomerName.Clear(); txtContactNumber.Clear(); txtAddress.Clear();
            txtQuantity.Clear(); txtAmount.Clear(); txtUnitPrice.Clear(); txtUnit.Clear();
            txtTotalAmount.Text = "0.00"; lblAvailableQty.Text = "Available: 0";
            _orderItems.Clear(); _selectedSaleId = null;
            grpAllOrders.Text = "All Orders"; dgvAllOrders.ClearSelection();
            dateTimePicker1.Value = DateTime.Today;
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (DataRow r in _orderItems.Rows) total += r.Field<decimal>("Amount");
            txtTotalAmount.Text = total.ToString("0.00");
        }

        private int ParseAvailableQty()
        {
            var text = lblAvailableQty.Text?.Replace("Available:", "").Trim();
            return int.TryParse(text, out var val) ? val : 0;
        }

        private bool ValidateCustomer()
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            { MessageBox.Show("Customer name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            return true;
        }

        private void BtnBackDbrd_Click(object sender, EventArgs e)
        {
            this.Hide();
            var mf = Application.OpenForms.OfType<MainForm>().FirstOrDefault();
            if (mf != null) { mf.Show(); mf.BringToFront(); } else new MainForm().Show();
        }

        private void panel1_Paint(object sender, System.Windows.Forms.PaintEventArgs e) { }
    }
}
