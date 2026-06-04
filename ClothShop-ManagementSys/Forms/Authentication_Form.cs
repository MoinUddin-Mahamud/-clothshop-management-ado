using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ClothShop_ManagementSys.Forms
{
    

    public partial class Authentication_Form : Form
    {
        public Authentication_Form()
        {
            InitializeComponent();
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            var userName = textBoxUsrName.Text.Trim();
            var password = textBoxPass.Text;

            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string role = GetUserRole(userName, password);

            if (role != null)
            {
                // Save session info for use across the app
                Session.UserName = userName;
                Session.UserRole = role;

                var mainForm = new MainForm();
                mainForm.FormClosed += (s, args) => this.Close();
                this.Hide();
                mainForm.Show();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxPass.Clear();
                textBoxUsrName.Focus();
            }
        }

        private string GetUserRole(string userName, string plainPassword)
        {
            try
            {
                using (var conn = DataAccess.NewConnection())
                using (var cmd = new SqlCommand("sp_LoginUser", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserName", userName);
                    cmd.Parameters.AddWithValue("@PlainPassword", plainPassword);

                    var roleParam = cmd.Parameters.Add("@UserRole", System.Data.SqlDbType.NVarChar, 50);
                    roleParam.Direction = System.Data.ParameterDirection.Output;

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    return roleParam.Value as string; 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("New accounts are created by an Admin. Please contact your administrator.",
                "Sign Up", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
