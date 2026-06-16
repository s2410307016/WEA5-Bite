using BITE.Application.Interfaces;
using BITE.Application.Results;
using BITE.Core.Entities;
using BITE.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Application.Services
{
    public class DeliveryTermsLogic(IDeliveryTermsDaoAsync deliveryTermsDao) : IDeliveryTermsLogic
    {
        public async Task<LogicResultGeneric<DeliveryTerms>> CreateDeliveryTermsAsync(int restaurantId, DeliveryTerms deliveryTerms)
        {
            if (deliveryTerms is null)
            {
                return LogicResultGeneric<DeliveryTerms>.InvalidInput("DeliveryTerms must not be null.");
            }

            if (deliveryTerms.MaxDistanceInKm <= 0)
            {
                return LogicResultGeneric<DeliveryTerms>.InvalidInput(
                    "MaxDistanceInKm must be greater than 0.");
            }

            var existingTerms = await deliveryTermsDao.FindByRestaurantIdAsync(restaurantId);

            if (existingTerms.Any(t => t.MaxDistanceInKm == deliveryTerms.MaxDistanceInKm))
            {
                return LogicResultGeneric<DeliveryTerms>.AlreadyExists("DeliveryTerms for this distance already exist.");
            }

            deliveryTerms.RestaurantId = restaurantId;

            var createdDeliveryTerms = await deliveryTermsDao.CreateAsync(restaurantId, deliveryTerms);

            return LogicResultGeneric<DeliveryTerms>.Success(createdDeliveryTerms);
        }

        public async Task<LogicResult> DeleteDeliveryTermsAsync(int restaurantId, int deliveryTermsId)
        {
            if (restaurantId <= 0)
            {
                return LogicResult.InvalidInput("Invalid restaurant ID.");
            }

            if (deliveryTermsId <= 0) {
                return LogicResult.InvalidInput("Invalid delivery terms ID.");
            }

            var deliveryTerns = await deliveryTermsDao.FindByIdAsync(deliveryTermsId);

            if (deliveryTerns is null)
            {
                return LogicResult.NotFound("DeliveryTerms do not exist.");
            }

            bool deleted = await deliveryTermsDao.DeleteAsync(deliveryTermsId);

            if (!deleted)
            {
                return LogicResult.Conflict("DeliveryTerms could not be deleted.");
            }

            return LogicResult.Success();
        }

        public async Task<IEnumerable<DeliveryTerms>> GetAllDeliveryTermsAsync(int restaurantId)
        {
            if (restaurantId <= 0)
            {
                return [];
            }

            return await deliveryTermsDao.FindByRestaurantIdAsync(restaurantId);
        }

        public async Task<LogicResultGeneric<DeliveryTerms>> GetDeliveryTermsByIdAsync(int restaurantId, int deliveryTermsId)
        {
            if (restaurantId <= 0)
            {
                return LogicResultGeneric<DeliveryTerms>.InvalidInput("Invalid restaurant ID.");
            }

            if (deliveryTermsId <= 0)
            {
                return LogicResultGeneric<DeliveryTerms>.InvalidInput("Invalid delivery terms ID.");
            }

            var deliveryTerms = await deliveryTermsDao.FindByIdAsync(deliveryTermsId);

            if (deliveryTerms is null)
            {
                return LogicResultGeneric<DeliveryTerms>.NotFound("DeliveryTerms do not exist.");
            }

            if (deliveryTerms.RestaurantId != restaurantId)
            {
                return LogicResultGeneric<DeliveryTerms>.NotFound(
                    "DeliveryTerms do not belong to this restaurant.");
            }

            return LogicResultGeneric<DeliveryTerms>.Success(deliveryTerms);
        }

        public async Task<LogicResult> UpdateDeliveryTermsAsync(DeliveryTerms deliveryTerms, int restaurantId)
        {
            if (deliveryTerms is null)
            {
                return LogicResult.InvalidInput("DeliveryTerns must not be null.");
            }

            if (restaurantId <= 0)
            {
                return LogicResult.InvalidInput("Invalid restaurant ID.");
            }

            if (deliveryTerms.Id <= 0)
            {
                return LogicResult.InvalidInput("Invalid delivery terms ID.");
            }

            if (deliveryTerms.MaxDistanceInKm <= 0)
            {
                return LogicResult.InvalidInput("MaxDistanceInKm must be greater than 0.");
            }

            var existing = await deliveryTermsDao.FindByIdAsync(deliveryTerms.Id);

            if (existing is null)
            {
                return LogicResult.NotFound("DeliveryTerms do not exist.");
            }

            if (existing.RestaurantId != restaurantId)
            {
                return LogicResult.NotFound("DeliveryTerms do not belong to this restaurant.");
            }

            deliveryTerms.RestaurantId = restaurantId;

            bool updated = await deliveryTermsDao.UpdateAsync(deliveryTerms);

            if (!updated)
            {
                return LogicResult.InvalidInput("DeliveryTerms could not be updated.");
            }

            return LogicResult.Success();
        }
    }
}
