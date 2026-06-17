using BITE.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Core.Entities
{
    internal class OrderStatusToken
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string TokenHash { get; set; } = null!;

        public OrderStatus TargetStatus { get; set; }

        public DateTime ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; }

        public DateTime? UsedAt { get; set; }

    }
}
