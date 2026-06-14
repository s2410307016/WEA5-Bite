namespace BITE.Application.Interfaces
{
    public interface IApiKeyService
    {
        string GenerateApiKey();
        string HashApiKey(string apiKey);
        Task<bool> IsValidForRestaurantAsync(int restaurantId, string apiKey);
    }
}