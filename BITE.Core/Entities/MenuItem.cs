using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class MenuItem
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string? Description { get; set; }

        public List<Ingredient>? Ingredients { get; set; }  //added List<Ingredient>

        public List<Allergen>? Allergens{ get; set; }       //added List<Allergens>

        public required Category Category{ get; set; }      //added Category -> should be an enum (beverage, food, etc.) -> how do we structure this (category=food, sub-category=starter)?
                                                            //what about Categories like "vegan", "vegetarian", "gluten-free", etc.
        public double Price { get; set; }

    }
}
