using ClothShop_ManagementSys.Forms;
using ClothShop_ManagementSys.Reports;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ClothShop_ManagementSys
{
    // Dashboard — Crystal Reports used for all report menu items
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            HookMenu();
            this.Text = $"ClothShop — {Session.UserName} ({Session.UserRole})";
        }

        private void HookMenu()
        {
            categoryToolStripMenuItem.Click       += (s, e) => new CategoryForm().Show();
            productToolStripMenuItem.Click        += (s, e) => new ProductForm().Show();
            customerToolStripMenuItem.Click       += (s, e) => new CustomerForm().Show();
            orderEntryToolStripMenuItem.Click     += (s, e) => new OrderManagement().Show();
            salesReportsToolStripMenuItem.Click   += (s, e) => new MyReport("Sales").Show();
            stockReportsToolStripMenuItem.Click   += (s, e) => new MyReport("Stock").Show();
            customerReportToolStripMenuItem.Click += (s, e) => new MyReport("Customer").Show();
            exiMenuStrip.Click += (s, e) => Application.Exit();
            btnLogOut.Click += BtnLogOut_Click;
        }

        private void BtnLogOut_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to log out?", "Log Out",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Session.Clear();
                this.Hide();
                var auth = Application.OpenForms.OfType<Authentication_Form>().FirstOrDefault();
                if (auth != null) auth.Show();
                else new Authentication_Form().Show();
            }
        }
    }
}
