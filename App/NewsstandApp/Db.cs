using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace NewsstandApp
{
    public static class Db
    {
        public static bool IsAdmin, CanRead, CanInsert, CanUpdate, CanDelete;

        public static SqlConnection Connect()
        {
            return new SqlConnection(ConfigurationManager.ConnectionStrings["NewsstandDB"].ConnectionString);
        }

        public static DataTable GetTable(SqlCommand cmd)
        {
            DataTable dt = new DataTable();
            try
            {
                cmd.Connection = Connect();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return dt;
        }

        public static void Execute(SqlCommand cmd)
        {
            try
            {
                using (SqlConnection con = Connect())
                {
                    con.Open();
                    cmd.Connection = con;
                    if (cmd.ExecuteNonQuery() == 0)
                        MessageBox.Show("Nothing changed. Click a row first.");
                    else
                        MessageBox.Show("Done.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
