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

namespace Coffee_shop
{
    public partial class SigninForm : Form
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\C#\Coffee shop\Coffee shop\all_data.mdf"";Integrated Security=True");
        public SigninForm()
        {
            InitializeComponent();
        }

        private void register_signin_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void login_showpass_CheckedChanged(object sender, EventArgs e)
        {
            login_pass.PasswordChar = login_showpass.Checked ? '\0' : '*';
        }
        public bool emptyFields()
        {
            if (login_name.Text == "" || login_pass.Text == "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private void login_bt_Click(object sender, EventArgs e)
        {
            if (emptyFields())
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                if (connect.State == ConnectionState.Closed)
                {
                    try
                    {
                        connect.Open();
                        string selectAccount = "SELECT Count(*) From tbUsers Where username = @usern AND password = @passw And status = @status";
                        using (SqlCommand checkAccount = new SqlCommand(selectAccount, connect))
                        {
                            checkAccount.Parameters.AddWithValue("@usern", login_name.Text.Trim());
                            checkAccount.Parameters.AddWithValue("@passw", login_pass.Text.Trim());
                            checkAccount.Parameters.AddWithValue("@status", "Active");

                            int rowCount = (int)checkAccount.ExecuteScalar();

                            if (rowCount > 0)
                            {
                                string getRoleQuery = "SELECT role FROM tbUsers WHERE username = @usern AND password = @passw";
                                using (SqlCommand getRoleCmd = new SqlCommand(getRoleQuery, connect))
                                {
                                    getRoleCmd.Parameters.AddWithValue("@usern", login_name.Text.Trim());
                                    getRoleCmd.Parameters.AddWithValue("@passw", login_pass.Text.Trim());
                                    getRoleCmd.Parameters.AddWithValue("@status", "Active");
                                    string role = (string)getRoleCmd.ExecuteScalar();

                                    MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    if (role == "Admin")
                                    {
                                        AdminMainForm adminMainForm = new AdminMainForm();
                                        adminMainForm.Show();
                                        this.Hide();
                                    }
                                    else if (role == "Cashier")
                                    {
                                        CashierMainForm cashierMainForm = new CashierMainForm();
                                        cashierMainForm.Show();
                                        this.Hide();
                                    }
                                }
                            }

                            else
                            {
                                MessageBox.Show("Invalid username or password, or account is inactive.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Connection Failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        connect.Close();

                    }
                }

            }
        }

        private void SigninForm_Load(object sender, EventArgs e)
        {

        }
    }
}
