using System;

using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace secondProject
{
    internal class CustomerInformation
    {

        DataBaseConnection db = new DataBaseConnection();

        


        public void InsertCustomer()
        {
            try
            {

                string query = @"insert into Customers values(@CustomerId, @FirstName, @LastName, @Email, @City, @Country, @CreatedAt)";

                var customer = new Customer
                {
                    CustomerId = 9,
                    FirstName = "Anitha",
                    LastName = "Anitha",
                    Email = "anitha1234@gmail.com",
                    City = "Chennai",
                    Country = "India",
                    CreatedAt = new DateTime(2026, 5, 4)
                };

                using (SqlConnection connect = db.Connect())
                {
                    connect.Open();

                    int result = connect.Execute(query, customer);


                    Console.WriteLine("Data inserted successfully");


                    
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

                    List<Customer> customers = connect.Query<Customer>(query).AsList();

                    foreach (Customer customer in customers)
                    {
                      

                        Console.WriteLine("Customer ID: " + customer.CustomerId);
                        Console.WriteLine("First Name: " + customer.FirstName);
                        Console.WriteLine("Last Name: " + customer.LastName);
                        Console.WriteLine("Email: " + customer.Email);
                        Console.WriteLine("City: " + customer.City);
                        Console.WriteLine("Country: " + customer.Country);
                        Console.WriteLine("Created At: " + customer.CreatedAt);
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

                    Customer customer = connect.QueryFirstOrDefault<Customer>(  query, new { CustomerId = Customerid } );

                    if (customer != null)
                    {
                        Console.WriteLine("Customer Found!");

                        Console.WriteLine("Name: " +customer.FirstName + " " + customer.LastName);

                        Console.WriteLine("Email: " + customer.Email);
                        Console.WriteLine("City: " + customer.City);
                        Console.WriteLine("Country: " + customer.Country);
                    }
                    else
                    {
                        Console.WriteLine("Customer not found!");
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
            string city = "pune";
            try
            {
                string query = @"update Customers set City=@City where CustomerId=@customerid";
                using (SqlConnection connect = db.Connect())
                {
                    connect.Open();

                    int result = connect.Execute( query,
                        new
                        {
                            CustomerId = customerid,
                            City = city
                        }
                    );


                    Console.WriteLine("updated successfully");
                    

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
                using (SqlConnection connect = db.Connect())
                {
                    connect.Open();

                    int result = connect.Execute(
                        query,
                        new { CustomerId = Customerid }
                    );

                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }
    }
}

