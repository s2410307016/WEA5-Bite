//using System;
//using System.Collections.Generic;
//using System.Linq;
//using BITE.Core.Entities;
//using BITE.Core.Interfaces;

//namespace BITE.Infrastructure.Dal.InMemory
//{
//    public class SimpleRestaurantDao : IRestaurantDao
//    {
//        private readonly IList<Restaurant> restaurantList;

//        public SimpleRestaurantDao()
//        {
//            restaurantList = new List<Restaurant>
//            {
//                new Restaurant
//                {
//                    Id = 1,
//                    OwnerId = 1,
//                    Name = "Pizzi Flitzi",
//                    Phone = "456789123",
//                    Email = "pflitzi@test.at",
//                    WebhookUrl = "https://example.com/webhook/pizzi-flitzi",
//                    ImageUrl = null,

//                    Addresses = new List<Address>
//                    {
//                        new Address
//                        {
//                            Id = 1,
//                            Country = "Austria",
//                            Street = "Schnellstraße",
//                            Streetnumber = 10,
//                            City = "Enns",
//                            PostalCode = 4470,
//                            Coordinates = new Coordinates(69.420m, 67.67m)
//                        }
//                    }
//                }
//            };
//        }

//        public Restaurant Create(Restaurant restaurant)
//        {
//            restaurant.Id = restaurantList.Any() ? restaurantList.Max(r => r.Id) + 1 : 1;
//            restaurantList.Add(restaurant);
//            return restaurant;
//        }

//        public bool Delete(int id)
//        {
//            Restaurant? exists = FindById(id);
//            if (exists is null)
//            {
//                return false;
//            }
//            restaurantList.Remove(exists);
//            return true;
//        }

//        public IEnumerable<Restaurant> FindAll()
//        {
//            return restaurantList;
//        }

//        public Restaurant? FindById(int id)
//        {
//            return restaurantList.FirstOrDefault(r => r.Id == id);
//        }

//        public bool Update(Restaurant restaurant)
//        {
//            Restaurant? exists = FindById(restaurant.Id);
//            if (exists is null)
//            {
//                return false;
//            }

//            exists.OwnerId = restaurant.OwnerId;
//            exists.Name = restaurant.Name;
//            exists.Addresses = restaurant.Addresses;
//            exists.Menus = restaurant.Menus;
//            exists.Email = restaurant.Email;
//            exists.Phone = restaurant.Phone;
//            exists.WebhookUrl = restaurant.WebhookUrl;
//            exists.ImageUrl = restaurant.ImageUrl;
//            exists.OpeningTimes = restaurant.OpeningTimes;
//            exists.DeliveryTerms = restaurant.DeliveryTerms;

//            return true;
//        }
//    }
//}