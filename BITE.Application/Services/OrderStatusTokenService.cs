//using BITE.Application.Enums;
//using BITE.Application.Interfaces;
//using BITE.Core.Enums;
//using System.Security.Cryptography;
//using System.Text;
//using System.Text.Json;

//namespace BITE.Application.Services
//{
//    public class OrderStatusTokenService : IOrderStatusTokenService
//    {
//        private const string Secret = "CHANGE_ME_TO_A_LONG_RANDOM_SECRET";

//        public string GenerateToken(
//            int restaurantId,
//            int orderId,
//            OrderStatus newStatus)
//        {
//            var payload = new OrderStatusTokenPayload
//            {
//                RestaurantId = restaurantId,
//                OrderId = orderId,
//                NewStatus = newStatus,
//                ExpiresAt = DateTimeOffset.UtcNow.AddDays(7)
//            };

//            string payloadJson = JsonSerializer.Serialize(payload);
//            string payloadBase64 = Convert.ToBase64String(
//                Encoding.UTF8.GetBytes(payloadJson));

//            string signature = CreateSignature(payloadBase64);

//            string token = $"{payloadBase64}.{signature}";

//            return token;
//        }

//        public bool TryValidateToken(
//            string token,
//            out int restaurantId,
//            out int orderId,
//            out OrderStatus newStatus)
//        {
//            restaurantId = 0;
//            orderId = 0;
//            newStatus = default;

//            string[] parts = token.Split('.');

//            if (parts.Length != 2)
//            {
//                return false;
//            }

//            string payloadBase64 = parts[0];
//            string signature = parts[1];

//            string expectedSignature = CreateSignature(payloadBase64);

//            if (signature != expectedSignature)
//            {
//                return false;
//            }

//            string payloadJson = Encoding.UTF8.GetString(
//                Convert.FromBase64String(payloadBase64));

//            var payload = JsonSerializer.Deserialize<OrderStatusTokenPayload>(
//                payloadJson);

//            if (payload is null)
//            {
//                return false;
//            }

//            if (payload.ExpiresAt < DateTimeOffset.UtcNow)
//            {
//                return false;
//            }

//            restaurantId = payload.RestaurantId;
//            orderId = payload.OrderId;
//            newStatus = payload.NewStatus;

//            return true;
//        }

//        private static string CreateSignature(string payloadBase64)
//        {
//            byte[] keyBytes = Encoding.UTF8.GetBytes(Secret);
//            byte[] payloadBytes = Encoding.UTF8.GetBytes(payloadBase64);

//            using var hmac = new HMACSHA256(keyBytes);

//            byte[] hash = hmac.ComputeHash(payloadBytes);

//            return Convert.ToBase64String(hash);
//        }

//        private class OrderStatusTokenPayload
//        {
//            public int RestaurantId { get; set; }
//            public int OrderId { get; set; }
//            public OrderStatus NewStatus { get; set; }
//            public DateTimeOffset ExpiresAt { get; set; }
//        }
//    }
//}