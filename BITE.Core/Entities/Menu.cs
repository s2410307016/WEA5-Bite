using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class Menu
    {
        public int Id { get; set; }                                                 // id for what?

        public string Title { get; set; } = "";

        public List<Category> CategoryList { get; set; } = new List<Category>();    // what do we need a CategoryList for here

        public List<MenuItem> MenuItemList { get; set; } = new List<MenuItem>();    //added List<MenuItem>

        public string? AdditionalInfo { get; set; }                                 //added AdditionalInfo -> maybe we need some more details for allergen information, etc.
    }
}

/*## EU Standard Allergen List

1. Cereals containing gluten (e.g. wheat, rye, barley, oats, spelt, kamut)
2. Crustaceans (e.g. shrimp, crab, lobster)
3. Eggs
4. Fish
5. Peanuts
6. Soybeans
7. Milk (including lactose)
8. Nuts (e.g. almonds, hazelnuts, walnuts, cashews, pecans, Brazil nuts, pistachios, macadamia)
9. Celery
10. Mustard
11. Sesame seeds
12. Sulphur dioxide and sulphites (above 10 mg/kg or 10 mg/l)
13. Lupin
14. Molluscs (e.g. mussels, oysters, squid)
 
 */

/*## Additional info Options

### Structural / Navigation Elements
- Section categories (starters, mains, desserts, drinks)
- Item grouping (vegetarian, vegan, seasonal, specials)
- Menu titles / headings
- Tasting menus or combo sets

### Descriptive Details
- Preparation method (grilled, baked, slow-cooked)
- Origin or sourcing (local, organic, regional specialties)
- Flavor profile notes (spicy, mild, sweet, smoky)
- Portion size indicators (small/large, grams, sharing)

### Dietary & Lifestyle Labels
- Vegetarian / vegan / pescatarian markers
- Gluten-free / lactose-free indicators
- Calorie or nutritional info
- Halal / kosher notes

### Operational Information
- Waiting time or “made to order” notes
- Availability (seasonal, limited, sold out)
- Serving times (breakfast/lunch/dinner restrictions)

### Beverage-Specific Info
- Alcohol content (ABV)
- Vintage/year (wine)
- Origin (wine region, coffee bean origin)
- Pairing suggestions (e.g. wine pairings)

### Pricing Details
- Taxes included/excluded
- Service charge notice
- Extra charges (add-ons, substitutions)

### Legal / Compliance Notes
- Allergen disclaimer (cross-contamination warning)
- Age restrictions for alcohol
- Mandatory labeling notes (EU regulations)

### Branding / Experience Elements
- Chef’s recommendations / signature dishes
- Icons or symbols (spice level, house specialty)
- QR codes (digital menu, ordering system)

### Miscellaneous
- Images of dishes
- Menu language translations
- Contact or social media references*/