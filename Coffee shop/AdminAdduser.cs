using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;
namespace Coffee_shop
{
    public partial class AdminAdduser : UserControl
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\C#\Coffee shop\Coffee shop\all_data.mdf"";Integrated Security=True");
        public AdminAdduser()
        {
            InitializeComponent();
            displayAdduserData();

        }
        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }
            displayAdduserData();
        }
        public void displayAdduserData()
        {
            AdminAdduserData usersData = new AdminAdduserData();
            List<AdminAdduserData> listData = usersData.usersListData();
            dataGridView1.DataSource = listData;
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void login_namelabel_Click(object sender, EventArgs e)
        {

        }
        public bool emptyFields()
        {
            if (adminAdduser_name.Text == "" || adminAdduser_pass.Text == "" || adminAdduser_role.Text == "" || adminAdduser_status.Text == ""
                || pictureView.Image == null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private void register_Click(object sender, EventArgs e)
        {
            if (emptyFields())
            {
                MessageBox.Show("Please fill in all fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (connect.State == ConnectionState.Closed)
                {
                    try
                    {
                        connect.Open();

                        string selectUsern = "SELECT * From tbUsers Where username = @usern";
                        using (SqlCommand checkUsers = new SqlCommand(selectUsern, connect))
                        {
                            checkUsers.Parameters.AddWithValue("@usern", adminAdduser_name.Text.Trim());
                            SqlDataAdapter adapter = new SqlDataAdapter(checkUsers);
                            DataTable table = new DataTable();
                            adapter.Fill(table);
                            if (table.Rows.Count >= 1)
                            {
                                string usern = adminAdduser_name.Text.Substring(0, 1).ToUpper() + adminAdduser_name.Text.Substring(1);
                                MessageBox.Show("Username " + usern + " is already taken.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                            }
                            else
                            {
                                string insertData = "INSERT INTO tbUsers (username, password, profile_image,role, status, date_reg) " +
                                    "VALUES (@usern, @passw,@profile_image, @role, @status, @dateReg)";
                                DateTime Today = DateTime.Now;
                                string path = Path.Combine(@"D:\C#\Coffee shop\Coffee shop\Users_Directory\" + adminAdduser_name.Text.Trim() + ".jpg");
                                string directoryPath = Path.GetDirectoryName(path);
                                if (!Directory.Exists(directoryPath))
                                {
                                    Directory.CreateDirectory(directoryPath);
                                }
                                File.Copy(pictureView.ImageLocation, path, true);

                                using (SqlCommand addUser = new SqlCommand(insertData, connect))
                                {
                                    addUser.Parameters.AddWithValue("@usern", adminAdduser_name.Text.Trim());
                                    addUser.Parameters.AddWithValue("@passw", adminAdduser_pass.Text.Trim());
                                    addUser.Parameters.AddWithValue("@profile_image", path);
                                    addUser.Parameters.AddWithValue("@role", adminAdduser_role.Text.Trim());
                                    addUser.Parameters.AddWithValue("@status", adminAdduser_status.Text.Trim());
                                    addUser.Parameters.AddWithValue("@dateReg", Today);

                                    addUser.ExecuteNonQuery();
                                    clearFields();
                                    MessageBox.Show("User Added Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    displayAdduserData();
                                }
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Connection Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        connect.Close();
                    }

                }
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void adminAdduser_importBt_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                string imagePath = "";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    imagePath = openFileDialog.FileName;
                    pictureView.ImageLocation = imagePath;
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private int id = 0;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dataGridView1.Rows.Count)
                return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            id = (int)row.Cells[0].Value;
            adminAdduser_name.Text = row.Cells[1].Value.ToString();
            adminAdduser_pass.Text = row.Cells[2].Value.ToString();
            adminAdduser_role.Text = row.Cells[3].Value.ToString();
            adminAdduser_status.Text = row.Cells[4].Value.ToString();
            string imagePath = row.Cells[5].Value.ToString();
            try
            {
                if (!string.IsNullOrEmpty(imagePath))
                {
                    pictureView.Image = Image.FromFile(imagePath);
                }
                else
                {
                    pictureView.Image = null; // or set a default image
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading image: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            

        }
        public void clearFields()
        {
            adminAdduser_name.Clear();
            adminAdduser_pass.Clear();
            adminAdduser_role.SelectedIndex = -1;
            adminAdduser_status.SelectedIndex = -1;
            pictureView.Image = null;
            id = 0;
        }
        private void adminAdduser_updateBt_Click(object sender, EventArgs e)
        {
            if (emptyFields())
            {
                MessageBox.Show("Please fill in all fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DialogResult dialog = MessageBox.Show("Are you sure you want to update this user?", "Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dialog == DialogResult.Yes)
                {
                    if (connect.State == ConnectionState.Closed)
                    {
                        try
                        {
                            connect.Open();
                            string updateData = "UPDATE tbUsers SET username = @usern, password = @passw, profile_image = @profile_image, role = @role, status = @status WHERE id = @id";
                            DateTime Today = DateTime.Now;
                            string path = Path.Combine(@"D:\C#\Coffee shop\Coffee shop\Users_Directory\" + adminAdduser_name.Text.Trim() + "-Update " + Today.ToString("MM-dd-yy hh-mm-ss") + ".jpg");
                            string directoryPath = Path.GetDirectoryName(path);
                            if (!Directory.Exists(directoryPath))
                            {
                                Directory.CreateDirectory(directoryPath);
                            }
                            File.Copy(pictureView.ImageLocation, path, true);
                            
                            using (SqlCommand cmd = new SqlCommand(updateData, connect))
                            {
                                cmd.Parameters.AddWithValue("@id", id);
                                cmd.Parameters.AddWithValue("@usern", adminAdduser_name.Text.Trim());
                                cmd.Parameters.AddWithValue("@passw", adminAdduser_pass.Text.Trim());
                                cmd.Parameters.AddWithValue("@profile_image", path);
                                cmd.Parameters.AddWithValue("@role", adminAdduser_role.Text.Trim());
                                cmd.Parameters.AddWithValue("@status", adminAdduser_status.Text.Trim());
                                cmd.ExecuteNonQuery();
                                clearFields();
                                MessageBox.Show("User Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                displayAdduserData();
                            }

                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Connection Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        finally
                        {
                            connect.Close();
                        }
                    }
                }

            }
        }

        private void adminAdduser_clearBt_Click(object sender, EventArgs e)
        {
            clearFields();
        }

        private void adminAdduser_deleteBt_Click(object sender, EventArgs e)
        {    
               DialogResult dialog = MessageBox.Show("Are you sure you want to delete this user?", "Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dialog == DialogResult.Yes)
                {
                    if (connect.State == ConnectionState.Closed)
                    {
                        try
                        {
                            connect.Open();

                            string deteteData = "DELETE FROM tbUsers WHERE id = @id";
                            using (SqlCommand cmd = new SqlCommand(deteteData, connect))
                            {
                                cmd.Parameters.AddWithValue("@id", id);
                                
                                cmd.ExecuteNonQuery();
                                clearFields();
                                MessageBox.Show("User Delete Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                displayAdduserData();
                            }

                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Connection Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
