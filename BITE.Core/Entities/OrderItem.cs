using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class OrderItem
    {
        public int Id { get; set; }
        public required int OrderId { get; set; }
        public int? MenuItemId { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required int Quantity { get; set; }
        public required decimal Price { get; set; }
    }
}
