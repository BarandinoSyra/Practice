using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace Practice
{
    public class UserController
    {

        string conString = @"Data Source=ANNEX-PC00;Initial Catalog=WindowsForm;User ID=barandino.415784;Password=123456;TrustServerCertificate=True";

        public DataTable LoadData()
        {      
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(conString))
            {


                conn.Open();

                string query = "SELECT * FROM UserTable";
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    adapter.Fill(dt);
                }
                conn.Close();
            }

            return dt;
        }

        public void AddUser(string username, string password)
        {
            using (SqlConnection conn = new SqlConnection(conString))
            {


                conn.Open();

                string query = "INSERT INTO UserTable(username, password) VALUES (@username, @password)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.ExecuteNonQuery();
                }
                conn.Close();
            }
        }

    }
}
