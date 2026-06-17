//using BITE.Core.Entities;
//using BITE.Infrastructure.Dal.Ado;
//using BITE.Infrastructure.Dal.Common;
//using Microsoft.Extensions.Configuration;

//namespace BITE.IntegrationTests.Infrastructure;

//public class AdoRestaurantDaoTests // DI is not working with Tests in XUnit, so we create Factory
//{
//    private IConnectionFactory CreateFactory()
//    {
//        var config = new ConfigurationBuilder()
//            .AddJsonFile("appsettings.json")
//            .Build();

//        return DefaultConnectionFactory.FromConfiguration(
//            config,
//            "BiteDb",
//            "ProviderName"
//        );
//    }

//    [Fact]
//    public async Task FindAllAsync_ContainsExpectedRestaurant()
//    {
//        var factory = CreateFactory();
//        var dao = new AdoRestaurantDao(factory);

//        var restaurants = (await dao.FindAllAsync()).ToList();

//        var restaurant = restaurants.SingleOrDefault(r => r.Name == "Pizzi Flitzi");

//        Assert.NotNull(restaurant);
//        Assert.Equal("Pizzi Flitzi", restaurant.Name);
//        Assert.Equal(1, restaurant.OwnerId);
//        Assert.Equal("Enns", restaurant.Addresses.First().City);
//        Assert.Equal("1er Menü", restaurant.Menus.First().Title);
//        Assert.Equal("456789123", restaurant.Phone);
//        Assert.Equal("pflitzi@test.at", restaurant.Email);
//        Assert.Equal("pitziWebhooktest", restaurant.WebhookUrl);
//        Assert.Equal("ImageUrltest", restaurant.ImageUrl);

//        var openingTime = restaurant.OpeningTimes.Single(o => o.DayOfWeek == DayOfWeek.Sunday);

//        Assert.Equal(new TimeOnly(8, 0), openingTime.Open);
//        Assert.Equal(new TimeOnly(22, 0), openingTime.Close);

//        Assert.NotNull(restaurant.DeliveryTerms);

//        Assert.Contains(
//            restaurant.DeliveryTerms,
//            d => d.MinimumValue == 5m
//              && d.MaxDistanceInKm == 3m
//              && d.DeliveryCosts == 2.50m
//        );
//    }

//    [Fact]
//    public async Task FindByIdAsync_ReturnsCorrectRestaurant()
//    {
//        var factory = CreateFactory();
//        var dao = new AdoRestaurantDao(factory);

//        var restaurant = await dao.FindByIdAsync(2);

//        Assert.NotNull(restaurant);

//        Assert.Equal(2, restaurant.Id);
//        Assert.Equal(2, restaurant.OwnerId);
//        Assert.Equal("Hubers Salat", restaurant.Name);
//        Assert.Equal("12233445", restaurant.Phone);
//        Assert.Equal("huber@salat.at", restaurant.Email);
//        Assert.Equal("huberWebhooktest", restaurant.WebhookUrl);
//        Assert.Null(restaurant.ImageUrl);

//        Assert.NotNull(restaurant.Addresses);
//        var address = Assert.Single(restaurant.Addresses);
//        Assert.Equal("Austria", address.Country);
//        Assert.Equal("Nebenstraße", address.Street);
//        Assert.Equal(60, address.Streetnumber);
//        Assert.Equal("Enns", address.City);
//        Assert.Equal(4470, address.PostalCode);
//        Assert.Equal(10.10m, address.Coordinates.Latitude);
//        Assert.Equal(35.35m, address.Coordinates.Longitude);

//        Assert.NotNull(restaurant.Menus);
//        Assert.Equal(2, restaurant.Menus.Count);
//        Assert.Contains(restaurant.Menus, m => m.Title == "Hauptmenü");
//        Assert.Contains(restaurant.Menus, m => m.Title == "Abendmenü");

//        Assert.NotNull(restaurant.OpeningTimes);
//        Assert.Equal(10, restaurant.OpeningTimes.Count);

//        Assert.Contains(
//            restaurant.OpeningTimes,
//            o => o.DayOfWeek == DayOfWeek.Sunday
//              && o.Open == new TimeOnly(10, 0)
//              && o.Close == new TimeOnly(14, 0)
//        );

