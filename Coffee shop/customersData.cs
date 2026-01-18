using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace Coffee_shop
{
    internal class customersData
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\C#\Coffee shop\Coffee shop\all_data.mdf"";Integrated Security=True");

        public int CustomerID {  set; get; }
        public string TotalPrice { set; get; }
        public string Date { set; get; }
        public string Amount { set; get; }
        public string Change { set; get; }

        public List<customersData> allCustomersData()
        {
            List<customersData> listData = new List<customersData>();
            if (connect.State == ConnectionState.Closed)
            {
                try
                {
                    connect.Open();
                    string selectData = "SELECT * FROM tbCustomers";
                    using (SqlCommand command = new SqlCommand(selectData, connect))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                customersData data = new customersData();
                                data.CustomerID = Convert.ToInt32(reader["customer_id"]);
                                data.TotalPrice = reader["total_price"].ToString();
                                data.Amount = reader["amount"].ToString();
                                data.Change = reader["change"].ToString();
                                data.Date = reader["date"].ToString();
                                listData.Add(data);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error Connection",ex.Message);
                }
                finally
                {
                    connect.Close();
                }   
            }
            return listData;

        }

    }
}
