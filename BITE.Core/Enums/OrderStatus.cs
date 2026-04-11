using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Enums
{
    public enum OrderStatus
    {
        Pending   = 0,
        Confirmed = 1,
        Preparing = 2,
        Ready     = 3,      // maybe "InDelivery" or "OutForDelivery"?
        Delivered = 4,
        Cancelled = 5,
        Paid      = 6
    }
}