//        Assert.Contains(
//            restaurant.OpeningTimes,
//            o => o.DayOfWeek == DayOfWeek.Sunday
//              && o.Open == new TimeOnly(17, 0)
//              && o.Close == new TimeOnly(22, 0)
//        );

//        Assert.NotNull(restaurant.DeliveryTerms);
//        Assert.Equal(2, restaurant.DeliveryTerms.Count);

//        Assert.Contains(
//            restaurant.DeliveryTerms,
//            d => d.MinimumValue == 10m
//              && d.MaxDistanceInKm == 10m
//              && d.DeliveryCosts == 3.50m
//        );

//        Assert.Contains(
//            restaurant.DeliveryTerms,
//            d => d.MinimumValue == 20m
//              && d.MaxDistanceInKm == 20m
//              && d.DeliveryCosts == 6.00m
//        );
//    }

//    [Fact]
//    public async Task FindByIdAsync_WithUnknownId_ReturnsNull()
//    {
//        var factory = CreateFactory();
//        var dao = new AdoRestaurantDao(factory);

//        var restaurant = await dao.FindByIdAsync(99999);

//        Assert.Null(restaurant);
//    }

//    [Fact]
//    public async Task CreateAsync_InsertsRestaurant()
//    {
//        var factory = CreateFactory();
//        var dao = new AdoRestaurantDao(factory);

//        var restaurant = new Restaurant
//        {
//            OwnerId = 1,
//            Name = "Test Restaurant",
//            Phone = "0123456789",
//            Email = "test@restaurant.at",
//            WebhookUrl = "testWebhook",
//            ImageUrl = null,

//            Addresses =
//            [
//                new Address
//            {
//                Country = "Austria",
//                Street = "Teststraße",
//                Streetnumber = 123,
//                City = "Linz",
//                PostalCode = 4020,
//                Coordinates = new Coordinates(48.30m, 14.29m)
//            }
//            ],

//            OpeningTimes =
//            [
//                new OpeningTimes
//            {
//                DayOfWeek = DayOfWeek.Monday,
//                Open = new TimeOnly(8, 0),
//                Close = new TimeOnly(18, 0)
//            }
//            ],

//            DeliveryTerms =
//            [
//                new DeliveryTerms
//            {
//                MinimumValue = 15m,
//                MaxDistanceInKm = 5m,
//                DeliveryCosts = 3.50m
//            }
//            ],

//            Menus =
//            [
//                new Menu
//            {
//                Title = "Testmenü"
//            }
//            ]
//        };

//        var createdRestaurant = await dao.CreateAsync(restaurant);
//        try
//        {
//            Assert.True(createdRestaurant.Id > 0);

//            var restaurantFromDb = await dao.FindByIdAsync(createdRestaurant.Id);

//            Assert.NotNull(restaurantFromDb);

//            Assert.Equal("Test Restaurant", restaurantFromDb.Name);
//            Assert.Equal(1, restaurantFromDb.OwnerId);
//            Assert.Equal("0123456789", restaurantFromDb.Phone);
//            Assert.Equal("test@restaurant.at", restaurantFromDb.Email);
//            Assert.Equal("testWebhook", restaurantFromDb.WebhookUrl);
//            Assert.Null(restaurantFromDb.ImageUrl);

//            var address = Assert.Single(restaurantFromDb.Addresses);
//            Assert.Equal("Austria", address.Country);
//            Assert.Equal("Teststraße", address.Street);
//            Assert.Equal(123, address.Streetnumber);
//            Assert.Equal("Linz", address.City);
//            Assert.Equal(4020, address.PostalCode);
//            Assert.Equal(48.30m, address.Coordinates.Latitude);
//            Assert.Equal(14.29m, address.Coordinates.Longitude);

//            var openingTime = Assert.Single(restaurantFromDb.OpeningTimes);
//            Assert.Equal(DayOfWeek.Monday, openingTime.DayOfWeek);
//            Assert.Equal(new TimeOnly(8, 0), openingTime.Open);
//            Assert.Equal(new TimeOnly(18, 0), openingTime.Close);

