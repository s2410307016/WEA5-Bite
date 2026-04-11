using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class SpecialOpeningTime         // should be sub-class of "OpeningTime", right? Then we don't need Close and Open here
    {                                       // Also, if sub-class: define List<OpeningTime> in Restaurant to accept sub-classes
        public DateOnly Date { get; set; }

        public TimeOnly Open { get; set; }

        public TimeOnly Close { get; set; }

    }
}
