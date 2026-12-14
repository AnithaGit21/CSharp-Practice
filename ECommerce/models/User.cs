using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce_App.models
{
    public class User
    {

        public int UserId { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        public int RoleId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string City { get; set; }

        public string Country { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}
