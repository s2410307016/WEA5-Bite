using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class MenuItem
    {
        public int Id { get; set; }
        public int MenuId { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required decimal Price { get; set; }
        public List<Ingredient> Ingredients { get; set; } = [];
        public List<Category> Categories { get; set; } = [];
    }
}
