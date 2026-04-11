using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class Category   //what are the benefits of the structure "Menu > Category > MenuItem" as opposed to "Menu > MenuItem (contains Category)"
    {                       //IMO we could transform Category into an enum and add it to each MenuItem (this presumes that each MenuItem only belongs to 1 Category)
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public List<MenuItem>? MenuList { get; set; }
    }
}
