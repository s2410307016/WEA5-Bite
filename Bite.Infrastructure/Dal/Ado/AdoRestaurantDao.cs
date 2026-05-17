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

namespace BITE.Infrastructure.Dal.Ado
{
    public class AdoRestaurantDao(IConnectionFactory connectionFactory) : IRestaurantDaoAsync
    {
        private readonly AdoTemplate template = new AdoTemplate(connectionFactory);

        #region "MapperFunctions"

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

        private static OpeningTime MapOpeningTimeToRow(IDataRecord row)
        {
            return new OpeningTime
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

        #region "HelperFunctions

        private static void AddParameter(DbCommand command, string name, object? value)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }

        private async Task<int> InsertRestaurantAsync(DbConnection connection, DbTransaction transaction, Restaurant restaurant)
        {
            const string sql = """
                insert into Restaurant (OwnerId, Name, Phone, Email, WebhookUrl, ImageUrl)
                output inserted.Id
                values
                    (@OwnerId, @Name, @Phone, @Email, @WebhookUrl, @ImageUrl)
                """;

            object? result = await template.ExecuteScalarAsync(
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

            return (int)result!; // DB garantuees an id
        }

        private async Task InsertMenuAsync(DbConnection connection, DbTransaction transaction, int restaurantId, Menu menu)
        {
            await using var command = connection.CreateCommand();
            command.Transaction = transaction;

            command.CommandText = """
                insert into Menu (RestaurantId, Title)
                values (@RestaurantId, @Title)
                """;

            AddParameter(command, "@RestaurantId", restaurantId);
            AddParameter(command, "@Title", menu.Title);

            await command.ExecuteNonQueryAsync();
        }

        private async Task InsertDeliveryTermsAsync(DbConnection connection, DbTransaction transaction, int restaurantId, DeliveryTerms deliveryTerms)
        {
            await using var command = connection.CreateCommand();
            command.Transaction = transaction;

            command.CommandText = """
                insert into DeliveryTerms (RestaurantId, DeliveryCosts, MinimumValue, MaxDistanceInKm)
                values (@RestaurantId, @DeliveryCosts, @MinimumValue, @MaxDistanceInKm)
                """;

            AddParameter(command, "@RestaurantId", restaurantId);
            AddParameter(command, "@DeliveryCosts", deliveryTerms.DeliveryCosts);
            AddParameter(command, "@MinimumValue", deliveryTerms.MinimumValue);
            AddParameter(command, "@MaxDistanceInKm", deliveryTerms.MaxDistanceInKm);

            await command.ExecuteNonQueryAsync();
        }

        private async Task InsertOpeningTimeAsync(DbConnection connection, DbTransaction transaction, int restaurantId, OpeningTime openingTime)
        {
            await using var command = connection.CreateCommand();
            command.Transaction = transaction;

            command.CommandText = """
                insert into OpeningTimes (RestaurantId, DayOfWeek, Date, OpenFrom, OpenTo, IsClosed)
                values (@RestaurantId, @DayOfWeek, @Date, @OpenFrom, @OpenTo, @IsClosed)
                """;

            AddParameter(command, "@RestaurantId", restaurantId);
            AddParameter(command, "@DayOfWeek", openingTime.DayOfWeek is null ? null : (int)openingTime.DayOfWeek);
            AddParameter(command, "@Date", openingTime.Date?.ToDateTime(TimeOnly.MinValue));
            AddParameter(command, "@OpenFrom", openingTime.Open?.ToTimeSpan());
            AddParameter(command, "@OpenTo", openingTime.Close?.ToTimeSpan());
            AddParameter(command, "@IsClosed", openingTime.IsClosed);

            await command.ExecuteNonQueryAsync();
        }

        private async Task InsertAddressAsync(DbConnection connection, DbTransaction transaction, int restaurantId, Address address)
        {
            await using var command = connection.CreateCommand();
            command.Transaction = transaction;

            command.CommandText = """
                insert into Address (RestaurantId, Country, Street, Streetnumber, City, PostalCode, Latitude, Longitude)
                values (@RestaurantId, @Country, @Street, @Streetnumber, @City, @PostalCode, @Latitude, @Longitude)
                """;

            AddParameter(command, "@RestaurantId", restaurantId);
            AddParameter(command, "@Country", address.Country);
            AddParameter(command, "@Street", address.Street);
            AddParameter(command, "@Streetnumber", address.Streetnumber);
            AddParameter(command, "@City", address.City);
            AddParameter(command, "@PostalCode", address.PostalCode);
            AddParameter(command, "@Latitude", address.Coordinates.Latitude);
            AddParameter(command, "@Longitude", address.Coordinates.Longitude);

            await command.ExecuteNonQueryAsync();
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

        private async Task<IEnumerable<OpeningTime>> FindOpeningTimesByRestaurantIdAsync(int restaurantId)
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

        public async Task<Restaurant> CreateAsync(Restaurant restaurant)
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

                if (restaurant.DeliveryTerms is not null)
                {
                    foreach (var deliveryTerms in restaurant.DeliveryTerms)
                    {
                        await InsertDeliveryTermsAsync(connection, transaction, restaurant.Id, deliveryTerms);
                    }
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

        public async Task<bool> DeleteAsync(int id)
        {
            await using var connection = await connectionFactory.CreateConnectionAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            try
            {
                await template.ExecuteAsync(
                    connection,
                    transaction,
                    "delete from Address where RestaurantId = @Id",
                    new QueryParameter("@Id", id));

                await template.ExecuteAsync(
                    connection,
                    transaction,
                    "delete from OpeningTimes where RestaurantId = @Id",
                    new QueryParameter("@Id", id));

                await template.ExecuteAsync(
                    connection,
                    transaction,
                    "delete from DeliveryTerms where RestaurantId = @Id",
                    new QueryParameter("@Id", id));

                await template.ExecuteAsync(
                    connection,
                    transaction,
                    "delete from Menu where RestaurantId = @Id",
                    new QueryParameter("@Id", id));

                var affectedRows = await template.ExecuteAsync(
                    connection,
                    transaction,
                    "delete from Restaurant where Id = @Id",
                    new QueryParameter("@Id", id));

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
