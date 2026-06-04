using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ClothShop_ManagementSys.Forms
{
    // Product CRUD — images stored as filename only, works on any machine
    public partial class ProductForm : Form
    {
        private int? _selectedProductId;
        private static readonly string ImagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

        public ProductForm()
        {
            InitializeComponent();
            Load += ProductForm_Load;
            btnSave.Click        += BtnSave_Click;
            btnUpdate.Click      += BtnUpdate_Click;
            btnDelete.Click      += BtnDelete_Click;
            btnClear.Click       += BtnClear_Click;
            btnBrowseImage.Click += BtnBrowseImage_Click;
            dgvProducts.CellClick += DgvProducts_CellClick;
            btnLogOut.Click   += (s, e) => this.Close();
            btnBackDbrd.Click += BtnBackDbrd_Click;
            Directory.CreateDirectory(ImagesFolder);
        }

        private void ProductForm_Load(object sender, EventArgs e) { ApplySmartUi(); LoadCategories(); LoadProducts(); }

        private void ApplySmartUi()
        {
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 45, 62);
            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProducts.EnableHeadersVisualStyles = false;
        }

        private void LoadCategories()
        {
            var dt = DataAccess.Query("SELECT CategoryId, CategoryName FROM ClothCategory ORDER BY CategoryName");
            cmbCategory.DataSource = dt; cmbCategory.DisplayMember = "CategoryName"; cmbCategory.ValueMember = "CategoryId";
        }

        private void LoadProducts()
        {
            var dt = DataAccess.Query(@"SELECT p.ProductId, p.ProductName, p.Size, p.Color, p.UnitPrice, p.StockQty,
                p.ProductImage, c.CategoryName, p.CategoryId FROM ClothProduct p
                INNER JOIN ClothCategory c ON p.CategoryId = c.CategoryId ORDER BY p.ProductId DESC");
            dgvProducts.DataSource = dt; dgvProducts.ClearSelection(); _selectedProductId = null;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out decimal price, out int qty)) return;
            string img = CopyImageToFolder();
            DataAccess.Execute("INSERT INTO ClothProduct (ProductName, Size, Color, UnitPrice, StockQty, ProductImage, CategoryId) VALUES (@name,@size,@color,@price,@qty,@img,@cat)",
                new SqlParameter("@name", txtProductName.Text.Trim()), new SqlParameter("@size", GetSelectedSize()),
                new SqlParameter("@color", txtBoxColor.Text.Trim()), new SqlParameter("@price", price),
                new SqlParameter("@qty", qty), new SqlParameter("@img", (object)img ?? DBNull.Value),
                new SqlParameter("@cat", (int)cmbCategory.SelectedValue));
            LoadProducts(); ClearInputs();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedProductId == null) { MessageBox.Show("Select a product to update.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (!ValidateInputs(out decimal price, out int qty)) return;
            string img = CopyImageToFolder();
            DataAccess.Execute("UPDATE ClothProduct SET ProductName=@name,Size=@size,Color=@color,UnitPrice=@price,StockQty=@qty,ProductImage=@img,CategoryId=@cat,UpdatedAt=GETDATE() WHERE ProductId=@id",
                new SqlParameter("@name", txtProductName.Text.Trim()), new SqlParameter("@size", GetSelectedSize()),
                new SqlParameter("@color", txtBoxColor.Text.Trim()), new SqlParameter("@price", price),
                new SqlParameter("@qty", qty), new SqlParameter("@img", (object)img ?? DBNull.Value),
                new SqlParameter("@cat", (int)cmbCategory.SelectedValue), new SqlParameter("@id", _selectedProductId.Value));
            LoadProducts(); ClearInputs();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedProductId == null) { MessageBox.Show("Select a product to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (MessageBox.Show("Delete selected product?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { DataAccess.Execute("DELETE FROM ClothProduct WHERE ProductId=@id", new SqlParameter("@id", _selectedProductId.Value)); LoadProducts(); ClearInputs(); }
        }

        private void BtnClear_Click(object sender, EventArgs e) => ClearInputs();

        private void BtnBrowseImage_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog { Filter = "Images|*.png;*.jpg;*.jpeg;*.gif;*.bmp" })
                if (ofd.ShowDialog() == DialogResult.OK)
                { pbProductImage.Image = Image.FromFile(ofd.FileName); pbProductImage.Tag = ofd.FileName; }
        }

        private string CopyImageToFolder()
        {
            var tag = pbProductImage.Tag?.ToString();
            if (string.IsNullOrEmpty(tag)) return null;
            if (Path.IsPathRooted(tag))
            {
                string fileName = Path.GetFileName(tag);
                string dest = Path.Combine(ImagesFolder, fileName);
                if (!File.Exists(dest)) File.Copy(tag, dest, false);
                pbProductImage.Tag = fileName;
                return fileName;
            }
            return tag;
        }

        private void DgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvProducts.Rows[e.RowIndex];
            _selectedProductId  = Convert.ToInt32(row.Cells["ProductId"].Value);
            txtProductName.Text = row.Cells["ProductName"].Value?.ToString();
            txtBoxColor.Text    = row.Cells["Color"].Value?.ToString();
            txtUnitPrice.Text   = row.Cells["UnitPrice"].Value?.ToString();
            txtQuantity.Text    = row.Cells["StockQty"].Value?.ToString();
            var size = row.Cells["Size"].Value?.ToString();
            radbtnS.Checked = string.Equals(size, "S", StringComparison.OrdinalIgnoreCase);
            radBtnM.Checked = string.Equals(size, "M", StringComparison.OrdinalIgnoreCase);
            radBtnL.Checked = string.Equals(size, "L", StringComparison.OrdinalIgnoreCase);
            if (row.Cells["CategoryId"].Value != null) cmbCategory.SelectedValue = row.Cells["CategoryId"].Value;
            var imgFile = row.Cells["ProductImage"].Value?.ToString();
            pbProductImage.Tag = imgFile;
            if (!string.IsNullOrWhiteSpace(imgFile))
            { string fullPath = Path.Combine(ImagesFolder, imgFile); pbProductImage.Image = File.Exists(fullPath) ? Image.FromFile(fullPath) : null; }
            else pbProductImage.Image = null;
        }

        private void ClearInputs()
        {
            txtProductName.Clear(); txtBoxColor.Clear(); txtUnitPrice.Clear(); txtQuantity.Clear();
            radbtnS.Checked = true; pbProductImage.Image = null; pbProductImage.Tag = null;
            _selectedProductId = null;
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
        }

        private bool ValidateInputs(out decimal price, out int qty)
        {
            price = 0; qty = 0;
            if (string.IsNullOrWhiteSpace(txtProductName.Text)) { MessageBox.Show("Product name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (cmbCategory.SelectedValue == null) { MessageBox.Show("Please choose a category.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (!decimal.TryParse(txtUnitPrice.Text, out price) || price < 0) { MessageBox.Show("Enter a valid unit price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (!int.TryParse(txtQuantity.Text, out qty) || qty < 0) { MessageBox.Show("Enter a valid quantity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            return true;
        }

        private string GetSelectedSize()
        {
            if (radbtnS.Checked) return "S";
            if (radBtnM.Checked) return "M";
            if (radBtnL.Checked) return "L";
            return null;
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
