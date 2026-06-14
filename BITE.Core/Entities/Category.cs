using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public int RestaurantId { get; set; }
        public required string Name { get; set; }
    }
}