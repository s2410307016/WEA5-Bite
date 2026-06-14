using BITE.Core.Entities;
using BITE.Core.Interfaces;
using BITE.Infrastructure.Dal.Common;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Runtime.CompilerServices;
using System.Text;


//  TODOs
//  change to only 1 address
//  transactions only user Data and Address


namespace BITE.Infrastructure.Dal.Ado
{
    public class AdoRestaurantDao(IConnectionFactory connectionFactory) : IRestaurantDaoAsync
    {
        private readonly AdoTemplate template = new AdoTemplate(connectionFactory);

        #region MapperFunctions

        private Restaurant MapRestaurantToRow(IDataRecord row)
        {
            return new Restaurant
            {
                Id = (int)row["Id"],
                OwnerId = (int)row["OwnerId"],
                Name = (string)row["Name"],
                Phone = row["Phone"] as string,
                Email = row["Email"] as string,
                WebhookUrl = (string)row["WebhookUrl"],
                ImageUrl = row["ImageUrl"] as string,

                Addresses = [],
                OpeningTimes = [],
                DeliveryTerms = [],
                Menus = []
            };
        }

        private Menu MapMenuToRow(IDataRecord row)
        {
            return new Menu
            {
                Id = (int)row["Id"],
                RestaurantId = (int)row["RestaurantId"],
                Title = (string)row["Title"]

            };
        }

        private static DeliveryTerms MapDeliveryTermsToRow(IDataRecord row)
        {
            return new DeliveryTerms
            {
                Id = (int)row["Id"],
                DeliveryCosts = (decimal)row["DeliveryCosts"],
                MinimumValue = (decimal)row["MinimumValue"],
                MaxDistanceInKm = (decimal)row["MaxDistanceInKm"]
            };
        }

        private static OpeningTimes MapOpeningTimeToRow(IDataRecord row)
        {
            return new OpeningTimes
            {
                Id = (int)row["Id"],

                DayOfWeek = row["DayOfWeek"] == DBNull.Value
                    ? null
                    : (DayOfWeek)(int)row["DayOfWeek"],

                Open = row["OpenFrom"] == DBNull.Value
                    ? null
                    : TimeOnly.FromTimeSpan((TimeSpan)row["OpenFrom"]),

                Close = row["OpenTo"] == DBNull.Value
                    ? null
                    : TimeOnly.FromTimeSpan((TimeSpan)row["OpenTo"]),

                IsClosed = (bool)row["IsClosed"]
            };
        }

        private static Address MapAddressToRow(IDataRecord row)
        {
            return new Address
            {
                Id = (int)row["Id"],
                Country = (string)row["Country"],
                Street = (string)row["Street"],
                Streetnumber = (int)row["StreetNumber"],
                City = (string)row["City"],
                PostalCode = (int)row["PostalCode"],

                Coordinates = new Coordinates(
                    (decimal)row["Latitude"],
                    (decimal)row["Longitude"]
                )
            };
        }

        #endregion

        #region HelperFunctions

        private async Task<int> InsertRestaurantAsync(DbConnection connection, DbTransaction transaction, Restaurant restaurant)
        {
            const string sql = """
                insert into Restaurant (OwnerId, Name, Phone, Email, WebhookUrl, ImageUrl)
                output inserted.Id
                values
                    (@OwnerId, @Name, @Phone, @Email, @WebhookUrl, @ImageUrl)
                """;

            return await template.ExecuteScalarAsync<int>(
                connection,
                transaction,
                sql,
                new QueryParameter("@OwnerId", restaurant.OwnerId),
                new QueryParameter("@Name", restaurant.Name),
                new QueryParameter("@Phone", restaurant.Phone),
                new QueryParameter("@Email", restaurant.Email),
                new QueryParameter("@WebhookUrl", restaurant.WebhookUrl),
                new QueryParameter("@ImageUrl", restaurant.ImageUrl)
            );
        }

        private async Task InsertMenuAsync(DbConnection connection, DbTransaction transaction, int restaurantId, Menu menu)
        {
            await template.ExecuteAsync(connection, transaction,
                """
                insert into Menu (RestaurantId, Title)
                values (@RestaurantId, @Title)
                """,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@Title", menu.Title)
            );
        }

