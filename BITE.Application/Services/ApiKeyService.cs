using System.Security.Cryptography;
using System.Text;
using BITE.Application.Interfaces;
using BITE.Infrastructure.Interfaces;

namespace BITE.Application.Services
{
    public class ApiKeyService(IRestaurantDaoAsync restaurantDao) : IApiKeyService
    {
        public string GenerateApiKey()
        {
            byte[] bytes = RandomNumberGenerator.GetBytes(32);
            return $"bite_{Convert.ToBase64String(bytes)}";
        }

        public string HashApiKey(string apiKey)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(apiKey);
            byte[] hash = SHA256.HashData(bytes);

            return Convert.ToBase64String(hash);
        }

        public async Task<bool> IsValidForRestaurantAsync(int restaurantId, string apiKey)
        {
            string apiKeyHash = HashApiKey(apiKey);

            var restaurant = await restaurantDao.FindByIdAsync(restaurantId);

            if (restaurant is null)
            {
                return false;
            }

            return restaurant.ApiKeyHash == apiKeyHash;
        }
    }
}