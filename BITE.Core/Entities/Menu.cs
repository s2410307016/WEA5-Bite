using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class Menu
    {
        public int Id { get; set; }
        public int RestaurantId { get; set; }
        public required string Title { get; set; }
        public List<MenuItem> MenuItemList { get; set; } = [];
    }
}