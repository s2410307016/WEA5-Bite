using BITE.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Api.Dtos
{
    public class OrderForCreateDto
    {
        public required string Phone { get; set; }
        public required string Email { get; set; }
        public string? Note { get; set; }
        public required DeliveryAddressForCreateDto DeliveryAddress { get; set; }
        public List<OrderItemForCreateDto> Items { get; set; } = [];
    }
}
