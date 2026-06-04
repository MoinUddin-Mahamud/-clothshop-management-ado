using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ClothShop_ManagementSys.Forms
{
    public partial class CustomerForm : Form
    {
        private int? _selectedCustomerId;

        public CustomerForm()
        {
            InitializeComponent();
            Load += CustomerForm_Load;
            btnAdd.Click    += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click  += BtnClear_Click;
            dgViewRenters.CellClick += DgViewRenters_CellClick;
            btnLogOut.Click   += (s, e) => this.Close();
            btnBackDbrd.Click += BtnBackDbrd_Click;
        }

        private void CustomerForm_Load(object sender, EventArgs e) { ApplySmartUi(); RefreshCustomers(); }

        private void ApplySmartUi()
        {
            dgViewRenters.BackgroundColor = Color.White;
            dgViewRenters.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgViewRenters.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 45, 62);
            dgViewRenters.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgViewRenters.EnableHeadersVisualStyles = false;
            dgViewRenters.DefaultCellStyle.SelectionBackColor = Color.FromArgb(227, 242, 253);
        }

        private void RefreshCustomers()
        {
            var dt = DataAccess.Query("SELECT CustomerId, CustomerName, Phone, Email, [Address], CreatedAt FROM Customer ORDER BY CustomerId DESC");
            dgViewRenters.DataSource = dt;
            dgViewRenters.ClearSelection();
            _selectedCustomerId = null;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;
            DataAccess.Execute("INSERT INTO Customer (CustomerName, Phone, Email, [Address]) VALUES (@name, @phone, @email, @address)",
                new SqlParameter("@name",    txtBxRnterName.Text.Trim()),
                new SqlParameter("@phone",   txtBoxPhnNum.Text.Trim()),
                new SqlParameter("@email",   string.IsNullOrWhiteSpace(txtBoxEmail.Text) ? (object)DBNull.Value : txtBoxEmail.Text.Trim()),
                new SqlParameter("@address", txtBoxAdress.Text.Trim()));
            RefreshCustomers(); ClearInputs();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedCustomerId == null) { MessageBox.Show("Select a customer to update.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (!ValidateInputs()) return;
            DataAccess.Execute("UPDATE Customer SET CustomerName=@name, Phone=@phone, Email=@email, [Address]=@address, UpdatedAt=GETDATE() WHERE CustomerId=@id",
                new SqlParameter("@name",    txtBxRnterName.Text.Trim()),
                new SqlParameter("@phone",   txtBoxPhnNum.Text.Trim()),
                new SqlParameter("@email",   string.IsNullOrWhiteSpace(txtBoxEmail.Text) ? (object)DBNull.Value : txtBoxEmail.Text.Trim()),
                new SqlParameter("@address", txtBoxAdress.Text.Trim()),
                new SqlParameter("@id",      _selectedCustomerId.Value));
            RefreshCustomers(); ClearInputs();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedCustomerId == null) { MessageBox.Show("Select a customer to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (MessageBox.Show("Delete selected customer?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { DataAccess.Execute("DELETE FROM Customer WHERE CustomerId=@id", new SqlParameter("@id", _selectedCustomerId.Value)); RefreshCustomers(); ClearInputs(); }
        }

        private void BtnClear_Click(object sender, EventArgs e) => ClearInputs();

        private void ClearInputs()
        {
            txtBxRnterName.Clear(); txtBoxPhnNum.Clear(); txtBoxEmail.Clear();
            txtBoxAdress.Clear(); dateTimePicker1.Value = DateTime.Now;
            _selectedCustomerId = null;
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtBxRnterName.Text))
            { MessageBox.Show("Customer name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            return true;
        }

        private void DgViewRenters_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgViewRenters.Rows[e.RowIndex];
            _selectedCustomerId  = Convert.ToInt32(row.Cells["CustomerId"].Value);
            txtBxRnterName.Text  = row.Cells["CustomerName"].Value?.ToString();
            txtBoxPhnNum.Text    = row.Cells["Phone"].Value?.ToString();
            txtBoxEmail.Text     = row.Cells["Email"].Value?.ToString();
            txtBoxAdress.Text    = row.Cells["Address"].Value?.ToString();
            if (row.Cells["CreatedAt"].Value is DateTime dt) dateTimePicker1.Value = dt;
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
