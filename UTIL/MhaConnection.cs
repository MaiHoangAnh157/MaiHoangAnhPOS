using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaiHoangAnhPOS.UTIL
{
    public static class MhaConnection
    {
        public static string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\mha15\OneDrive\Documents\Cafe Data.mdf"";Integrated Security=True;Connect Timeout=30;Encrypt=True"; // Chuỗi kết nối
        public static SqlConnection GetConnection()
        {
            try
            {
                SqlConnection connection = new SqlConnection(connectionString);
                return connection;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi kết nối đến csdl: \n" + ex.Message);
            }
        }
    }
}