//            Assert.NotNull(restaurantFromDb.DeliveryTerms);
//            var deliveryTerms = Assert.Single(restaurantFromDb.DeliveryTerms);
//            Assert.Equal(15m, deliveryTerms.MinimumValue);
//            Assert.Equal(5m, deliveryTerms.MaxDistanceInKm);
//            Assert.Equal(3.50m, deliveryTerms.DeliveryCosts);

//            var menu = Assert.Single(restaurantFromDb.Menus);
//            Assert.Equal("Testmenü", menu.Title);
//        } finally
//        {
//            await dao.DeleteAsync(createdRestaurant.Id);
//        }
//    }

//    [Fact]
//    public async Task DeleteAsync_RemovesRestaurant()
//    {
//        var factory = CreateFactory();
//        var dao = new AdoRestaurantDao(factory);

//        var restaurant = new Restaurant
//        {
//            OwnerId = 1,
//            Name = "Restaurant To Delete",
//            Phone = "0123456789",
//            Email = "delete@test.at",
//            WebhookUrl = "deleteWebhook",
//            ImageUrl = null,

//            Addresses =
//            [
//                new Address
//            {
//                Country = "Austria",
//                Street = "Delete-Straße",
//                Streetnumber = 1,
//                City = "Linz",
//                PostalCode = 4020,
//                Coordinates = new Coordinates(48.30m, 14.29m)
//            }
//            ],

//            OpeningTimes =
//            [
//                new OpeningTimes
//            {
//                DayOfWeek = DayOfWeek.Monday,
//                Open = new TimeOnly(8, 0),
//                Close = new TimeOnly(18, 0)
//            }
//            ],

//            DeliveryTerms =
//            [
//                new DeliveryTerms
//            {
//                MinimumValue = 10m,
//                MaxDistanceInKm = 5m,
//                DeliveryCosts = 2.50m
//            }
//            ],

//            Menus =
//            [
//                new Menu
//            {
//                Title = "Delete Menü"
//            }
//            ]
//        };

//        var createdRestaurant = await dao.CreateAsync(restaurant);

//        var deleted = await dao.DeleteAsync(createdRestaurant.Id);

//        Assert.True(deleted);

//        var restaurantFromDb = await dao.FindByIdAsync(createdRestaurant.Id);

//        Assert.Null(restaurantFromDb);
//    }

//    [Fact]
//    public async Task UpdateAsync_UpdatesRestaurantData()
//    {
//        var factory = CreateFactory();
//        var dao = new AdoRestaurantDao(factory);

//        var restaurant = await dao.FindByIdAsync(2);

//        Assert.NotNull(restaurant);

//        var originalName = restaurant.Name;
//        var originalPhone = restaurant.Phone;
//        var originalEmail = restaurant.Email;
//        var originalWebhookUrl = restaurant.WebhookUrl;
//        var originalImageUrl = restaurant.ImageUrl;

//        try
//        {
//            restaurant.Name = "Hubers Salat Updated";
//            restaurant.Phone = "999999";
//            restaurant.Email = "updated@salat.at";
//            restaurant.WebhookUrl = "updatedWebhook";
//            restaurant.ImageUrl = "updatedImageUrl";

//            var updated = await dao.UpdateAsync(restaurant);

//            Assert.True(updated);

//            var restaurantFromDb = await dao.FindByIdAsync(2);

//            Assert.NotNull(restaurantFromDb);

//            Assert.Equal("Hubers Salat Updated", restaurantFromDb.Name);
//            Assert.Equal("999999", restaurantFromDb.Phone);
//            Assert.Equal("updated@salat.at", restaurantFromDb.Email);
//            Assert.Equal("updatedWebhook", restaurantFromDb.WebhookUrl);
//            Assert.Equal("updatedImageUrl", restaurantFromDb.ImageUrl);
//        }
//        finally
//        {
//            restaurant.Name = originalName;
//            restaurant.Phone = originalPhone;
//            restaurant.Email = originalEmail;
//            restaurant.WebhookUrl = originalWebhookUrl;
//            restaurant.ImageUrl = originalImageUrl;

//            await dao.UpdateAsync(restaurant);
//        }
//    }
//}