        private async Task InsertDeliveryTermsAsync(DbConnection connection, DbTransaction transaction, int restaurantId, DeliveryTerms deliveryTerms)
        {
            await template.ExecuteAsync(connection, transaction,
                """
                insert into DeliveryTerms (RestaurantId, DeliveryCosts, MinimumValue, MaxDistanceInKm)
                values (@RestaurantId, @DeliveryCosts, @MinimumValue, @MaxDistanceInKm)
                """,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@DeliveryCosts", deliveryTerms.DeliveryCosts),
                new QueryParameter("@MinimumValue", deliveryTerms.MinimumValue),
                new QueryParameter("@MaxDistanceInKm", deliveryTerms.MaxDistanceInKm)
            );
        }

        private async Task InsertOpeningTimeAsync(DbConnection connection, DbTransaction transaction, int restaurantId, OpeningTimes openingTime)
        {
            await template.ExecuteAsync(connection, transaction,
                """
                insert into OpeningTimes (RestaurantId, DayOfWeek, Date, OpenFrom, OpenTo, IsClosed)
                values (@RestaurantId, @DayOfWeek, @Date, @OpenFrom, @OpenTo, @IsClosed)
                """,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@DayOfWeek", openingTime.DayOfWeek is null ? null : (int)openingTime.DayOfWeek),
                new QueryParameter("@Date", openingTime.Date?.ToDateTime(TimeOnly.MinValue)),
                new QueryParameter("@OpenFrom", openingTime.Open?.ToTimeSpan()),
                new QueryParameter("@OpenTo", openingTime.Close?.ToTimeSpan()),
                new QueryParameter("@IsClosed", openingTime.IsClosed)
            );
        }

        private async Task InsertAddressAsync(DbConnection connection, DbTransaction transaction, int restaurantId, Address address)
        {
            await template.ExecuteAsync(connection, transaction,
                """
                insert into Address (RestaurantId, Country, Street, Streetnumber, City, PostalCode, Latitude, Longitude)
                values (@RestaurantId, @Country, @Street, @Streetnumber, @City, @PostalCode, @Latitude, @Longitude)
                """,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@Country", address.Country),
                new QueryParameter("@Street", address.Street),
                new QueryParameter("@Streetnumber", address.Streetnumber),
                new QueryParameter("@City", address.City),
                new QueryParameter("@PostalCode", address.PostalCode),
                new QueryParameter("@Latitude", address.Coordinates.Latitude),
                new QueryParameter("@Longitude", address.Coordinates.Longitude)
            );
        }

        private async Task<IEnumerable<Address>> FindAddressesByRestaurantIdAsync(int restaurantId)
        {
            const string sql = """
                select Id, RestaurantId, Country, Street, StreetNumber, City, PostalCode, Latitude, Longitude
                from Address
                where RestaurantId = @RestaurantId;
                """;

            return await template.QueryAsync(
                sql,
                MapAddressToRow,
                new QueryParameter("@RestaurantId", restaurantId)
            );
        }

        private async Task<IEnumerable<OpeningTimes>> FindOpeningTimesByRestaurantIdAsync(int restaurantId)
        {
            const string sql = """
                select Id, DayOfWeek, OpenFrom, OpenTo, Date, IsClosed
                from OpeningTimes
                where RestaurantId = @RestaurantId
                """;

            return await template.QueryAsync(sql, MapOpeningTimeToRow, new QueryParameter("@RestaurantId", restaurantId));
        }

        private async Task<IEnumerable<Menu>> FindMenusByRestaurantIdAsync(int restaurantid)
        {
            const string sql = """
            select Id, RestaurantId, Title
            from Menu
            where RestaurantId = @RestaurantId
            """;

            return await template.QueryAsync(sql, MapMenuToRow, new QueryParameter("RestaurantId", restaurantid));

        }

        private async Task<IEnumerable<DeliveryTerms>> FindDeliveryTermsByRestaurantIdAsync (int restaurantId)
        {
            const string sql = """
                select Id, DeliveryCosts, MinimumValue, MaxDistanceInKm
                from DeliveryTerms
                where RestaurantId = @RestaurantId
                """;

            return await template.QueryAsync(sql, MapDeliveryTermsToRow, new QueryParameter("@RestaurantId", restaurantId));
        }

