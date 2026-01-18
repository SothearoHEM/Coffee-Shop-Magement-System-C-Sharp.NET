using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coffee_shop
{
    internal class CasshierOrderData
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\C#\Coffee shop\Coffee shop\all_data.mdf"";Integrated Security=True");
        public int CusID { set; get; }
        public string ProdID { set; get; }
        public string ProdName { set; get; }
        public string ProdType { set; get; }
        public int Qty { set; get; }
        public string Price { set; get; }
       
        public List<CasshierOrderData> ordersListData()
        {
            List<CasshierOrderData> listData = new List<CasshierOrderData>();
            try
            {
                if (connect.State == System.Data.ConnectionState.Closed)
                    connect.Open();

                // Use the current session's customer_id (from cashierForm.getCusID)
                int currentCusID = Coffee_shop.cashierForm.getCusID;
                if (currentCusID <= 0)
                    return listData;

                // Get orders for the current customer_id and not deleted
                string selectOrder = "SELECT customer_id, prod_id, prod_name, prod_type, qty, prod_price FROM tbOrders WHERE customer_id = @customer_id AND delete_order IS NULL";
                using (SqlCommand cmd = new SqlCommand(selectOrder, connect))
                {
                    cmd.Parameters.AddWithValue("@customer_id", currentCusID);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CasshierOrderData orderData = new CasshierOrderData
                            {
                                CusID = reader["customer_id"] != DBNull.Value ? Convert.ToInt32(reader["customer_id"]) : 0,
                                ProdID = reader["prod_id"]?.ToString() ?? string.Empty,
                                ProdName = reader["prod_name"]?.ToString() ?? string.Empty,
                                ProdType = reader["prod_type"]?.ToString() ?? string.Empty,
                                Qty = reader["qty"] != DBNull.Value ? Convert.ToInt32(reader["qty"]) : 0,
                                Price = reader["prod_price"]?.ToString() ?? string.Empty
                            };
                            listData.Add(orderData);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connect.State == System.Data.ConnectionState.Open)
                    connect.Close();
            }
            return listData;
        }
    }
 }


