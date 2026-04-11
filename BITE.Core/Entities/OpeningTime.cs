using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class OpeningTime                            //for later: how do we treat rest days? -> only display "Ruhetag" if Open and Close are: null/equal?
    {
        public int Id { get; set; }                     //does ID refer to restaurant (FK)? Otherwise, I don't think we need an Id for this

        public DayOfWeek DayOfWeek { get; set; }        //Keep in mind: Sunday = 0 in enum DayOfWeek

        public TimeOnly Open { get; set; }

        public TimeOnly Close { get; set; }
    }
}
