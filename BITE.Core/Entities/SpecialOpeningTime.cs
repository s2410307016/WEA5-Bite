using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class SpecialOpeningTime
    {
        public DateOnly Date { get; set; }

        public TimeOnly Open { get; set; }

        public TimeOnly Close { get; set; }

    }
}
