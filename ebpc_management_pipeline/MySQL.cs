using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Relational;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Configuration;

namespace ebpc_management_pipeline
{
    class MySQL
    {
		// previously, working credentials were here - replaced this part before uploading my copy of the code
        public static string connectionString = ConfigurationManager.ConnectionStrings["EbpcDb"]?.ConnectionString ?? "REPLACE_ME";
        
		public static MySqlConnection connection = new MySqlConnection(connectionString);
        public static MySqlCommand cmd = new MySqlCommand();
        public static MySqlDataReader dr;

        public static DataTable selectQuery(string query)
        {
            try
            {
                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }
                DataTable dt = new DataTable();
                cmd.Connection = connection;
                cmd.CommandText = query;
                cmd.CommandType = CommandType.Text;
                dr = cmd.ExecuteReader();
                using (dr)
                {
                    dt.Load(dr);
                    connection.Close();
                    return dt;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception thrown in selectQuery");
                Console.WriteLine(ex.Message);
                return null;
            }
            finally
            {
                 connection.Close();
            } 
        }

        public static void executeQuery(string query)
        {
            try
            {
                connection.Open();
                DataTable dt = new DataTable();
                cmd.Connection = connection;
                cmd.CommandText = query;
                cmd.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception thrown in executeQuery");
                Console.WriteLine(ex.Message);
                return;
            }
        }
        
        // This method checks if the email exists in the database
        public static bool EmailExists(string email)
        {
            try
            {
                string query = "Select * from Requester where email = '" + email + "';";
                DataTable dt = selectQuery(query);

                if (dt.Rows.Count > 0)
                {
                    Console.WriteLine(email + " already exists in the database");
                    connection.Close();
                    return true;
                }
                else
                {
                    Console.WriteLine(email + " doesn't exist in the database");
                    connection.Close();
                    return false;
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception thrown in EmailExists");
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }
}

