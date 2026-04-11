using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public enum AllergenType    //allergenes usually have a code (A,G, etc.) -> (how) do we want implement that?
    {
        Gluten,
        Crustaceans,
        Eggs,
        Fish,
        Peanuts,
        Soybeans,
        Milk,
        Nuts,
        Celery,
        Mustard,
        Sesame,
        Sulphites,
        Lupin,
        Molluscs
    }

    public record Allergen(AllergenType Type, string Description);
}
