using BITE.Core.Entities;
using BITE.Infrastructure.Interfaces;
using BITE.Infrastructure.Dal.Common;
using System.Data;

namespace BITE.Infrastructure.Dal.Ado
{
    public class AdoAddressDao(IConnectionFactory connectionFactory) : IAddressDaoAsync
    {
        private readonly AdoTemplate template = new AdoTemplate(connectionFactory);

        #region Helperfunctions

        private static Address MapAddressToRow(IDataRecord row)
        {
            return new Address
            {
                Id = (int)row["Id"],
                RestaurantId = (int)row["RestaurantId"],
                Country = (string)row["Country"],
                Street = (string)row["Street"],
                StreetNumber = (string)row["StreetNumber"],
                City = (string)row["City"],
                PostalCode = (string)row["PostalCode"],
                
                Coordinates = new Coordinates(
                    (decimal)row["Latitude"],
                    (decimal)row["Longitude"]
                )
            };
        }

        #endregion Helperfunctions

        public async Task<Address> CreateAsync(int restaurantId, Address address)
        {
            const string sql = """
                insert into Address (RestaurantId, Country, Street, StreetNumber, City, PostalCode, Latitude, Longitude)
                output inserted.Id
                values (@RestaurantId, @Country, @Street, @StreetNumber, @City, @PostalCode, @Latitude, @Longitude)
                """;

            address.RestaurantId = restaurantId;

            address.Id = await template.ExecuteScalarAsync<int>(
                sql,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@Country", address.Country),
                new QueryParameter("@Street", address.Street),
                new QueryParameter("@StreetNumber", address.StreetNumber),
                new QueryParameter("@City", address.City),
                new QueryParameter("@PostalCode", address.PostalCode),
                new QueryParameter("@Latitude", address.Coordinates.Latitude),
                new QueryParameter("@Longitude", address.Coordinates.Longitude)
            );

            return address;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = "delete from address where Id = @Id";

            int rowsAffected = await template.ExecuteAsync(sql, new QueryParameter("@Id", id));

            return rowsAffected > 0;
        }

        public async Task<Address?> FindByIdAsync(int id)
        {
            const string sql = """
                select Id, RestaurantId, Country, Street, StreetNumber, City, PostalCode, Latitude, Longitude from Address where Id = @Id
                """;
            
            return await template.QuerySingleAsync(sql, MapAddressToRow, new QueryParameter("@Id", id));
        }

        public async Task<Address?> FindByRestaurantIdAsync(int restaurantId)
        {
            const string sql = """
                select Id, RestaurantId, Country, Street, StreetNumber, City, PostalCode, Latitude, Longitude
                from Address
                where RestaurantId = @RestaurantId
                """;

            return await template.QuerySingleAsync(sql, MapAddressToRow, new QueryParameter("@RestaurantId", restaurantId));
        }

        public async Task<bool> UpdateAsync(Address address)
        {
            const string sql = """
                update Address
                set Country = @Country,
                    Street = @Street,
                    StreetNumber = @StreetNumber,
                    City = @City,
                    PostalCode = @PostalCode,
                    Latitude = @Latitude,
                    Longitude = @Longitude
                where Id = @Id
                """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Country", address.Country),
                new QueryParameter("@Street", address.Street),
                new QueryParameter("@StreetNumber", address.StreetNumber),
                new QueryParameter("@City", address.City),
                new QueryParameter("@PostalCode", address.PostalCode),
                new QueryParameter("@Latitude", address.Coordinates.Latitude),
                new QueryParameter("@Longitude", address.Coordinates.Longitude),
                new QueryParameter("@Id", address.Id)
            );

            return rowsAffected > 0;
        }

        public async Task<bool> UpdateByRestaurantIdAsync(int restaurantId, Address address)
        {
            const string sql = """
                update Address
                set Country = @Country,
                    Street = @Street,
                    StreetNumber = @StreetNumber,
                    City = @City,
                    PostalCode = @PostalCode,
                    Latitude = @Latitude,
                    Longitude = @Longitude
                where RestaurantId = @RestaurantId
                """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@Country", address.Country),
                new QueryParameter("@Street", address.Street),
                new QueryParameter("@StreetNumber", address.StreetNumber),
                new QueryParameter("@City", address.City),
                new QueryParameter("@PostalCode", address.PostalCode),
                new QueryParameter("@Latitude", address.Coordinates.Latitude),
                new QueryParameter("@Longitude", address.Coordinates.Longitude)
            );

            return rowsAffected > 0;
        }
    }
}
