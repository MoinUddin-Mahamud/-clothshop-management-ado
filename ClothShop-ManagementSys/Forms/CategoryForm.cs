using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ClothShop_ManagementSys.Forms
{
    public partial class CategoryForm : Form
    {
        private int? _selectedCategoryId;

        public CategoryForm()
        {
            InitializeComponent();
            Load += CategoryForm_Load;
            dgvCategories.CellClick += DgvCategories_CellClick;
            btnSave.Click += BtnSave_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;
            btnLogOut.Click += (s, e) => this.Close();
            btnBackDbrd.Click += BtnBackDbrd_Click;
        }

        private void CategoryForm_Load(object sender, EventArgs e)
        {
            RefreshCategories();
            ApplySmartUi();
        }

        private void ApplySmartUi()
        {
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.BackgroundColor = Color.White;
            dgvCategories.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 45, 62);
            dgvCategories.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCategories.EnableHeadersVisualStyles = false;
            dgvCategories.DefaultCellStyle.SelectionBackColor = Color.FromArgb(227, 242, 253);
            dgvCategories.DefaultCellStyle.SelectionForeColor = Color.FromArgb(33, 45, 62);

            StyleButton(btnSave, Color.FromArgb(56, 142, 60));
            StyleButton(btnUpdate, Color.FromArgb(33, 150, 243));
            StyleButton(btnDelete, Color.FromArgb(230, 76, 60));
        }

        private void StyleButton(Button btn, Color backColor)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        }

        private void RefreshCategories()
        {
            var dt = DataAccess.Query("SELECT CategoryId, CategoryName, [Description] FROM ClothCategory ORDER BY CategoryId DESC");
            dgvCategories.DataSource = dt;
            dgvCategories.ClearSelection();
            _selectedCategoryId = null;
        }

        private void ClearInputs()
        {
            txtCategoryName.Clear();
            txtDescription.Clear();
            _selectedCategoryId = null;
        }

        private void DgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvCategories.Rows[e.RowIndex];
            _selectedCategoryId = Convert.ToInt32(row.Cells["CategoryId"].Value);
            txtCategoryName.Text = row.Cells["CategoryName"].Value?.ToString();
            txtDescription.Text = row.Cells["Description"].Value?.ToString();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Category name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataAccess.Execute(
                "INSERT INTO ClothCategory (CategoryName, [Description]) VALUES (@name, @desc)",
                new SqlParameter("@name", txtCategoryName.Text.Trim()),
                new SqlParameter("@desc", txtDescription.Text.Trim()));

            RefreshCategories();
            ClearInputs();
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedCategoryId == null)
            {
                MessageBox.Show("Select a category to update.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Category name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataAccess.Execute(
                "UPDATE ClothCategory SET CategoryName=@name, [Description]=@desc WHERE CategoryId=@id",
                new SqlParameter("@name", txtCategoryName.Text.Trim()),
                new SqlParameter("@desc", txtDescription.Text.Trim()),
                new SqlParameter("@id", _selectedCategoryId.Value));

            RefreshCategories();
            ClearInputs();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedCategoryId == null)
            {
                MessageBox.Show("Select a category to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Delete selected category?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DataAccess.Execute(
                    "DELETE FROM ClothCategory WHERE CategoryId=@id",
                    new SqlParameter("@id", _selectedCategoryId.Value));

                RefreshCategories();
                ClearInputs();
            }
        }


        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void BtnBackDbrd_Click(object sender, EventArgs e)
        {
            this.Hide();
            var mainForm = Application.OpenForms.OfType<MainForm>().FirstOrDefault();
            if (mainForm != null)
            {
                mainForm.Show();
                mainForm.BringToFront();
            }
            else
            {
                mainForm = new MainForm();
                mainForm.Show();
            }
        }
    }
}
