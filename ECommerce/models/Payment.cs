using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce_App.models
{
    internal class Payment
    {
        public int PaymentId { get; set; }

        public int OrderId { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; }

        public string PaymentStatus { get; set; }
    }
}
