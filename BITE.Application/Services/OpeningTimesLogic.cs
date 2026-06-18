using BITE.Application.Interfaces;
using BITE.Application.Results;
using BITE.Core.Entities;
using BITE.Infrastructure.Interfaces;

namespace BITE.Application.Services
{
    public class OpeningTimesLogic(
        IOpeningTimeDaoAsync openingTimeDao,
        IRestaurantDaoAsync restaurantDao) : IOpeningTimesLogic
    {
        public async Task<IEnumerable<OpeningTimes>> GetAllOpeningTimesAsync(int restaurantId)
        {
            if (restaurantId <= 0)
            {
                return [];
            }

            return await openingTimeDao.FindByRestaurantIdAsync(restaurantId);
        }

        public async Task<LogicResultGeneric<IEnumerable<OpeningTimes>>> CreateOpeningTimesAsync(
            int restaurantId,
            IEnumerable<OpeningTimes> openingTimes)
        {
            if (restaurantId <= 0)
            {
                return LogicResultGeneric<IEnumerable<OpeningTimes>>.InvalidInput(
                    "Invalid restaurant ID.");
            }

            if (openingTimes is null)
            {
                return LogicResultGeneric<IEnumerable<OpeningTimes>>.InvalidInput(
                    "OpeningTimes must not be null.");
            }

            var openingTimesList = openingTimes.ToList();

            if (openingTimesList.Count == 0)
            {
                return LogicResultGeneric<IEnumerable<OpeningTimes>>.InvalidInput(
                    "OpeningTimes must not be empty.");
            }

            var restaurant = await restaurantDao.FindByIdAsync(restaurantId);

            if (restaurant is null)
            {
                return LogicResultGeneric<IEnumerable<OpeningTimes>>.NotFound(
                    "Restaurant does not exist.");
            }

            List<OpeningTimes> createdOpeningTimes = [];

            foreach (OpeningTimes openingTime in openingTimesList)
            {
                openingTime.RestaurantId = restaurantId;

                OpeningTimes created = await openingTimeDao.CreateAsync(
                    restaurantId,
                    openingTime);

                createdOpeningTimes.Add(created);
            }

            return LogicResultGeneric<IEnumerable<OpeningTimes>>.Success(
                createdOpeningTimes);
        }

        public async Task<LogicResultGeneric<IEnumerable<OpeningTimes>>> UpdateOpeningTimesAsync(
            int restaurantId,
            IEnumerable<OpeningTimes> openingTimes)
        {
            if (restaurantId <= 0)
            {
                return LogicResultGeneric<IEnumerable<OpeningTimes>>.InvalidInput(
                    "Invalid restaurant ID.");
            }

            if (openingTimes is null)
            {
                return LogicResultGeneric<IEnumerable<OpeningTimes>>.InvalidInput(
                    "OpeningTimes must not be null.");
            }

            var openingTimesList = openingTimes.ToList();

            if (openingTimesList.Count == 0)
            {
                return LogicResultGeneric<IEnumerable<OpeningTimes>>.InvalidInput(
                    "OpeningTimes must not be empty.");
            }

            var restaurant = await restaurantDao.FindByIdAsync(restaurantId);

            if (restaurant is null)
            {
                return LogicResultGeneric<IEnumerable<OpeningTimes>>.NotFound(
                    "Restaurant does not exist.");
            }

            foreach (OpeningTimes openingTime in openingTimesList)
            {
                openingTime.RestaurantId = restaurantId;
            }

            await openingTimeDao.ReplaceForRestaurantAsync(
                restaurantId,
                openingTimesList);

            var updatedOpeningTimes =
                await openingTimeDao.FindByRestaurantIdAsync(restaurantId);

            return LogicResultGeneric<IEnumerable<OpeningTimes>>.Success(
                updatedOpeningTimes);
        }

        public async Task<LogicResult> DeleteOpeningTimesAsync(int restaurantId, int openingTimesId)
        {
            if (restaurantId <= 0)
            {
                return LogicResult.InvalidInput("Invalid restaurant ID.");
            }

            if (openingTimesId <= 0)
            {
                return LogicResult.InvalidInput("Invalid opening times ID.");
            }

            OpeningTimes? openingTime = await openingTimeDao.FindByIdAsync(openingTimesId);

            if (openingTime is null)
            {
                return LogicResult.NotFound("OpeningTime does not exist.");
            }

            if (openingTime.RestaurantId != restaurantId)
            {
                return LogicResult.NotFound("OpeningTime does not belong to this restaurant.");
            }

            bool deleted = await openingTimeDao.DeleteAsync(openingTimesId);

            if (!deleted)
            {
                return LogicResult.Conflict("OpeningTime could not be deleted.");
            }

            return LogicResult.Success();
        }

        public async Task<OpeningTimes?> GetOpeningTimeByIdAsync(int restaurantId, int openingTimeId)
        {
            if (restaurantId <= 0 || openingTimeId <= 0)
            {
                return null;
            }

            return await openingTimeDao.FindByRestaurantIdAndOpeningTimeIdAsync(
                restaurantId,
                openingTimeId);
        }

        public async Task<LogicResultGeneric<IEnumerable<OpeningTimes>>> GetEffectiveOpeningTimesAsync(int restaurantId, DateOnly date)
        {
            if (restaurantId <= 0)
            {
                return LogicResultGeneric<IEnumerable<OpeningTimes>>.InvalidInput(
                    "Restaurant id must be greater than zero.");
            }

            var restaurant = await restaurantDao.FindByIdAsync(restaurantId);

            if (restaurant is null)
            {
                return LogicResultGeneric<IEnumerable<OpeningTimes>>.NotFound(
                    "Restaurant does not exist.");
            }

            var openingTimes = await openingTimeDao.FindEffectiveForDateAsync(restaurantId, date);

            return LogicResultGeneric<IEnumerable<OpeningTimes>>.Success(openingTimes);
        }
    }
}