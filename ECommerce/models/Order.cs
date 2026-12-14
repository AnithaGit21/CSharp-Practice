using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce_App.models
{
    internal class Order
    {
        public int OrderId { get; set; }

        public int UserId { get; set; }

        public DateTime OrderDate { get; set; }

        public string Status { get; set; }
    }
}
