using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Coffee_shop
{
    public partial class RegisterForm : Form
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\C#\Coffee shop\Coffee shop\all_data.mdf"";Integrated Security=True");
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void register_signin_Click(object sender, EventArgs e)
        {
            SigninForm signinForm = new SigninForm();
            signinForm.Show();
            this.Hide();
        }

        private void register_showpass_CheckedChanged(object sender, EventArgs e)
        {
            register_pass.PasswordChar = register_showpass.Checked ? '\0' : '*';
            register_com_pass.PasswordChar = register_showpass.Checked ? '\0' : '*';
        }
        public bool emptyFields()
        {
            if(register_name.Text == "" || register_pass.Text == "" || register_com_pass.Text == "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private void register_bt_Click(object sender, EventArgs e)
        {
            if(emptyFields())
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                if(connect.State == ConnectionState.Closed)
                {
                    try
                    {
                        connect.Open();
                        string selectUsername = "SELECT * From tbUsers Where username = @usern";
                        using (SqlCommand checkUsername = new SqlCommand(selectUsername, connect))
                        {
                            checkUsername.Parameters.AddWithValue("@usern", register_name.Text.Trim());

                            SqlDataAdapter adapter = new SqlDataAdapter(checkUsername);
                            DataTable table = new DataTable();
                            adapter.Fill(table);
                            if (table.Rows.Count >= 1)
                            {
                                string usern = register_name.Text.Substring(0,1) .ToUpper() + register_name.Text.Substring(1);
                                MessageBox.Show("Username already exists. Please choose a different username.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            }
                            else if(register_pass.Text != register_com_pass.Text)
                            {
                                MessageBox.Show("Passwords do not match. Please re-enter your password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else if (register_pass.Text.Length < 8)
                            {
                                MessageBox.Show("Password must be at least 8 characters long.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                string insertData = "INSERT INTO tbUsers(username, password, profile_image, role, status, date_reg) " +
                                    "VALUES (@usern,@pass,@image,@role,@status,@date)";
                                DateTime today = DateTime.Today;
                                using (SqlCommand insertCommand = new SqlCommand(insertData, connect))
                                {
                                    insertCommand.Parameters.AddWithValue("@usern", register_name.Text.Trim());
                                    insertCommand.Parameters.AddWithValue("@pass", register_pass.Text.Trim());
                                    insertCommand.Parameters.AddWithValue("@image", "");
                                    insertCommand.Parameters.AddWithValue("@role", "Cashier");
                                    insertCommand.Parameters.AddWithValue("@status", "Active");
                                    insertCommand.Parameters.AddWithValue("@date", today);
                                    insertCommand.ExecuteNonQuery();

                                    MessageBox.Show("Registration successful! You can now log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    SigninForm signinForm = new SigninForm();
                                    signinForm.Show();
                                    this.Hide();

                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Connection failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    finally
                    {
                        connect.Close();
                    }
                }
            }
        }
    }
}
