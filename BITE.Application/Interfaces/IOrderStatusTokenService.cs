using BITE.Application.Enums;
using BITE.Core.Enums;

namespace BITE.Application.Interfaces
{
    public interface IOrderStatusTokenService
    {
        string GenerateToken(int restaurantId, int orderId, OrderStatus newStatus);

        bool TryValidateToken(string token, out int restaurantId, out int orderId, out OrderStatus newStatus);
    }
}