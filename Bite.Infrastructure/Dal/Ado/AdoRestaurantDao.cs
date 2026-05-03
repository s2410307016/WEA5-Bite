using BITE.Core.Entities;
using BITE.Core.Interfaces;
using BITE.Infrastructure.Dal.Common;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace BITE.Infrastructure.Dal.Ado
{
    public class AdoRestaurantDao(IConnectionFactory connectionFactory) : IRestaurantDaoAsync
    {
        public Task<Restaurant> CreateAsync(Restaurant restaurant)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Restaurant>> FindAllAsync()
        {
            var result = new List<Restaurant>();

            await using var connection = await connectionFactory.CreateConnectionAsync();

            await using var command = connection.CreateCommand();
            command.CommandText = "select Id, OwnerId, Name, Phone, Email, WebhookUrl, ImageUrl from Restaurant";

            await using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    int id = (int)reader["Id"];

                    var restaurant = new Restaurant
                    {
                        Id = id,
                        OwnerId = (int)reader["OwnerId"],
                        Name = (string)reader["Name"],
                        Phone = reader["Phone"] as string,
                        Email = reader["Email"] as string,
                        WebhookUrl = (string)reader["WebhookUrl"],
                        ImageUrl = reader["ImageUrl"] as string,

                        Addresses = new List<Address>(),
                        OpeningTimes = new List<OpeningTime>(),
                        DeliveryTerms = new List<DeliveryTerms>(),
                        Menus = new List<Menu>()
                    };

                    result.Add(restaurant);
                }
            }

            foreach (var restaurant in result)
            {
                restaurant.Addresses = (await FindAddressesByRestaurantId(connection, restaurant.Id)).ToList();
                restaurant.OpeningTimes = (await FindOpeningTimesByRestaurantId(connection, restaurant.Id)).ToList();
                restaurant.Menus = (await FindMenusByRestaurantId(connection, restaurant.Id)).ToList();
                restaurant.DeliveryTerms = (await FindDeliveryTermsByRestaurantId(connection, restaurant.Id)).ToList();
            }

            return result;
        }

        private async Task<IEnumerable<Address>> FindAddressesByRestaurantId(DbConnection connection, int restaurantId)
        {
            var result = new List<Address>();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, RestaurantId, Country, Street, StreetNumber, City, PostalCode, Latitude, Longitude
                FROM Address
                WHERE RestaurantId = @RestaurantId;
                    ";

            var parameter = command.CreateParameter();
            parameter.ParameterName = "@RestaurantId";
            parameter.Value = restaurantId;
            command.Parameters.Add(parameter);

            await using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    result.Add(new Address
                    {
                        Id = (int)reader["Id"],
                        RestaurantId = (int)reader["RestaurantId"],
                        Country = (string)reader["Country"],
                        Street = (string)reader["Street"],
                        Streetnumber = (int)reader["StreetNumber"],
                        City = (string)reader["City"],
                        PostalCode = (int)reader["PostalCode"],

                        Coordinates = new Coordinates(
                            latitude: (decimal)reader["Latitude"],
                            longitude: (decimal)reader["Longitude"]
                        )
                    });
                }
            }

            return result;
        }

        private async Task<IEnumerable<OpeningTime>> FindOpeningTimesByRestaurantId(DbConnection connection, int restaurantId )
        {
            var result = new List<OpeningTime>();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                select Id, DayOfWeek, OpenFrom, OpenTo, Date, IsClosed
                from OpeningTimes
                where RestaurantId = @RestaurantId
                ";

            var parameter = command.CreateParameter();
            parameter.ParameterName = "@RestaurantId";
            parameter.Value = restaurantId;
            command.Parameters.Add(parameter);

            await using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    result.Add(new OpeningTime
                    {
                        Id = (int)reader["Id"],
                        DayOfWeek = reader["DayOfWeek"] == DBNull.Value
                            ? null
                            : (DayOfWeek)(int)reader["DayOfWeek"],

                        Open = reader["OpenFrom"] == DBNull.Value
                            ? null
                            : TimeOnly.FromTimeSpan((TimeSpan)reader["OpenFrom"]),

                        Close = reader["OpenTo"] == DBNull.Value
                            ? null
                            : TimeOnly.FromTimeSpan((TimeSpan)reader["OpenTo"]),

                        //Date = reader["Date"] == DBNull.Value                         // not yet implemented, its in the DB though
                        //    ? null
                        //    : DateOnly.FromDateTime((DateTime)reader["Date"]),

                        IsClosed = (bool)reader["IsClosed"]
                    });
                }
            }

            return result;
        }

        private async Task<IEnumerable<Menu>> FindMenusByRestaurantId(DbConnection connection, int restaurantid)
        {
            var result = new List<Menu>();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                select Id, RestaurantId, Title
                from Menu
                where RestaurantId = @RestaurantId
                ";

            var parameter = command.CreateParameter();
            parameter.ParameterName = "@RestaurantId";
            parameter.Value = restaurantid;
            command.Parameters.Add(parameter);

            await using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    result.Add(new Menu
                    {
                        Id = (int)reader["Id"],
                        RestaurantId = (int)reader["RestaurantId"],
                        Title = (string)reader["Title"]
                    });
                }
            }

            return result;
        }

        private async Task<IEnumerable<DeliveryTerms>> FindDeliveryTermsByRestaurantId (DbConnection connection, int restaurantId)
        {
            var result = new List<DeliveryTerms>();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                select Id, DeliveryCosts, MinimumValue, MaxDistanceInKm
                from DeliveryTerms
                where RestaurantId = @RestaurantId
                ";

            var parameter = command.CreateParameter();
            parameter.ParameterName = "@RestaurantId";
            parameter.Value = restaurantId;
            command.Parameters.Add (parameter);

            await using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    result.Add(new DeliveryTerms
                    {
                        Id = (int)reader["Id"],
                        DeliveryCosts = (decimal)reader["DeliveryCosts"],
                        MinimumValue = (decimal)reader["MinimumValue"],
                        MaxDistanceInKm = (decimal)reader["MaxDistanceInKm"]
                    });

                }
            }

            return result;
        }

        public Task<Restaurant?> FindByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAsync(Restaurant restaurant)
        {
            throw new NotImplementedException();
        }
    }
}
