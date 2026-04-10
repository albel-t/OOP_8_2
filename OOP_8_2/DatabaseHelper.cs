using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace OOP_8_2
    {
        public class DatabaseHelper
        {
            private string connectionString;

            public DatabaseHelper()
            {
            // ИЗМЕНИТЕ ЭТУ СТРОКУ ПОД ВАШУ БАЗУ ДАННЫХ!
            // Для локальной базы данных (Windows Authentication):
            connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=JewelryStore;Integrated Security=True;"; 
        }

            public SqlConnection GetConnection()
            {
                return new SqlConnection(connectionString);
            }

            public DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
            {
                using (SqlConnection conn = GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            return dt;
                        }
                    }
                }
            }

            public int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
            {
                using (SqlConnection conn = GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters);

                        conn.Open();
                        return cmd.ExecuteNonQuery();
                    }
                }
            }

            public object ExecuteScalar(string query, SqlParameter[] parameters = null)
            {
                using (SqlConnection conn = GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters);

                        conn.Open();
                        return cmd.ExecuteScalar();
                    }
                }
            }
        }
    }