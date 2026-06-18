using BITE.Core.Entities;
using BITE.Infrastructure.Dal.Common;
using BITE.Infrastructure.Interfaces;
using System.Data;
using System.Data.Common;

namespace BITE.Infrastructure.Dal.Ado
{
    public class AdoRestaurantDao(IConnectionFactory connectionFactory) : IRestaurantDaoAsync
    {
        private readonly AdoTemplate template = new AdoTemplate(connectionFactory);

        #region MapperFunctions

        private static Restaurant MapRestaurantToRow(IDataRecord row)
        {
            return new Restaurant
            {
                Id = (int)row["Id"],
                Name = (string)row["Name"],
                Phone = row["Phone"] as string,
                Email = (string)row["Email"],
                ApiKeyHash = (string)row["ApiKeyHash"],
                WebhookUrl = (string)row["WebhookUrl"],
                ImageUrl = row["ImageUrl"] as string,

                // wird danach in FindByIdAsync / FindAllAsync geladen
                Address = null!,

                OpeningTimes = [],
                DeliveryTerms = [],
                Menus = []
            };
        }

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

        private static DeliveryTerms MapDeliveryTermsToRow(IDataRecord row)
        {
            return new DeliveryTerms
            {
                Id = (int)row["Id"],
                RestaurantId = (int)row["RestaurantId"],
                MinimumValue = (decimal)row["MinimumValue"],
                MaxDistanceInKm = (decimal)row["MaxDistanceInKm"],
                DeliveryCosts = (decimal)row["DeliveryCosts"]
            };
        }

        #endregion

        #region HelperFunctions

        private async Task<int> InsertRestaurantAsync(
            DbConnection connection,
            DbTransaction transaction,
            Restaurant restaurant)
        {
            const string sql = """
                insert into Restaurant (Name, Phone, Email, ApiKeyHash, WebhookUrl, ImageUrl)
                output inserted.Id
                values (@Name, @Phone, @Email, @ApiKeyHash, @WebhookUrl, @ImageUrl)
                """;

            return await template.ExecuteScalarAsync<int>(
                connection,
                transaction,
                sql,
                new QueryParameter("@Name", restaurant.Name),
                new QueryParameter("@Phone", restaurant.Phone),
                new QueryParameter("@Email", restaurant.Email),
                new QueryParameter("@ApiKeyHash", restaurant.ApiKeyHash),
                new QueryParameter("@WebhookUrl", restaurant.WebhookUrl),
                new QueryParameter("@ImageUrl", restaurant.ImageUrl)
            );
        }

