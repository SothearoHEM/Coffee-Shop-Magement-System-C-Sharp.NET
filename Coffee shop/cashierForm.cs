using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;    
//using System.Data.SqlClient;
using System.Drawing.Printing;

namespace Coffee_shop
{
    public partial class cashierForm : UserControl
    {
        public static int getCusID;
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\C#\Coffee shop\Coffee shop\all_data.mdf"";Integrated Security=True");
        public cashierForm()
        {
            InitializeComponent();
            DisplayAvailableProducts();
            DisplayOrders();
            DisplayTotalPrice();
        }
        public void refreshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refreshData);
                return;
            }
            DisplayAvailableProducts();
            DisplayOrders();
            DisplayTotalPrice();
        }

        private void domainUpDown1_SelectedItemChanged(object sender, EventArgs e)
        {

        }

        private void product_name_TextChanged(object sender, EventArgs e)
        {

        }
        public void DisplayAvailableProducts()
        {
            AdminAddProductData productData = new AdminAddProductData();
            List<AdminAddProductData> ListData = productData.availableProductsData();
            menuTable.DataSource = ListData;
        }

        private int idGen = 0;
        private bool isNewOrder = true;

        private void cashier_addbt_Click(object sender, EventArgs e)
        {
            // Only generate a new ID for a new order
            if (isNewOrder)
            {
                idGenrator();
                isNewOrder = false;
            }

            if (cashier_type.SelectedIndex == -1 || cashier_productID.SelectedIndex == -1 || cashier_productName.Text == "" || cashier_productPrice.Text == "" || cashier_qty.Value == 0)
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (connect.State == ConnectionState.Closed)
                {
                    try
                    {
                        float getPrice = 0;
                        connect.Open();
                        string selectOrder = "SELECT * FROM tbProducts WHERE prod_id = @prodId";
                        using (SqlCommand cmdSelect = new SqlCommand(selectOrder, connect))
                        {
                            cmdSelect.Parameters.AddWithValue("@prodId", cashier_productID.Text.Trim());
                            using (SqlDataReader reader = cmdSelect.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    object priceObj = reader["prod_price"];
                                    if (priceObj != DBNull.Value)
                                    {
                                        getPrice = Convert.ToSingle(priceObj);
                                    }
                                }
                            }
                        }
                        string insertOrder = "INSERT INTO tbOrders (customer_id, prod_id,prod_name,prod_type, qty ,prod_price, order_date) " +
                            "VALUES (@customerId, @prodId,@prod_name,@prod_type ,@qty, @prodPrice, @orderDate)";
                        DateTime today = DateTime.Now;
                        using (SqlCommand cmd = new SqlCommand(insertOrder, connect))
                        {
                            cmd.Parameters.AddWithValue("@customerId", idGen);
                            cmd.Parameters.AddWithValue("@prodId", cashier_productID.Text.Trim());
                            cmd.Parameters.AddWithValue("@prod_name", cashier_productName.Text.Trim());
                            cmd.Parameters.AddWithValue("@prod_type", cashier_type.Text.Trim());
                            float totalPrice = getPrice * (float)cashier_qty.Value;
                            cmd.Parameters.AddWithValue("@qty", cashier_qty.Value);
                            cmd.Parameters.AddWithValue("@prodPrice", totalPrice);
                            cmd.Parameters.AddWithValue("@orderDate", today);

                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Order Added Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DisplayOrders();
                            DisplayTotalPrice();
                            ClearFields();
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
        private void idGenrator()
        {
            int newId = 1;
            using (SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\C#\Coffee shop\Coffee shop\all_data.mdf"";Integrated Security=True"))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT MAX(customer_id) FROM tbOrders";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value && result != null)
                        {
                            int maxId = Convert.ToInt32(result);
                            newId = maxId + 1;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            idGen = newId;
            //MessageBox.Show("ID: " + idGen);
            getCusID = idGen;
        }

        private void cashier_type_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Ensure cashier_productID is a ComboBox or ListBox, not a TextBox
            cashier_productID.Items.Clear();
            cashier_productName.Text = "";
            cashier_productPrice.Text = "";
            string? selectValue = cashier_type.SelectedItem as string;
            if (!string.IsNullOrEmpty(selectValue))
            {
                try
                {
                    if (connect.State == ConnectionState.Closed)
                        connect.Open();

                    string selectData = $"SELECT prod_id FROM tbProducts WHERE prod_type = @prodType And prod_status='Available' And date_delete Is Null";
                    using (SqlCommand cmd = new SqlCommand(selectData, connect))
                    {
                        cmd.Parameters.AddWithValue("@prodType", selectValue);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string? value = reader["prod_id"]?.ToString();
                                if (!string.IsNullOrEmpty(value))
                                    cashier_productID.Items.Add(value);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (connect.State == ConnectionState.Open)
                        connect.Close();
                }
            }
        }

        private void cashier_productID_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Use nullable string and null check to avoid CS8600
            string? selectValue = cashier_productID.SelectedItem as string;
            if (!string.IsNullOrEmpty(selectValue))
            {
                using (SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\C#\Coffee shop\Coffee shop\all_data.mdf"";Integrated Security=True"))
                {
                    try
                    {
                        conn.Open();
                        string query = "SELECT prod_name, prod_price FROM tbProducts WHERE prod_id = @prodID AND date_delete Is Null";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@prodID", selectValue);
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    cashier_productName.Text = reader["prod_name"].ToString();
                                    cashier_productPrice.Text = reader["prod_price"].ToString();
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                cashier_productName.Text = "";
                cashier_productPrice.Text = "";
            }
        }
        public void DisplayOrders()
        {
            CasshierOrderData orderData = new CasshierOrderData();
            List<CasshierOrderData> listData = orderData.ordersListData();
            orderTable.DataSource = listData;
        }
        public void ClearFields()
        {
            cashier_type.SelectedIndex = -1;
            cashier_productID.Items.Clear();
            cashier_productName.Text = "";
            cashier_productPrice.Text = "";
            cashier_qty.Value = 0;
        }
        private float totalPrice = 0;
        public void DisplayTotalPrice()
        {
            float totalPrice = 0;

            // Use the current session's customer_id (idGen) for the sum
            int currentId = idGen;

            // Defensive: If no orders have been added, don't show a price
            if (currentId <= 0)
            {
                display_total_price.Text = "0.00";
                return;
            }

            try
            {
                if (connect.State == ConnectionState.Closed)
                    connect.Open();

                string sumQuery = "SELECT SUM(prod_price) FROM tbOrders WHERE customer_id = @customerId AND delete_order IS NULL";
                using (var cmd = new SqlCommand(sumQuery, connect))
                {
                    cmd.Parameters.AddWithValue("@customerId", currentId);
                    object sumResult = cmd.ExecuteScalar();
                    if (sumResult != null && sumResult != DBNull.Value && float.TryParse(sumResult.ToString(), out float result))
                    {
                        totalPrice = result;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connect.State == ConnectionState.Open)
                    connect.Close();
            }
            display_total_price.Text = totalPrice.ToString("0.00");
        }
        private void cashier_productName_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cashier_clearbt_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // Call this when you want to start a new order (e.g. after payment or clear)
        public void StartNewOrder()
        {
            isNewOrder = true;
            idGen = 0;
            getCusID = 0;
            ClearFields();
        }

        private void cashier_amount_KeyDown(object sender, KeyEventArgs e)
        {
            display_change.Text = "0.00";
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    float getAmount = 0;
                    float orderTotal = 0;

                    // Try to parse the amount entered
                    if (!float.TryParse(cashier_amount.Text, out getAmount))
                    {
                        MessageBox.Show("Please enter a valid amount.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        cashier_amount.Text = "";
                        display_change.Text = "0.00";
                        return;
                    }

                    // Always get the latest total from the display
                    if (!float.TryParse(display_total_price.Text, out orderTotal))
                    {
                        orderTotal = 0;
                    }

                    float getChange = getAmount - orderTotal;

                    if (getChange < 0)
                    {
                        display_change.Text = "0.00";
                        MessageBox.Show("Insufficient amount.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        display_change.Text = getChange.ToString("0.00");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cashier_amount.Text = "";
                    display_change.Text = "0.00";
                }
            }
        }

        private void cashier_paybt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cashier_amount.Text) || orderTable.Rows.Count == 0)
            {
                MessageBox.Show("No orders to process or amount is empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Are you sure to process the payment?", "Confirm Payment", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (connect.State == ConnectionState.Closed)
                {
                    try
                    {
                        connect.Open();

                        // Use the current order's customer_id (getCusID)
                        int customerId = getCusID;

                        // Get the latest total price for this order
                        float orderTotal = 0;
                        string sumQuery = "SELECT SUM(prod_price) FROM tbOrders WHERE customer_id = @customerId AND delete_order IS NULL";
                        using (var cmdSum = new SqlCommand(sumQuery, connect))
                        {
                            cmdSum.Parameters.AddWithValue("@customerId", customerId);
                            object sumResult = cmdSum.ExecuteScalar();
                            if (sumResult != null && sumResult != DBNull.Value && float.TryParse(sumResult.ToString(), out float result))
                            {
                                orderTotal = result;
                            }
                        }

                        // Insert payment record
                        string insertdata = "INSERT INTO tbCustomers (customer_id, total_price, amount, change, date) " +
                            "VALUES (@customerId, @totalPrice, @amountPaid, @change, @paymentDate)";
                        DateTime today = DateTime.Now;
                        using (SqlCommand cmd = new SqlCommand(insertdata, connect))
                        {
                            cmd.Parameters.AddWithValue("@customerId", customerId);
                            cmd.Parameters.AddWithValue("@totalPrice", orderTotal);
                            cmd.Parameters.AddWithValue("@amountPaid", float.Parse(cashier_amount.Text));
                            cmd.Parameters.AddWithValue("@change", float.Parse(display_change.Text));
                            cmd.Parameters.AddWithValue("@paymentDate", today);
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Payment Processed Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

               
                        // Reset for new order
                        StartNewOrder();
                        DisplayOrders();
                        //DisplayTotalPrice();
                        cashier_amount.Text = "";
                        display_change.Text = "0.00";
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
            DisplayTotalPrice();
        }
        private int rowIndex = 0;
        private void cashier_receiptbt_Click(object sender, EventArgs e)
        {
            printDocument1.PrintPage += new PrintPageEventHandler(printDocument1_PrintPage);
            printDocument1.BeginPrint += new PrintEventHandler(printDocument1_BeginPrint);

            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_BeginPrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            rowIndex = 0;
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Always use the latest displayed total price from the UI
            string totalPriceText = display_total_price.Text;
            string amountText = cashier_amount.Text;
            string changeText = display_change.Text;

            float y = 0;
            int count = 0;
            int colwidth = 120;
            int headermargin = 10;
            int tablemargin = 20;

            Font font = new Font("Arial", 12);
            Font bold = new Font("Arial", 12, FontStyle.Bold);
            Font headerFont = new Font("Arial", 16, FontStyle.Bold);
            Font labelFont = new Font("Arial", 14, FontStyle.Bold);

            float magin = e.MarginBounds.Top;

            StringFormat alignCenter = new StringFormat();
            alignCenter.Alignment = StringAlignment.Center;
            alignCenter.LineAlignment = StringAlignment.Center;

            string headerText = "Coffee Shop";
            y = magin + count * headerFont.GetHeight(e.Graphics) + headermargin;
            e.Graphics.DrawString(headerText, headerFont, Brushes.Black,
                e.MarginBounds.Left + (orderTable.Columns.Count / 2) * colwidth, y, alignCenter);
            count++;
            y += tablemargin;

            string[] header = { "CusID", "ProdID", "ProdName", "ProdType", "Qty", "Price" };
            for (int i = 0; i < header.Length; i++)
            {
                y = magin + count * bold.GetHeight(e.Graphics) + tablemargin;
                e.Graphics.DrawString(header[i], bold, Brushes.Black, e.MarginBounds.Left + i * colwidth, y, alignCenter);
            }
            count++;
            float rspace = e.MarginBounds.Bottom - y;

            while (rowIndex < orderTable.Rows.Count)
            {
                DataGridViewRow row = orderTable.Rows[rowIndex];
                for (int i = 0; i < orderTable.Columns.Count; i++)
                {
                    object? cellValue = row.Cells[i].Value;
                    string cell = cellValue?.ToString() ?? string.Empty;

                    y = magin + count * font.GetHeight(e.Graphics) + tablemargin;
                    e.Graphics.DrawString(cell, font, Brushes.Black, e.MarginBounds.Left + i * colwidth, y, alignCenter);
                }
                count++;
                rowIndex++;
                if (y + font.GetHeight(e.Graphics) > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }

                int labelMargin = (int)Math.Min(rspace, 90);
                DateTime today = DateTime.Now;

                float labelX = e.MarginBounds.Right - e.Graphics.MeasureString("----------------------------", labelFont).Width;
                y = e.MarginBounds.Bottom - labelMargin - labelFont.GetHeight(e.Graphics);
                e.Graphics.DrawString("Total Price: $" + totalPriceText + "\nAmount: $" + amountText +
                    "\n-------------\nChange: $" + changeText, labelFont, Brushes.Black, labelX, y);

                labelMargin = (int)Math.Min(rspace, -40);
                string labelTxt = today.ToString();
                y = e.MarginBounds.Bottom - labelMargin - labelFont.GetHeight(e.Graphics);
                e.Graphics.DrawString(labelTxt, labelFont, Brushes.Black,
                    e.MarginBounds.Right - e.Graphics.MeasureString("---------------------------", labelFont).Width, y);
            }
        }

        private void cashier_removebt_Click(object sender, EventArgs e)
        {
            if (orderTable.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an order to remove.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to remove the selected order?",
                "Confirm Remove", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int customerId = getCusID;

                    // ✅ Fix: use correct column index or actual property name
                    string? prodId = orderTable.SelectedRows[0].Cells[1].Value?.ToString();
                    // or: Cells["ProdID"] if that's your property name

                    if (string.IsNullOrEmpty(prodId))
                    {
                        MessageBox.Show("Invalid order selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (connect.State == ConnectionState.Closed)
                        connect.Open();

                    string query = "UPDATE tbOrders SET delete_order = @deleteDate " +
                                   "WHERE customer_id = @customerId AND prod_id = @prodId AND delete_order IS NULL";

                    using (SqlCommand cmd = new SqlCommand(query, connect))
                    {
                        cmd.Parameters.AddWithValue("@deleteDate", DateTime.Now);
                        cmd.Parameters.AddWithValue("@customerId", customerId);
                        cmd.Parameters.AddWithValue("@prodId", prodId);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Order removed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            DisplayOrders();
                            DisplayTotalPrice();
                        }
                        else
                        {
                            MessageBox.Show("Order could not be removed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error removing order: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (connect.State == ConnectionState.Open)
                        connect.Close();
                }
            }
        }
    }
}
