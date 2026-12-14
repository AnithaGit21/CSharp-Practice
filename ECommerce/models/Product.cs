using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce_App.models
{
    internal class Product
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; }

        public int CategoryId { get; set; }

        public decimal Price { get; set; }

        public int Stock { get; set; }
    }
}