        private async Task<int> InsertAddressAsync(
            DbConnection connection,
            DbTransaction transaction,
            int restaurantId,
            Address address)
        {
            const string sql = """
                insert into Address (RestaurantId, Country, Street, StreetNumber, City, PostalCode, Latitude, Longitude)
                output inserted.Id
                values (@RestaurantId, @Country, @Street, @StreetNumber, @City, @PostalCode, @Latitude, @Longitude)
                """;

            return await template.ExecuteScalarAsync<int>(
                connection,
                transaction,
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
        }
        private async Task<Address?> FindAddressByRestaurantIdAsync(int restaurantId)
        {
            const string sql = """
                select Id, RestaurantId, Country, Street, StreetNumber, City, PostalCode, Latitude, Longitude
                from Address
                where RestaurantId = @RestaurantId
                """;

            return await template.QuerySingleAsync(
                sql,
                MapAddressToRow,
                new QueryParameter("@RestaurantId", restaurantId)
            );
        }

        private async Task<bool> UpdateAddressAsync(
            DbConnection connection,
            DbTransaction transaction,
            int restaurantId,
            Address address)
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
                connection,
                transaction,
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

        private async Task<IEnumerable<DeliveryTerms>> FindDeliveryTermsByRestaurantIdAsync(int restaurantId)
        {
            const string sql = """
                select Id, RestaurantId, MinimumValue, MaxDistanceInKm, DeliveryCosts
                from DeliveryTerms
                where RestaurantId = @RestaurantId
                order by MaxDistanceInKm
                """;

            return await template.QueryAsync(
                sql,
                MapDeliveryTermsToRow,
                new QueryParameter("@RestaurantId", restaurantId)
            );
        }

        #endregion

        public async Task<Restaurant> CreateAsync(Restaurant restaurant)
        {
            await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
            await using DbTransaction transaction = await connection.BeginTransactionAsync();

            try
            {
                restaurant.Id = await InsertRestaurantAsync(
                    connection,
                    transaction,
                    restaurant
                );

                restaurant.Address.RestaurantId = restaurant.Id;

                restaurant.Address.Id = await InsertAddressAsync(
                    connection,
                    transaction,
                    restaurant.Id,
                    restaurant.Address
                );

                await transaction.CommitAsync();

                return restaurant;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = """
                delete from Restaurant
                where Id = @Id
                """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Id", id)
            );

            return rowsAffected > 0;
        }

        public async Task<IEnumerable<Restaurant>> FindAllAsync()
        {
            const string sql = """
                select Id, Name, Phone, Email, ApiKeyHash, WebhookUrl, ImageUrl
                from Restaurant
                """;

            List<Restaurant> restaurants = (await template.QueryAsync(
                sql,
                MapRestaurantToRow
            )).ToList();

            foreach (Restaurant restaurant in restaurants)
            {
                Address? address = await FindAddressByRestaurantIdAsync(restaurant.Id);

                if (address is not null)
                {
                    restaurant.Address = address;
                }

                restaurant.DeliveryTerms = (await FindDeliveryTermsByRestaurantIdAsync(restaurant.Id)).ToList();
            }

            return restaurants;
        }

        public async Task<Restaurant?> FindByIdAsync(int id)
        {
            const string sql = """
                select Id, Name, Phone, Email, ApiKeyHash, WebhookUrl, ImageUrl
                from Restaurant
                where Id = @Id
                """;

            Restaurant? restaurant = await template.QuerySingleAsync(
                sql,
                MapRestaurantToRow,
                new QueryParameter("@Id", id)
            );

            if (restaurant is null)
            {
                return null;
            }

            Address? address = await FindAddressByRestaurantIdAsync(id);

            if (address is null)
            {
                return null;
            }

            restaurant.Address = address;
            restaurant.DeliveryTerms = (await FindDeliveryTermsByRestaurantIdAsync(id)).ToList();

            return restaurant;
        }

        //public async Task<Restaurant?> FindByEmailAsync(string email)
        //{
        //    const string sql = """
        //        select Id, Name, Phone, Email, ApiKeyHash, WebhookUrl, ImageUrl
        //        from Restaurant
        //        where Email = @Email
        //        """;

        //    Restaurant? restaurant = await template.QuerySingleAsync(
        //        sql,
        //        MapRestaurantToRow,
        //        new QueryParameter("@Email", email)
        //    );

        //    if (restaurant is null)
        //    {
        //        return null;
        //    }

        //    Address? address = await FindAddressByRestaurantIdAsync(restaurant.Id);

        //    if (address is null)
        //    {
        //        return null;
        //    }

        //    restaurant.Address = address;

        //    return restaurant;
        //}

        //public async Task<Restaurant?> FindByApiKeyHashAsync(string apiKeyHash)
        //{
        //    const string sql = """
        //        select Id, Name, Phone, Email, ApiKeyHash, WebhookUrl, ImageUrl
        //        from Restaurant
        //        where ApiKeyHash = @ApiKeyHash
        //        """;

        //    Restaurant? restaurant = await template.QuerySingleAsync(
        //        sql,
        //        MapRestaurantToRow,
        //        new QueryParameter("@ApiKeyHash", apiKeyHash)
        //    );

        //    if (restaurant is null)
        //    {
        //        return null;
        //    }

        //    Address? address = await FindAddressByRestaurantIdAsync(restaurant.Id);

        //    if (address is null)
        //    {
        //        return null;
        //    }

        //    restaurant.Address = address;

        //    return restaurant;
        //}

        public async Task<bool> UpdateAsync(Restaurant restaurant)
        {
            await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
            await using DbTransaction transaction = await connection.BeginTransactionAsync();

            try
            {
                const string sql = """
                    update Restaurant
                    set Name = @Name,
                        Phone = @Phone,
                        Email = @Email,
                        ApiKeyHash = @ApiKeyHash,
                        WebhookUrl = @WebhookUrl,
                        ImageUrl = @ImageUrl
                    where Id = @Id
                    """;

                int restaurantRowsAffected = await template.ExecuteAsync(
                    connection,
                    transaction,
                    sql,
                    new QueryParameter("@Id", restaurant.Id),
                    new QueryParameter("@Name", restaurant.Name),
                    new QueryParameter("@Phone", restaurant.Phone),
                    new QueryParameter("@Email", restaurant.Email),
                    new QueryParameter("@ApiKeyHash", restaurant.ApiKeyHash),
                    new QueryParameter("@WebhookUrl", restaurant.WebhookUrl),
                    new QueryParameter("@ImageUrl", restaurant.ImageUrl)
                );

                if (restaurantRowsAffected == 0)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                bool addressUpdated = await UpdateAddressAsync(
                    connection,
                    transaction,
                    restaurant.Id,
                    restaurant.Address
                );

                if (!addressUpdated)
                {
                    await transaction.RollbackAsync();
                    return false;
                }

                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}