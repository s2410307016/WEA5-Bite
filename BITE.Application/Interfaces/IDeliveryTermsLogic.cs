using BITE.Application.Results;
using BITE.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Application.Interfaces
{
    public interface IDeliveryTermsLogic
    {
        Task<IEnumerable<DeliveryTerms>> GetAllDeliveryTermsAsync(int restaurantId);
        Task<LogicResultGeneric<DeliveryTerms>> GetDeliveryTermsByIdAsync(int restaurantId, int deliveryTermsId);
        Task<LogicResultGeneric<DeliveryTerms>> CreateDeliveryTermsAsync(int restaurantId, DeliveryTerms deliveryTerms);
        Task<LogicResult> UpdateDeliveryTermsAsync(DeliveryTerms deliveryTerms, int restaurantId);
        Task<LogicResult> DeleteDeliveryTermsAsync(int restaurantId, int deliveryTermsId);
    }
}
