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
    public partial class AdminAddProduct : UserControl
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\C#\Coffee shop\Coffee shop\all_data.mdf"";Integrated Security=True");
        public AdminAddProduct()
        {
            InitializeComponent();
            DisplayData();
        }
        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }
            DisplayData();
        }
        public void DisplayData()
        {
            AdminAddProductData productData = new AdminAddProductData();
            List<AdminAddProductData> ListData = productData.productsListData();

            dataGridView1.DataSource = ListData;
        }

        private void login_namelabel_Click(object sender, EventArgs e)
        {

        }
        public bool emptyField()
        {
            if (product_id.Text == "" || product_name.Text == "" || product_type.SelectedIndex == -1 || product_stock.Text == ""
                || product_status.SelectedIndex == -1 || product_pictureView == null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private void adminAdduser_addBt_Click(object sender, EventArgs e)
        {
            if (emptyField())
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
                        string selectProductID = "SELECT * FROM tbProducts Where prod_id = @prod_id";
                        using (SqlCommand cmd = new SqlCommand(selectProductID, connect))
                        {
                            cmd.Parameters.AddWithValue("@prod_id", product_id.Text.Trim());
                            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                            DataTable table = new DataTable();
                            adapter.Fill(table);
                            if (table.Rows.Count >= 1)
                            {
                                MessageBox.Show("Product ID already exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                string insertData = "Insert Into tbProducts (prod_id,prod_name,prod_type, prod_stock,prod_price, prod_status,prod_image,date_insert) " +
                                    "Values (@prod_id,@prod_name,@prod_type, @prod_stock,@prod_price, @prod_status,@prod_image,@date_insert)";
                                DateTime today = DateTime.Now;

                                string path = Path.Combine(@"D:\C#\Coffee shop\Coffee shop\Products_Directory\" + product_id.Text.Trim() + ".jpg");
                                string directoryPath = Path.GetDirectoryName(path);
                                if (!Directory.Exists(directoryPath))
                                {
                                    Directory.CreateDirectory(directoryPath);
                                }
                                File.Copy(product_pictureView.ImageLocation, path, true);

                                using (SqlCommand insertCmd = new SqlCommand(insertData, connect))
                                {
                                    insertCmd.Parameters.AddWithValue("@prod_id", product_id.Text.Trim());
                                    insertCmd.Parameters.AddWithValue("@prod_name", product_name.Text.Trim());
                                    insertCmd.Parameters.AddWithValue("@prod_type", product_type.Text.Trim());
                                    insertCmd.Parameters.AddWithValue("@prod_stock", product_stock.Text.Trim());
                                    insertCmd.Parameters.AddWithValue("@prod_price", product_price.Text.Trim());
                                    insertCmd.Parameters.AddWithValue("@prod_status", product_status.Text.Trim());
                                    insertCmd.Parameters.AddWithValue("@prod_image", path);
                                    insertCmd.Parameters.AddWithValue("@date_insert", today);
                                    insertCmd.ExecuteNonQuery();
                                    clearFields();
                                    MessageBox.Show("Product Added Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    DisplayData();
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

        private void product_image_Import_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog open = new OpenFileDialog();
                open.Filter = "Image Files(*.jpg; *.jpeg; *.png; *.gif; *.bmp)|*.jpg; *.jpeg; *.png; *.gif; *.bmp";
                string imagePath = "";
                if (open.ShowDialog() == DialogResult.OK)
                {
                    imagePath = open.FileName;
                    product_pictureView.ImageLocation = imagePath;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void clearFields()
        {
            product_id.Clear();
            product_name.Clear();
            product_type.SelectedIndex = -1;
            product_stock.Clear();
            product_price.Clear();
            product_status.SelectedIndex = -1;
            product_pictureView.Image = null;
        }

        private void adminAdduser_clearBt_Click(object sender, EventArgs e)
        {
            clearFields();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                product_id.Text = row.Cells[1].Value.ToString();
                product_name.Text = row.Cells[2].Value.ToString();
                product_type.Text = row.Cells[3].Value.ToString();
                product_stock.Text = row.Cells[5].Value.ToString();
                product_price.Text = row.Cells[4].Value.ToString();
                product_status.Text = row.Cells[6].Value.ToString();
                string imagepath = row.Cells[7].Value.ToString();
                try
                {
                    if (imagepath != null)
                    {
                        product_pictureView.ImageLocation = imagepath;
                    }
                    else
                    {
                        product_pictureView.Image = null;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Image Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void adminAdduser_updateBt_Click(object sender, EventArgs e)
        {
            if (emptyField())
            {
                MessageBox.Show("Please fill in all fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DialogResult dialog = MessageBox.Show("Are you sure you want to update this product?", "Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dialog == DialogResult.Yes)
                {
                    if (connect.State == ConnectionState.Closed)
                    {
                        try
                        {
                            connect.Open();
                            DateTime today = DateTime.Now;
                            string updateData = "Update tbProducts Set prod_name=@prod_name, prod_type=@prod_type, prod_stock=@prod_stock, " +
                                "prod_price=@prod_price, prod_status=@prod_status,date_update=@date_update, prod_image=@prod_image Where prod_id=@prod_id";
                            string path = Path.Combine(@"D:\C#\Coffee shop\Coffee shop\Products_Directory\" + product_id.Text.Trim() + "-Update "  +today.ToString("MM-dd-yy hh-mm-ss") + ".jpg");
                            string directoryPath = Path.GetDirectoryName(path);
             
                            if (!Directory.Exists(directoryPath))
                            {
                                Directory.CreateDirectory(directoryPath);
                            }
                            File.Copy(product_pictureView.ImageLocation, path, true);
                            
                            using (SqlCommand updateCmd = new SqlCommand(updateData, connect))
                            {
                                updateCmd.Parameters.AddWithValue("@prod_id", product_id.Text.Trim());
                                updateCmd.Parameters.AddWithValue("@prod_name", product_name.Text.Trim());
                                updateCmd.Parameters.AddWithValue("@prod_type", product_type.Text.Trim());
                                updateCmd.Parameters.AddWithValue("@prod_stock", product_stock.Text.Trim());
                                updateCmd.Parameters.AddWithValue("@prod_price", product_price.Text.Trim());
                                updateCmd.Parameters.AddWithValue("@prod_status", product_status.Text.Trim());
                                updateCmd.Parameters.AddWithValue("@date_update", today);
                                updateCmd.Parameters.AddWithValue("@prod_image", path);

                                updateCmd.ExecuteNonQuery();
                                clearFields();
                                MessageBox.Show("Product Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                DisplayData();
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
                else
                {
                    return;
                }


            }
        }

        private void adminAdduser_deleteBt_Click(object sender, EventArgs e)
        {
            DialogResult dialog = MessageBox.Show("Are you sure you want to delete this product?", "delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialog == DialogResult.Yes)
            {
                if (connect.State == ConnectionState.Closed)
                {
                    try
                    {
                        connect.Open();
                        string updateData = "Update tbProducts Set date_delete=@date_delete Where prod_id=@prod_id";
                        string path = Path.Combine(@"D:\C#\Coffee shop\Coffee shop\Products_Directory\" + product_id.Text.Trim() + ".jpg");
                        string directoryPath = Path.GetDirectoryName(path);
                        if (!Directory.Exists(directoryPath))
                        {
                            Directory.CreateDirectory(directoryPath);
                        }
                        File.Copy(product_pictureView.ImageLocation, path, true);
                        DateTime today = DateTime.Now;
                        using (SqlCommand updateCmd = new SqlCommand(updateData, connect))
                        {
                            updateCmd.Parameters.AddWithValue("@prod_id", product_id.Text.Trim());
                            
                            updateCmd.Parameters.AddWithValue("@date_delete", today);
                            

                            updateCmd.ExecuteNonQuery();
                            clearFields();
                            MessageBox.Show("Product Deleted Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DisplayData();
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
