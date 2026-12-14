using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace ECommerce_App.DataBase
{
    public class DataBaseConnection
    {

        
        
            private static string connectionString =
                "Server=localhost\\SQLEXPRESS;Database=Ecommerce;Trusted_Connection=True;TrustServerCertificate=True;";

            public  SqlConnection GetConnection()
            {
                return new SqlConnection(connectionString);
            }
        }
    
}
