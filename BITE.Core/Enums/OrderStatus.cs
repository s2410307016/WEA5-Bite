using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Enums
{
    public enum OrderStatus
    {
        Pending          = 0,
        Confirmed        = 1,
        Preparing        = 2,
        WaitingForPickup = 3,
        InDelivery       = 4,
        Delivered        = 5,
        Cancelled        = 6,
        Paid             = 7
    }
}
