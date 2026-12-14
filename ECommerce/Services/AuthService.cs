using System;
using System.Collections.Generic;
using System.Text;
using ECommerce_App.models;
using ECommerce_App.Repository;

namespace ECommerce_App.Services
{
    internal class AuthService
    {

        private readonly UserRepository userRepository;

        public AuthService()
        {
            userRepository = new UserRepository();
        }

        public User? Login(string username, string password)
        {
            var user = userRepository.GetUserByUsername(username);

            if (user == null)
            {
                return null;
            }

            if (user.Password == password)
            {
                return user;
            }

            return null;
        }
    }
}
