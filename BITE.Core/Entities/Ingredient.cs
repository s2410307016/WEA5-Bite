using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public record Ingredient(string Name);    //I think we need this for filtering.
                                              //do we need more members? Maybe a field slug and a slug() function?

}
