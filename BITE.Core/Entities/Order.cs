using BITE.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class Order
    {
        public int Id { get; set; }     //I think we should create a key for each order like this (YYYYMMDD-ID) -> (compound key with Date?)

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public OrderStatus Status { get; set; }

        public double totalPrice { get; set; }  // do we need info like VAT and price before/after VAT? -> doesn't have to be stored in the DB?

        public string? Note { get; set; }

        public Address Address { get; set; } = new Address();

        public required Restaurant Restaurant { get; set; }    //added Restaurant

        public required Student Student { get; set; }          //added Student

        public Dictionary<MenuItem, int> OrderedItems { get; set; } = new Dictionary<MenuItem, int>();    //added Dictionary<MenuItem>

        public List<OrderItem> Items { get; set; } = new();

        // Token? Link?

    }
}
