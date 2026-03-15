using System;
using MySql.Data.MySqlClient;
using System.Windows.Forms;
using System.Data;

namespace PharmaCare
{
    public static class DatabaseHelper
    {
        private static string connectionString = "server=localhost;user id=root;password=;database=pharmacare";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

       
        public static DataTable ExecuteQuery(string query)
        {
            DataTable dataTable = new DataTable();

            using (MySqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    adapter.Fill(dataTable);
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("An error occurred while connecting to the database: " + ex.Message);
                }
            }

            return dataTable;
        }

       
        public static bool ExecuteNonQuery(string query)
        {
            using (MySqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show("An error occurred while executing the query: " + ex.Message);
                    return false;
                }
            }
        }
    }

}
