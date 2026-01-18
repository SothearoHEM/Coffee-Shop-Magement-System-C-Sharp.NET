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
    public partial class AdminDashboard : UserControl
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\C#\Coffee shop\Coffee shop\all_data.mdf"";Integrated Security=True");
        public AdminDashboard()
        {
            InitializeComponent();
            displayTotalCashier();
            displayTotalCustomers();
            displayTodayIncome();
            displayTotalIncome();
        }
        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }
            displayTotalCashier();
            displayTotalCustomers();
            displayTodayIncome();
            displayTotalIncome();
        }
        public void displayTotalCashier()
        {
            if (connect.State == ConnectionState.Closed)
            {
                try
                {
                    connect.Open();
                    string selectData = " Select Count(*) From tbUsers Where role = @role And status = @status ";
                    using (SqlCommand command = new SqlCommand(selectData, connect))
                    {
                        command.Parameters.AddWithValue("@role", "Cashier");
                        command.Parameters.AddWithValue("@status", "Active");

                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            int count = Convert.ToInt32(reader[0]);
                            total_cashier.Text = count.ToString();
                        }
                        reader.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Connection Error: " + ex, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    connect.Close();
                }
            }
        }
        public void displayTotalCustomers()
        {
            if (connect.State == ConnectionState.Closed)
            {
                try
                {
                    connect.Open();
                    string selectData = " Select Count (id) From tbCustomers ";
                    using (SqlCommand command = new SqlCommand(selectData, connect))
                    {

                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            int count = Convert.ToInt32(reader[0]);
                            total_customer.Text = count.ToString();
                        }
                        reader.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Connection Error: " + ex, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    connect.Close();
                }
            }
        }
        public void displayTodayIncome()
        {
            if (connect.State == ConnectionState.Closed)
            {
                try
                {
                    connect.Open();
                    // Compare only the date part, not the time
                    string selectData = "SELECT SUM(total_price) FROM tbCustomers WHERE CAST([date] AS DATE) = @date";
                    using (SqlCommand command = new SqlCommand(selectData, connect))
                    {
                        command.Parameters.AddWithValue("@date", DateTime.Today);
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            decimal sum = 0;
                            if (reader[0] != DBNull.Value)
                                sum = Convert.ToDecimal(reader[0]);
                            today_income.Text = "$" + sum.ToString("0.00");
                        }
                        reader.Close();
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
        public void displayTotalIncome()
        {
            if (connect.State == ConnectionState.Closed)
            {
                try
                {
                    connect.Open();
                    string selectData = " Select Sum(total_price) From tbCustomers ";
                    using (SqlCommand command = new SqlCommand(selectData, connect))
                    {

                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            int count = Convert.ToInt32(reader[0]);
                            total_income.Text = "$" + count.ToString("0.00");
                        }
                        reader.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Connection Error: " + ex, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    connect.Close();
                }
            }
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void total_income_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
