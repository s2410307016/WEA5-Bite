//using BITE.Core.Entities;

//namespace BITE.Core.Interfaces
//{
//    public interface IOrderItemDaoAsync
//    {
//        Task<IEnumerable<OrderItem>> FindAllAsync();
//        Task<IEnumerable<OrderItem>> FindByOrderIdAsync(int orderId);
//        Task<OrderItem?> FindByIdAsync(int id);

//        Task<OrderItem> CreateAsync(int orderId, OrderItem orderItem);
//        Task<bool> UpdateAsync(OrderItem orderItem);
//        Task<bool> DeleteAsync(int id);

//        Task ReplaceForOrderAsync(int orderId, IEnumerable<OrderItem> orderItems);
//    }
//}