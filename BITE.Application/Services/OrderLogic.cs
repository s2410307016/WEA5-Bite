using BITE.Application.Interfaces;
using BITE.Application.Results;
using BITE.Core.Entities;
using BITE.Core.Enums;
using BITE.Core.Interfaces;
using System.Security.Cryptography;

namespace BITE.Application.Services
{
    public class OrderLogic(IOrderDaoAsync orderDao, IMenuItemDaoAsync menuItemDao, IRestaurantDaoAsync restaurantDao) : IOrderLogic
    {
        public async Task<LogicResultGeneric<List<Order>>> FindOrdersByRestaurantIdAsync(int restaurantId)
        {
            if (restaurantId <= 0)
            {
                return LogicResultGeneric<List<Order>>.InvalidInput($"Restaurant ID must be greater than zero.");
            }

            var orders = await orderDao.FindByRestaurantIdAsync(restaurantId);

            return LogicResultGeneric<List<Order>>.Success(orders.ToList());
        }

        public async Task<LogicResultGeneric<Order>> FindOrderByIdAsync(int restaurantId, int orderId)
        {
            if (restaurantId <= 0)
            {
                return LogicResultGeneric<Order>.InvalidInput($"Restaurant ID must be greater than zero.");
            }

            if (orderId <= 0)
            {
                return LogicResultGeneric<Order>.InvalidInput("Order ID must be greater than zero.");
            }

            var order = await orderDao.FindByIdAsync(restaurantId, orderId);

            if (order is null || order.RestaurantId != restaurantId)
            {
                return LogicResultGeneric<Order>.NotFound($"Order with id {orderId} does not exist for restaurant with ID {restaurantId}.");
            }

            return LogicResultGeneric<Order>.Success(order);
        }
        public async Task<LogicResultGeneric<Order>> FindOrderByTokenAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token) || token.Length != 43)
            {
                return LogicResultGeneric<Order>.InvalidInput("Invalid token.");
            }

            var existingOrder = await orderDao.FindByTokenAsync(token);

            if (existingOrder is null)
            {
                return LogicResultGeneric<Order>.NotFound("Order not found.");
            }

            return LogicResultGeneric<Order>.Success(existingOrder);
        }

        public async Task<LogicResultGeneric<Order>> CreateOrderAsync(int restaurantId, Order order)
        {
            if (restaurantId <= 0)
            {
                return LogicResultGeneric<Order>.InvalidInput("Restaurant ID must be greater than zero.");
            }

            if (order is null)
            {
                return LogicResultGeneric<Order>.InvalidInput("Order is required.");
            }

            var restaurant = await restaurantDao.FindByIdAsync(restaurantId);

            if (restaurant is null)
            {
                return LogicResultGeneric<Order>.NotFound(
                    $"Restaurant with ID {restaurantId} does not exist.");
            }

            if (string.IsNullOrWhiteSpace(restaurant.WebhookUrl))
            {
                return LogicResultGeneric<Order>.InvalidInput("Restaurant webhook URL is required.");
            }

            if (order.DeliveryAddress is null)
            {
                return LogicResultGeneric<Order>.InvalidInput("Delivery address is required.");
            }

            if (order.DeliveryAddress.Coordinates is null)
            {
                return LogicResultGeneric<Order>.InvalidInput("Coordinates are required.");
            }

            if (order.Items.Count == 0)
            {
                return LogicResultGeneric<Order>.InvalidInput("At least one order item is required.");
            }

            if (order.Items.Any(i => i.MenuItemId is null || i.MenuItemId <= 0))
            {
                return LogicResultGeneric<Order>.InvalidInput("Menu item ID must be greater than zero.");
            }

            if (order.Items.Any(i => i.Quantity <= 0))
            {
                return LogicResultGeneric<Order>.InvalidInput("Quantity must be greater than zero.");
            }

            var requestedItemIds = order.Items
                .Select(i => i.MenuItemId!.Value)
                .Distinct()
                .ToHashSet();

            var menuItems = await menuItemDao.FindByIdsAsync(restaurantId, requestedItemIds);
            var foundMenuItemIds = menuItems.Select(m => m.Id).ToHashSet();

            if (!requestedItemIds.SetEquals(foundMenuItemIds))
            {
                return LogicResultGeneric<Order>.InvalidInput("One or more menu items are invalid.");
            }

            var menuItemsById = menuItems.ToDictionary(m => m.Id);

            foreach (var item in order.Items)
            {
                var menuItem = menuItemsById[item.MenuItemId!.Value];

                item.Price = menuItem.Price;
                item.Name = menuItem.Name;
                item.Description = menuItem.Description;
            }

            order.RestaurantId = restaurantId;

            if (restaurant.Address is null)
            {
                return LogicResultGeneric<Order>.InvalidInput("Restaurant address is required.");
            }

            if (restaurant.Address.Coordinates is null)
            {
                return LogicResultGeneric<Order>.InvalidInput("Restaurant coordinates are required.");
            }

            if (restaurant.DeliveryTerms is null || restaurant.DeliveryTerms.Count == 0)
            {
                return LogicResultGeneric<Order>.InvalidInput("Restaurant has no delivery terms.");
            }

            decimal distanceInKm = DistanceCalculator.CalculateDistanceInKm(
                restaurant.Address.Coordinates,
                order.DeliveryAddress.Coordinates);

            decimal itemsTotal = order.Items.Sum(i => i.Price * i.Quantity);

            var matchingDeliveryTerm = restaurant.DeliveryTerms
                .Where(dt => distanceInKm <= dt.MaxDistanceInKm)
                .OrderBy(dt => dt.MaxDistanceInKm)
                .FirstOrDefault();

            if (matchingDeliveryTerm is null)
            {
                return LogicResultGeneric<Order>.InvalidInput("Restaurant does not deliver to this address.");
            }

            if (itemsTotal < matchingDeliveryTerm.MinimumValue)
            {
                return LogicResultGeneric<Order>.InvalidInput("Minimum order value was not reached.");
            }

            order.TotalPrice = itemsTotal + matchingDeliveryTerm.DeliveryCosts;

            GenerateOrderStatusTokens(order);

            var createdOrder = await orderDao.CreateAsync(restaurant, order);

            //string payload = CreateWebhookPayload(createdOrder);

            //await webhookDeliveryDao.CreateAsync(new WebhookDelivery
            //{
            //    OrderId = createdOrder.Id,
            //    RestaurantId = createdOrder.RestaurantId,
            //    WebhookUrl = restaurant.WebhookUrl,
            //    Payload = payload
            //});

            return LogicResultGeneric<Order>.Success(createdOrder);
        }

        public async Task<LogicResultGeneric<Order>> CreateQuoteAsync(int restaurantId, Order order)
        {
            if (restaurantId <= 0)
            {
                return LogicResultGeneric<Order>.InvalidInput("Restaurant ID must be greater than zero.");
            }

            if (order is null)
            {
                return LogicResultGeneric<Order>.InvalidInput("Order is required.");
            }

            var restaurant = await restaurantDao.FindByIdAsync(restaurantId);

            if (restaurant is null)
            {
                return LogicResultGeneric<Order>.NotFound(
                    $"Restaurant with ID {restaurantId} does not exist.");
            }

            if (order.DeliveryAddress is null)
            {
                return LogicResultGeneric<Order>.InvalidInput("Delivery address is required.");
            }

            if (order.DeliveryAddress.Coordinates is null)
            {
                return LogicResultGeneric<Order>.InvalidInput("Coordinates are required.");
            }

            if (order.Items.Count == 0)
            {
                return LogicResultGeneric<Order>.InvalidInput("At least one order item is required.");
            }

            if (order.Items.Any(i => i.MenuItemId is null || i.MenuItemId <= 0))
            {
                return LogicResultGeneric<Order>.InvalidInput("Menu item ID must be greater than zero.");
            }

            if (order.Items.Any(i => i.Quantity <= 0))
            {
                return LogicResultGeneric<Order>.InvalidInput("Quantity must be greater than zero.");
            }

            var requestedItemIds = order.Items
                .Select(i => i.MenuItemId!.Value)
                .Distinct()
                .ToHashSet();

            var menuItems = await menuItemDao.FindByIdsAsync(restaurantId, requestedItemIds);
            var foundMenuItemIds = menuItems.Select(m => m.Id).ToHashSet();

            if (!requestedItemIds.SetEquals(foundMenuItemIds))
            {
                return LogicResultGeneric<Order>.InvalidInput("One or more menu items are invalid.");
            }

            var menuItemsById = menuItems.ToDictionary(m => m.Id);

            foreach (var item in order.Items)
            {
                var menuItem = menuItemsById[item.MenuItemId!.Value];

                item.Price = menuItem.Price;
                item.Name = menuItem.Name;
                item.Description = menuItem.Description;
            }

            order.RestaurantId = restaurantId;

            if (restaurant.Address is null)
            {
                return LogicResultGeneric<Order>.InvalidInput("Restaurant address is required.");
            }

            if (restaurant.Address.Coordinates is null)
            {
                return LogicResultGeneric<Order>.InvalidInput("Restaurant coordinates are required.");
            }

            if (restaurant.DeliveryTerms is null || restaurant.DeliveryTerms.Count == 0)
            {
                return LogicResultGeneric<Order>.InvalidInput("Restaurant has no delivery terms.");
            }

            decimal distanceInKm = DistanceCalculator.CalculateDistanceInKm(
                restaurant.Address.Coordinates,
                order.DeliveryAddress.Coordinates);

            decimal itemsTotal = order.Items.Sum(i => i.Price * i.Quantity);

            var matchingDeliveryTerm = restaurant.DeliveryTerms
                .Where(dt => distanceInKm <= dt.MaxDistanceInKm)
                .OrderBy(dt => dt.MaxDistanceInKm)
                .FirstOrDefault();

            if (matchingDeliveryTerm is null)
            {
                return LogicResultGeneric<Order>.InvalidInput("Restaurant does not deliver to this address.");
            }

            if (itemsTotal < matchingDeliveryTerm.MinimumValue)
            {
                return LogicResultGeneric<Order>.InvalidInput("Minimum order value was not reached.");
            }

            order.TotalPrice = itemsTotal + matchingDeliveryTerm.DeliveryCosts;

            return LogicResultGeneric<Order>.Success(order);
        }

        public async Task<LogicResult> UpdateOrderStatusAsync(int restaurantId, int orderId, OrderStatus orderStatus)
        {
            if (restaurantId <= 0)
            {
                return LogicResult.InvalidInput("Restaurant ID must be greater than zero.");
            }

            if (orderId <= 0)
            {
                return LogicResult.InvalidInput("Order ID must be greater than zero.");
            }

            if (!Enum.IsDefined(typeof(OrderStatus), orderStatus))
            {
                return LogicResult.InvalidInput("Invalid order status.");
            }

            var existingOrder = await orderDao.FindByIdAsync(restaurantId, orderId);

            if (existingOrder is null)
            {
                return LogicResult.NotFound($"Order with ID {orderId} does not exist for restaurant with ID {restaurantId}.");
            }

            var updated = await orderDao.UpdateOrderStatusAsync(orderId, orderStatus);

            if (!updated)
            {
                return LogicResult.NotFound("Order does not exist.");
            }

            return LogicResult.Success();
        }

        public async Task<LogicResult> UpdateOrderStatusViaTokenAsync(int restaurantId, int orderId, string token)
        {
            if (restaurantId <= 0)
            {
                return LogicResult.InvalidInput("Restaurant ID must be greater than zero.");
            }

            if (orderId <= 0)
            {
                return LogicResult.InvalidInput("Order ID must be greater than zero.");
            }

            if (string.IsNullOrWhiteSpace(token) || token.Length != 43)
            {
                return LogicResult.InvalidInput("Invalid token.");
            }

            var existingOrder = await orderDao.FindByIdAsync(restaurantId, orderId);

            if (existingOrder is null)
            {
                return LogicResult.NotFound($"Order with ID {orderId} does not exist for restaurant with ID {restaurantId}.");
            }

            var existingToken = existingOrder.OrderStatusTokens
                .SingleOrDefault(ost => ost.Token == token);

            if (existingToken is null)
            {
                return LogicResult.InvalidInput("Invalid token.");
            }

            if (existingToken.UsedAt is not null)
            {
                return LogicResult.Conflict("Token has already been used once.");
            }

            var now = DateTime.UtcNow;

            if (existingToken.ExpiresAt <= now)
            {
                return LogicResult.Conflict("Token expired.");
            }

            if (existingToken.TargetStatus <= existingOrder.OrderStatus)
            {
                return LogicResult.InvalidInput("Status can only be incremented.");
            }

            var tokenList = existingOrder.OrderStatusTokens;

            foreach (var statusToken in tokenList)
            {
                if (statusToken.TargetStatus <= existingToken.TargetStatus)
                {
                    statusToken.UsedAt = now;
                }
            }

            var updated = await orderDao.UpdateOrderStatusViaTokenAsync(orderId, existingToken.TargetStatus, tokenList);

            if (!updated)
            {
                return LogicResult.NotFound("Order does not exist.");
            }

            return LogicResult.Success();
        }

        #region Helpermethods
        private void GenerateOrderStatusTokens(Order order)
        {
            var values = Enum.GetValues<OrderStatus>();
            var now = DateTime.UtcNow;
            for (int i = 0; i < 6; i++)
            {
                order.OrderStatusTokens.Add(new OrderStatusToken
                {
                    Token = GenerateToken(),
                    TargetStatus = values[i + 1],
                    ExpiresAt = now.AddDays(2),
                    CreatedAt = now
                });
            }
            order.CustomerOrderToken = GenerateToken();
        }

        private static string GenerateToken()
        {
            byte[] bytes = RandomNumberGenerator.GetBytes(32);
            return Convert.ToBase64String(bytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .Replace("=", "");
        }

        //private static string CreateWebhookPayload(Order order)
        //{
        //    //if (order.DeliveryAddress is null)
        //    //{
        //    //    throw new InvalidOperationException("Delivery address is required for webhook payload.");
        //    //}

        //    //if (order.DeliveryAddress.Coordinates is null)
        //    //{
        //    //    throw new InvalidOperationException("Coordinates are required for webhook payload.");
        //    //}

        //    var payload = new
        //    {
        //        orderId = order.Id,
        //        restaurantId = order.RestaurantId,
        //        items = order.Items.Select(i => new
        //        {
        //            menuItemId = i.MenuItemId,
        //            quantity = i.Quantity,
        //            price = i.Price
        //        }),
        //        deliveryAddress = new
        //        {
        //            street = order.DeliveryAddress!.Street,
        //            streetNumber = order.DeliveryAddress.StreetNumber,
        //            city = order.DeliveryAddress.City,
        //            postalCode = order.DeliveryAddress.PostalCode,
        //            country = order.DeliveryAddress.Country,
        //            latitude = order.DeliveryAddress.Coordinates.Latitude,
        //            longitude = order.DeliveryAddress.Coordinates.Longitude
        //        },
        //        note = order.Note,
        //        totalPrice = order.TotalPrice,

        //        tokens = order.OrderStatusTokens.Select(t => new
        //        {
        //            targetStatus = t.TargetStatus.ToString(),
        //            token = t.Token,
        //            expiresAt = t.ExpiresAt,
        //            createdAt = t.CreatedAt,
        //            usedAt = t.UsedAt
        //        })
        //    };

        //    return System.Text.Json.JsonSerializer.Serialize(payload);
        //}

        #endregion Helpermethods
    }
}
