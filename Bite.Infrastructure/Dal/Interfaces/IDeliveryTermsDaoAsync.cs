using BITE.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Infrastructure.Interfaces
{
    public interface IDeliveryTermsDaoAsync
    {
        Task<IEnumerable<DeliveryTerms>> FindByRestaurantIdAsync(int restaurantId);
        Task<DeliveryTerms?> FindByIdAsync(int id);
        Task<DeliveryTerms> CreateAsync(int restaurantId, DeliveryTerms deliveryTerms);
        Task<bool> UpdateAsync(DeliveryTerms deliveryTerms);
        Task<bool> DeleteAsync(int id);
    }
}
