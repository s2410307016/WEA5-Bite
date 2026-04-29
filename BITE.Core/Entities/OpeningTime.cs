using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    public class OpeningTime                            // for rest days -> we display "Ruhetag" if there is no OpeningTime element for a given day
    {
        public int Id { get; set; }                     // we need an Id, because when we want to delete one OpeningTime, we need to look it up first
        public DayOfWeek? DayOfWeek { get; set; }       // !!!!in enum DayOfWeek -> Sunday = 0, BUT in DB "IDENTITY" starts with 1!!!!
        public DateOnly? Date { get; set; }             // if Date is set its a special Opening Time, if not its a normal opening time
        public TimeOnly? Open { get; set; }
        public TimeOnly? Close { get; set; }
        public bool IsClosed { get; set; }
    }
}
