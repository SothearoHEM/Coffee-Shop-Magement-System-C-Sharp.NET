using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace Coffee_shop
{
    internal class AdminAddProductData
    {
        public int ID { set; get; }
        public string ProductID { set; get; }
        public string ProductName { set; get; }
        public string Type { set; get; }
        public string Price { set; get; }
        public string Stock { set; get; }
        public string Status { set; get; }
        public string Image { set; get; }
        public string DateInsert { set; get; }
        public string DateUpdate { set; get; }

        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\C#\Coffee shop\Coffee shop\all_data.mdf"";Integrated Security=True");

        public List<AdminAddProductData> productsListData()
        {
            List<AdminAddProductData> ListData = new List<AdminAddProductData>();
            if (connect.State == ConnectionState.Closed)
            {
                try
                {
                    connect.Open();
                    string selectData = "SELECT * FROM tbProducts Where date_delete is NULL";
                    using (SqlCommand cmd = new SqlCommand(selectData, connect))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            AdminAddProductData product = new AdminAddProductData();
                            product.ID = Convert.ToInt32(reader["id"].ToString());
                            product.ProductID = reader["prod_id"].ToString();
                            product.ProductName = reader["prod_name"].ToString();
                            product.Type = reader["prod_type"].ToString();
                            product.Price = reader["prod_price"].ToString();
                            product.Stock = reader["prod_stock"].ToString();
                            product.Status = reader["prod_status"].ToString();
                            product.Image = reader["prod_image"].ToString();
                            product.DateInsert = reader["date_insert"].ToString();
                            product.DateUpdate = reader["date_update"].ToString();
                            ListData.Add(product);
                        }
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine("Failed Connection"+ ex);
                }
                finally
                {
                    connect.Close();
                }
            }
            return ListData;
        }
        public List<AdminAddProductData> availableProductsData()
        {
                       List<AdminAddProductData> ListData = new List<AdminAddProductData>();
            if (connect.State == ConnectionState.Closed)
            {
                try
                {
                    connect.Open();
                    string selectData = "SELECT * FROM tbProducts Where prod_status = 'Available' And date_delete Is Null";
                    using (SqlCommand cmd = new SqlCommand(selectData, connect))
                    {
                        //cmd.Parameters.AddWithValue("@prod_status", "Available");
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            AdminAddProductData product = new AdminAddProductData();
                            product.ID = Convert.ToInt32(reader["id"].ToString());
                            product.ProductID = reader["prod_id"].ToString();
                            product.ProductName = reader["prod_name"].ToString();
                            product.Type = reader["prod_type"].ToString();
                            product.Price = reader["prod_price"].ToString();
                            product.Stock = reader["prod_stock"].ToString();
                            product.Status = reader["prod_status"].ToString();
                            product.Image = reader["prod_image"].ToString();
                            product.DateInsert = reader["date_insert"].ToString();
                            product.DateUpdate = reader["date_update"].ToString();
                            ListData.Add(product);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Failed Connection" + ex);
                }
                finally
                {
                    connect.Close();
                }
            }
            return ListData;
        }
    }
}
