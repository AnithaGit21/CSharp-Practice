using System;
using System.Collections.Generic;
using System.Text;
using ECommerce_App.DataBase;
using ECommerce_App.models;
using Dapper;

namespace ECommerce_App.Repository
{
    internal class UserRepository
    {

        DataBaseConnection db =new DataBaseConnection();
        public User? GetUserByUsername(string username)
        {
            using (var connection =db.GetConnection())
            {
                connection.Open();

                string query = @"
                    select *
                    from Users
                    where Username = @Username";

                return connection.QueryFirstOrDefault<User>(
                     query,
                    new { Username = username }
                );
            }
        }
    }
}
