using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace secondProject
{
    internal class DataBaseConnection
    {

        



            private string connectionString = "Server=localhost\\SQLEXPRESS;" + "Database=EmployeeManagement;" +"Integrated Security=True;" +"TrustServerCertificate=True;";

            public SqlConnection Connect()
            {
            SqlConnection connection = new SqlConnection(connectionString);
                
                return connection;
                
            }
        }
    }