        #endregion

        public async Task<Restaurant> CreateAsync(Restaurant restaurant) // if we want to create everything at once, while creating the restaurant
        {
            await using var connection = await connectionFactory.CreateConnectionAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                restaurant.Id = await InsertRestaurantAsync(connection, transaction, restaurant);

                foreach (var address in restaurant.Addresses)
                {
                    await InsertAddressAsync(connection, transaction, restaurant.Id, address);
                }

                foreach (var openingTime in restaurant.OpeningTimes)
                {
                    await InsertOpeningTimeAsync(connection, transaction, restaurant.Id, openingTime);
                }

                foreach (var deliveryTerms in restaurant.DeliveryTerms)
                {
                    await InsertDeliveryTermsAsync(connection, transaction, restaurant.Id, deliveryTerms);
                }

                foreach (var menu in restaurant.Menus)
                {
                    await InsertMenuAsync(connection, transaction, restaurant.Id, menu);
                }

                await transaction.CommitAsync();

                return restaurant;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id) // delete on Cascade in DB thats why we just need Restaurant here - transaction if something goes wrong on cascade
        {
            await using var connection = await connectionFactory.CreateConnectionAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                int affectedRows = await template.ExecuteAsync(
                    connection,
                    transaction,
                    "delete from Restaurant where Id = @Id",
                    new QueryParameter("@Id", id)
                );

                await transaction.CommitAsync();

                return affectedRows > 0;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<Restaurant>> FindAllAsync()
        {
            const string sql = """
                select Id, OwnerId, Name, Phone, Email, WebhookUrl, ImageUrl from Restaurant
                """;

            var restaurants = (await template.QueryAsync(sql, MapRestaurantToRow)).ToList();

            foreach (var restaurant in restaurants)
            {
                restaurant.Addresses = (await FindAddressesByRestaurantIdAsync(restaurant.Id)).ToList();
                restaurant.OpeningTimes = (await FindOpeningTimesByRestaurantIdAsync(restaurant.Id)).ToList();
                restaurant.Menus = (await FindMenusByRestaurantIdAsync(restaurant.Id)).ToList();
                restaurant.DeliveryTerms = (await FindDeliveryTermsByRestaurantIdAsync(restaurant.Id)).ToList();
            }

            return restaurants;
        }

        public async Task<Restaurant?> FindByIdAsync(int id)
        {
            const string sql = """
                select Id, OwnerId, Name, Phone, Email, WebhookUrl, ImageUrl from Restaurant where Id = @Id
                """;

            Restaurant? restaurant = await template.QuerySingleAsync(
                sql, MapRestaurantToRow, new QueryParameter("Id", id)
                );

            if (restaurant is null)
            {
                return null;
            }

            restaurant.Addresses = (await FindAddressesByRestaurantIdAsync(id)).ToList();
            restaurant.OpeningTimes = (await FindOpeningTimesByRestaurantIdAsync(id)).ToList();
            restaurant.DeliveryTerms = (await FindDeliveryTermsByRestaurantIdAsync(id)).ToList();
            restaurant.Menus = (await FindMenusByRestaurantIdAsync(id)).ToList();

            return restaurant;
        }

        public async Task<bool> UpdateAsync(Restaurant restaurant)
        {
            const string sql = """
                update Restaurant
                set OwnerId = @OwnerId, Name = @Name, Phone = @Phone, Email = @Email, WebhookUrl = @WebhookUrl, ImageUrl = @ImageUrl
                where id = @Id
                """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Id", restaurant.Id),
                new QueryParameter("@OwnerId", restaurant.OwnerId),
                new QueryParameter("@Name", restaurant.Name),
                new QueryParameter("@Phone", restaurant.Phone),
                new QueryParameter("@Email", restaurant.Email),
                new QueryParameter("@WebhookUrl", restaurant.WebhookUrl),
                new QueryParameter("@ImageUrl", restaurant.ImageUrl)
            );

            return rowsAffected > 0;
        }
    }
}
