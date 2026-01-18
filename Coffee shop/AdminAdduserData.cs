using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace Coffee_shop
{
    internal class AdminAdduserData
    {
        SqlConnection connection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""D:\C#\Coffee shop\Coffee shop\all_data.mdf"";Integrated Security=True");
        public int Id { get; set; }
        public string Username { get; set; }
        public string Passwoed { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }

        public string image { get; set; }
        public string DateRegistered { get; set; }

        public List<AdminAdduserData> usersListData()
        {
            List<AdminAdduserData> listData = new List<AdminAdduserData>();
            if (connection.State == ConnectionState.Closed)
            {
                try
                {
                    connection.Open();
                    string selectData = "SELECT * From tbUsers";
                    using (SqlCommand cmd = new SqlCommand(selectData, connection))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            AdminAdduserData userData = new AdminAdduserData();
                            userData.Id = (int)reader["id"];
                            userData.Username = reader["username"].ToString();      
                            userData.Passwoed = reader["password"].ToString();
                            userData.Role = reader["role"].ToString();
                            userData.Status = reader["status"].ToString();
                            userData.image = reader["profile_image"].ToString();
                            userData.DateRegistered = reader["date_reg"].ToString();
                            listData.Add(userData);
                        }
                    }
                }catch (Exception ex)                
                {
                    Console.WriteLine("Connectio Error: " + ex.Message);
                }
                finally
                {
                    connection.Close();
                }
            }
            return listData;
        } 

    }
}
