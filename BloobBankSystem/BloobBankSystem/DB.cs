using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BloobBankSystem
{
    internal class DB
    {


        public class DBConnection
        {
            // Connection string to your SQL Server database
            // IMPORTANT: Replace 'YourServerName' with your actual SQL Server instance name
            // And 'BloodBankDB' with your database name if different
            private static string connectionString = "Data Source = (LocalDB)\\MSSQLLocalDB; Initial Catalog = BloodBankDB; Integrated Security = True";
            public static SqlConnection con = new SqlConnection(connectionString);

            public static void OpenConnection()
            {
                if (con.State == System.Data.ConnectionState.Closed)
                {
                    try
                    {
                        con.Open();
                        // MessageBox.Show("Connection Opened Successfully!"); // For debugging
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Error opening database connection: " + ex.Message);
                    }
                }
            }

            public static void CloseConnection()
            {
                if (con.State == System.Data.ConnectionState.Open)
                {
                    try
                    {
                        con.Close();
                        // MessageBox.Show("Connection Closed Successfully!"); // For debugging
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Error closing database connection: " + ex.Message);
                    }
                }
            }
        }
    }
}
    


