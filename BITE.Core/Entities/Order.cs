using BITE.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core
{
    public class Order
    {
        public int Id { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public OrderStatus Status { get; set; }

        public double totalPrice { get; set; }

        public string? Note { get; set; }

        public Adress Adress { get; set; } = new Adress();

        // Token? Link?

    }
}
