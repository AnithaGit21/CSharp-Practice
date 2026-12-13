using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Metrics;
using System.Linq.Expressions;
using System.Text;
using Microsoft.Data.SqlClient;

namespace secondProject
{
    internal class CustomerInformation
    {

        DataBaseConnection db = new DataBaseConnection();

        int CustomerID = 9;
        string firstName = "Anitha";
        string lastName = "Anitha";
        string email = "anitha1234@gmail.com";
        string city = "chennai";
        string country = "india";
        string CreatedAt = "2026-05-04";


        public void InsertCustomer()
        {
            try
            {

                string query = @"insert into Customers values(@CustomerId, @FirstName, @LastName, @Email, @City, @Country, @CreatedAt)";

                using (SqlConnection connect = db.Connect())
                {
                    connect.Open();

                    using (SqlCommand cmd = new SqlCommand(query, connect))
                    {

                        cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = CustomerID;
                        cmd.Parameters.Add("@FirstName", SqlDbType.VarChar, 50).Value = firstName;
                        cmd.Parameters.Add("@LastName", SqlDbType.VarChar, 50).Value = lastName;
                        cmd.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = email;
                        cmd.Parameters.Add("@City", SqlDbType.VarChar, 50).Value = city;
                        cmd.Parameters.Add("@Country", SqlDbType.VarChar, 50).Value = country;
                        cmd.Parameters.Add("@CreatedAt", SqlDbType.VarChar, 50).Value = CreatedAt;


                        int result = cmd.ExecuteNonQuery();

                        Console.WriteLine("Data inserted successfully");


                    }
                }

            }


            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }



        public void getAllCustomers()
        {
            try
            {
                string query = @"select * from customers";
                using (SqlConnection connect = db.Connect())
                {

                    connect.Open();

                    using (SqlCommand cmd = new SqlCommand(query, connect))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Console.WriteLine("===================================================");

                                Console.WriteLine("Customer ID: " + reader["CustomerId"]);
                                Console.WriteLine("First Name: " + reader["FirstName"]);
                                Console.WriteLine("Last Name: " + reader["LastName"]);
                                Console.WriteLine("Email: " + reader["Email"]);
                                Console.WriteLine("City: " + reader["City"]);
                                Console.WriteLine("Country: " + reader["Country"]);
                                Console.WriteLine("Created At: " + reader["CreatedAt"]);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }

        }

        public void searchCustomer()
        {
            int Customerid = 3;
            try
            {
                string query = @"select * from Customers where CustomerId=@CustomerId";

                using (SqlConnection connect = db.Connect())
                {

                    connect.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connect))
                    {

                        cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = Customerid;
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Console.WriteLine("Customer Found!");
                                Console.WriteLine("Name: " + reader["FirstName"] + " " + reader["LastName"]);
                                Console.WriteLine("Email: " + reader["Email"]);
                                Console.WriteLine("City: " + reader["City"]);
                                Console.WriteLine("Country: " + reader["Country"]);
                            }
                            else
                            {
                                Console.WriteLine("Customer not found!");
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error:" + e.Message);

            }
        }



        public void updateCustomer()
        {
            int customerid = 8;
            string city = "chennai";
            try
            {
                string query = @"update Customers set City=@City where CustomerId=@customerid";
                using (SqlConnection connect = db.Connect())
                {
                    connect.Open();

                    using (SqlCommand cmd = new SqlCommand(query, connect))
                    {
                        cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerid;
                        cmd.Parameters.Add("@City", SqlDbType.VarChar, 50).Value = city;

                        int result=cmd.ExecuteNonQuery();

                        Console.WriteLine("updated successfully");
                    }

                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }


        public void deleteCustomer()
        {
            int Customerid = 9;
            try
            {
                string query = @"delete from Customers where CustomerId=@Customerid";
                using(SqlConnection connect = db.Connect())
                {
                    connect.Open();
                    using(SqlCommand cmd=new SqlCommand(query, connect))
                    {
                        cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = Customerid;
                        int result = cmd.ExecuteNonQuery();

                        Console.WriteLine("Data Deleted succcessfully");

                    }
                }
            }
            catch(Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }
    }
}

