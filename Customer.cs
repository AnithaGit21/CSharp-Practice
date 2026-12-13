using System;
using System.Collections.Generic;
using System.Text;

namespace secondProject
{
    internal class Customer
    {
        public int CustomerId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string City { get; set; }

        public string Country { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
