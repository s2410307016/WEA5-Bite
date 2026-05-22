using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class Ingredient
    {
        public int Id { get; set; }
        public int MenuItemId { get; set; }
        public required string Name { get; set; }
    }

}
