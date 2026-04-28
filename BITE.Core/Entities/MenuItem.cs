using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class MenuItem
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public List<Ingredient>? Ingredients { get; set; }
        public required Category Category{ get; set; }
        public required double Price { get; set; }

    }
}
