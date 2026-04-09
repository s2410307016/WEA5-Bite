using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class OpeningTime
    {
        public int Id { get; set; }

        public DayOfWeek DayOfWeek { get; set; }

        public TimeOnly Open { get; set; }

        public TimeOnly Close { get; set; }
    }
}
