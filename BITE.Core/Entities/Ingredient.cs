using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public record Ingredient(int Id, int MenuItemId, string Name);
}
