using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Lab03_C_sharp
{
    internal class Program
    {
        static void Main(string[] args)
        {

            SqlConnection sqlConnection = new SqlConnection(
    "Data Source=DESKTOP-QRTMQJ6\\SQLEXPRESS;Initial Catalog=LAB-03;User ID=angelo_sql;Password=123456; Integrated Security=True"
);


            try
            {
                sqlConnection.Open();
                Console.WriteLine("Connection Exitosa");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                throw;
            }
        }
    }
}
