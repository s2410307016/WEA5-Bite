using BITE.Core.Entities;
using BITE.Infrastructure.Dal.Common;
using BITE.Infrastructure.Interfaces;
using System.Data;

namespace BITE.Infrastructure.Dal.Ado
{
    public class AdoDeliveryTermsDao(IConnectionFactory connectionFactory) : IDeliveryTermsDaoAsync
    {
        private readonly AdoTemplate template = new AdoTemplate(connectionFactory);

        #region Mapperfunctions

        private static DeliveryTerms MapDeliveryTermsToRow(IDataRecord row)
        {
            return new DeliveryTerms
            {
                Id = (int)row["Id"],
                RestaurantId = (int)row["RestaurantId"],
                DeliveryCosts = (decimal)row["DeliveryCosts"],
                MinimumValue = (decimal)row["MinimumValue"],
                MaxDistanceInKm = (decimal)row["MaxDistanceInKm"]
            };
        }

        #endregion Mapperfunctions

        public async Task<DeliveryTerms> CreateAsync(int restaurantId, DeliveryTerms deliveryTerms)
        {
            const string sql = """
                insert into DeliveryTerms (RestaurantId, DeliveryCosts, MinimumValue, MaxDistanceInKm)
                output inserted.Id
                values (@RestaurantId, @DeliveryCosts, @MinimumValue, @MaxDistanceInKm)
                """;

            deliveryTerms.RestaurantId = restaurantId;

            deliveryTerms.Id = await template.ExecuteScalarAsync<int>(
                sql,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@DeliveryCosts", deliveryTerms.DeliveryCosts),
                new QueryParameter("@MinimumValue", deliveryTerms.MinimumValue),
                new QueryParameter("@MaxDistanceInKm", deliveryTerms.MaxDistanceInKm)
            );

            return deliveryTerms;
        }

        public async Task<DeliveryTerms?> FindByIdAsync(int id)
        {
            const string sql = """
                select Id, RestaurantId, DeliveryCosts, MinimumValue, MaxDistanceInKm
                from DeliveryTerms
                where Id = @Id
                """;

            return await template.QuerySingleAsync(
                sql,
                MapDeliveryTermsToRow,
                new QueryParameter("@Id", id)
            );
        }

        public async Task<IEnumerable<DeliveryTerms>> FindByRestaurantIdAsync(int restaurantId)
        {
            const string sql = """
                select Id, RestaurantId, DeliveryCosts, MinimumValue, MaxDistanceInKm
                from DeliveryTerms
                where RestaurantId = @RestaurantId
                """;

            return await template.QueryAsync(
                sql,
                MapDeliveryTermsToRow,
                new QueryParameter("@RestaurantId", restaurantId)
            );
        }

        public async Task<bool> UpdateAsync(DeliveryTerms deliveryTerms)
        {
            const string sql = """
                update DeliveryTerms
                set DeliveryCosts = @DeliveryCosts,
                    MinimumValue = @MinimumValue,
                    MaxDistanceInKm = @MaxDistanceInKm
                where Id = @Id
                """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Id", deliveryTerms.Id),
                new QueryParameter("@DeliveryCosts", deliveryTerms.DeliveryCosts),
                new QueryParameter("@MinimumValue", deliveryTerms.MinimumValue),
                new QueryParameter("@MaxDistanceInKm", deliveryTerms.MaxDistanceInKm)
            );

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = """
                delete from DeliveryTerms
                where Id = @Id
                """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Id", id)
            );

            return rowsAffected > 0;
        }
    }
}