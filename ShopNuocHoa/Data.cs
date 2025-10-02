using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;


namespace ShopNuocHoa
{
    public class Data
    {
        private static SqlConnection conn;
        private static void OpenDB()
        {
            string conStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
            conn = new SqlConnection(conStr);
            conn.Open();
        }

        public static SqlDataReader GetRecord(string sql)
        {
            OpenDB();
            SqlDataReader r = null;
            try
            {
                SqlCommand cmd = new SqlCommand(sql, conn)
                {
                    CommandType = CommandType.Text
                };
                r = cmd.ExecuteReader();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                CloseDB();
            }
            return r;
        }
        private static void CloseDB()
        {
            if (conn.State == ConnectionState.Open)
                conn.Close();
        }
    }
}