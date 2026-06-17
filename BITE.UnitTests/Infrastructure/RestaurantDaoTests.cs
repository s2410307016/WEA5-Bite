//using BITE.Core.Entities;
//using BITE.Infrastructure.Dal.InMemory;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace BITE.Tests.Infrastructure
//{
//    public class RestaurantDaoTests
//    {
//        [Fact]
//        public void Create_AddsRestaurant()
//        {
//            // Arrange

//            var dao = new SimpleRestaurantDao();

//            var restaurant = new Restaurant
//            {
//                OwnerId = 1,
//                Name = "Test Restaurant",
//                WebhookUrl = "TestHookUrl",
//                Addresses = new List<Address>
//                {
//                    new Address
//                    {
//                        Country = "Austria",
//                        Street = "Test Street",
//                        Streetnumber = 42,
//                        City = "Linz",
//                        PostalCode = 4020,
//                        Coordinates = new Coordinates(42m, 42m)
//                    }

//                }
//            };

//            // Act

//            var created = dao.Create(restaurant);

//            // Assert

//            Assert.NotNull(created);
//            Assert.True(created.Id == 2);
//        }

//        [Fact]
//        public void FindAll()
//        {
//            // Arrange
//            var dao = new SimpleRestaurantDao();

//            // Act

//            var restaurants = dao.FindAll().ToList();

//            // Assert

//            Assert.Single(restaurants);
//            Assert.Equal("Pizzi Flitzi", restaurants[0].Name);
//        }

//        [Fact]
//        public void Delete_RemovesRestaurant()
//        {
//            // Arrange
//            var dao = new SimpleRestaurantDao();

//            var restaurant = new Restaurant
//            {
//                OwnerId = 1,
//                Name = "Test Restaurant",
//                WebhookUrl = "TestHookUrl",
//                Addresses = new List<Address>
//                {
//                    new Address
//                    {
//                        Country = "Austria",
//                        Street = "Test Street",
//                        Streetnumber = 42,
//                        City = "Linz",
//                        PostalCode = 4020,
//                        Coordinates = new Coordinates(42m, 42m)
//                    }

//                }
//            };

//            var created = dao.Create(restaurant);

//            // Act

//            var result = dao.Delete(created.Id);

//            // Assert

//            Assert.True(result);
//            Assert.Null(dao.FindById(created.Id));
//        }

//        [Fact]
//        public void FindById_returnsCorrectRestaurant()
//        {
//            // Arrange
//            var dao = new SimpleRestaurantDao();

//            var restaurant = new Restaurant
//            {
//                OwnerId = 1,
//                Name = "Test Restaurant",
//                WebhookUrl = "TestHookUrl",
//                Addresses = new List<Address>
//                {
//                    new Address
//                    {
//                        Country = "Austria",
//                        Street = "Test Street",
//                        Streetnumber = 42,
//                        City = "Linz",
//                        PostalCode = 4020,
//                        Coordinates = new Coordinates(42m, 42m)
//                    }

//                }
//            };

//            var createdRestaurant = dao.Create(restaurant);

//            // Act
//            var restaurantLookup = dao.FindById(restaurant.Id);

//            // Assert
//            Assert.NotNull(restaurantLookup);
//            Assert.Equal(restaurant.Id, restaurantLookup.Id);
//            Assert.Equal("Test Restaurant", restaurantLookup.Name);
//        }

//        [Fact]
//        public void Update_RestaurantValuesWillChangeCorrectly()
//        {
//            // Arrange
//            var dao = new SimpleRestaurantDao();

//            var createdRestaurant = dao.Create(new Restaurant
//            {
//                OwnerId = 1,
//                Name = "Test Restaurant",
//                WebhookUrl = "TestHookUrl",
//                Addresses = new List<Address>
//                {
//                    new Address
//                    {
//                        Country = "Austria",
//                        Street = "Test Street",
//                        Streetnumber = 42,
//                        City = "Linz",
//                        PostalCode = 4020,
//                        Coordinates = new Coordinates(42m, 42m)
//                    }
//                }
//            });

//            var updateToRestaurant = new Restaurant
//            {
//                Id = createdRestaurant.Id,
//                OwnerId = 2,
//                Name = "Test Update",
//                WebhookUrl = "UrlTest",
//                Addresses = new List<Address>
//                {
//                    new Address
//                    {
//                        Country = "Germany",
//                        Street = "Street",
//                        Streetnumber = 69,
//                        City = "Nuernberg",
//                        PostalCode = 85025,
//                        Coordinates = new Coordinates(1m, 1m)
//                    }
//                }
//            };

//            // Act
//            var result = dao.Update(updateToRestaurant);
//            var updated = dao.FindById(createdRestaurant.Id);

//            // Assert
//            Assert.True(result);
//            Assert.NotNull(updated);
//            Assert.Equal("Test Update", updated.Name);
//            Assert.Equal(2, updated.OwnerId);
//            Assert.Equal("UrlTest", updated.WebhookUrl);
//            Assert.Equal("Germany", updated.Addresses[0].Country);
//            Assert.Equal("Nuernberg", updated.Addresses[0].City);
//        }
//    }
//}
