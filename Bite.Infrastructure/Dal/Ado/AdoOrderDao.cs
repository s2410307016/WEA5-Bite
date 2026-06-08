using BITE.Core.Entities;
using BITE.Core.Enums;
using BITE.Core.Interfaces;
using BITE.Infrastructure.Dal.Common;
using System.Data;
using System.Data.Common;

namespace BITE.Infrastructure.Dal.Ado
{
    public class AdoOrderDao(IConnectionFactory connectionFactory) : IOrderDaoAsync
    {
        private readonly AdoTemplate template = new AdoTemplate(connectionFactory);

        #region MapperFunctions

        private static Order MapOrderToRow(IDataRecord row)
        {
            return new Order
            {
                Id = (int)row["Id"],
                OrderDate = (DateTime)row["OrderDate"],
                Status = (OrderStatus)(int)row["Status"],
                totalPrice = (decimal)row["TotalPrice"],
                Note = row["Note"] as string,

                RestaurantId = (int)row["RestaurantId"],
                CustomerId = (int)row["CustomerId"],

                PaymentMethod = (PaymentMethod)(int)row["PaymentMethod"],
                PaymentStatus = (PaymentStatus)(int)row["PaymentStatus"],

                // The delivery address is stored as snapshot data in its own table.
                // This guarantees that an order keeps its original delivery address,
                // even if the customer or restaurant address changes later.
                DeliveryAddress = new DeliveryAddressSnapshot
                {
                    Street = (string)row["DeliveryStreet"],
                    StreetNumber = (string)row["DeliveryStreetNumber"],
                    City = (string)row["DeliveryCity"],
                    PostalCode = (string)row["DeliveryPostalCode"],
                    Country = (string)row["DeliveryCountry"]
                },

                Items = []
            };
        }

        private static OrderItem MapOrderItemToRow(IDataRecord row)
        {
            return new OrderItem
            {
                Id = (int)row["Id"],
                OrderId = (int)row["OrderId"],
                MenuItemId = (int)row["MenuItemId"],
                Quantity = (int)row["Quantity"],
                Price = (decimal)row["Price"]
            };
        }

        #endregion

        #region HelperFunctions

        private async Task<int> InsertOrderAsync(
            DbConnection connection,
            DbTransaction transaction,
            Order order)
        {
            const string sql = """
                insert into Orders (OrderDate, Status, TotalPrice, Note, RestaurantId, CustomerId, PaymentMethod, PaymentStatus)
                output inserted.Id
                values (@OrderDate, @Status, @TotalPrice, @Note, @RestaurantId, @CustomerId, @PaymentMethod, @PaymentStatus)
                """;

            return await template.ExecuteScalarAsync<int>(
                connection,
                transaction,
                sql,
                new QueryParameter("@OrderDate", order.OrderDate),
                new QueryParameter("@Status", (int)order.Status),
                new QueryParameter("@TotalPrice", order.totalPrice),
                new QueryParameter("@Note", order.Note),
                new QueryParameter("@RestaurantId", order.RestaurantId),
                new QueryParameter("@CustomerId", order.CustomerId),
                new QueryParameter("@PaymentMethod", (int)order.PaymentMethod),
                new QueryParameter("@PaymentStatus", (int)order.PaymentStatus)
            );
        }

        private async Task InsertDeliveryAddressSnapshotAsync(
            DbConnection connection,
            DbTransaction transaction,
            int orderId,
            DeliveryAddressSnapshot deliveryAddress)
        {
            const string sql = """
                insert into DeliveryAddressSnapshot (OrderId, Street, StreetNumber, City, PostalCode, Country)
                values (@OrderId, @Street, @StreetNumber, @City, @PostalCode, @Country)
                """;

            await template.ExecuteAsync(
                connection,
                transaction,
                sql,
                new QueryParameter("@OrderId", orderId),
                new QueryParameter("@Street", deliveryAddress.Street),
                new QueryParameter("@StreetNumber", deliveryAddress.StreetNumber),
                new QueryParameter("@City", deliveryAddress.City),
                new QueryParameter("@PostalCode", deliveryAddress.PostalCode),
                new QueryParameter("@Country", deliveryAddress.Country)
            );
        }

        private async Task InsertOrderItemAsync(
            DbConnection connection,
            DbTransaction transaction,
            int orderId,
            OrderItem item)
        {
            const string sql = """
                insert into OrderItems (OrderId, MenuItemId, Quantity, Price)
                values (@OrderId, @MenuItemId, @Quantity, @Price)
                """;

            await template.ExecuteAsync(
                connection,
                transaction,
                sql,
                new QueryParameter("@OrderId", orderId),
                new QueryParameter("@MenuItemId", item.MenuItemId),
                new QueryParameter("@Quantity", item.Quantity),
                new QueryParameter("@Price", item.Price)
            );
        }

        private async Task<List<OrderItem>> FindOrderItemsByOrderIdAsync(int orderId)
        {
            const string sql = """
                select Id, OrderId, MenuItemId, Quantity, Price
                from OrderItems
                where OrderId = @OrderId
                """;

            return (await template.QueryAsync(
                sql,
                MapOrderItemToRow,
                new QueryParameter("@OrderId", orderId)
            )).ToList();
        }

        private static string SelectOrderWithSnapshotSql => """
            select 
                o.Id,
                o.OrderDate,
                o.Status,
                o.TotalPrice,
                o.Note,
                o.RestaurantId,
                o.CustomerId,
                o.PaymentMethod,
                o.PaymentStatus,
                das.Street as DeliveryStreet,
                das.StreetNumber as DeliveryStreetNumber,
                das.City as DeliveryCity,
                das.PostalCode as DeliveryPostalCode,
                das.Country as DeliveryCountry
            from Orders o
            inner join DeliveryAddressSnapshot das on das.OrderId = o.Id
            """;

        private async Task LoadItemsAsync(IEnumerable<Order> orders)
        {
            foreach (Order order in orders)
            {
                order.Items = await FindOrderItemsByOrderIdAsync(order.Id);
            }
        }

        #endregion

        public async Task<Order> CreateAsync(Order order)
        {
            await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
            await using DbTransaction transaction = await connection.BeginTransactionAsync();

            try
            {
                int orderId = await InsertOrderAsync(connection, transaction, order);

                await InsertDeliveryAddressSnapshotAsync(
                    connection,
                    transaction,
                    orderId,
                    order.DeliveryAddress
                );

                foreach (OrderItem item in order.Items)
                {
                    item.OrderId = orderId;

                    await InsertOrderItemAsync(
                        connection,
                        transaction,
                        orderId,
                        item
                    );
                }

                await transaction.CommitAsync();

                order.Id = orderId;
                return order;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            // DeliveryAddressSnapshot and OrderItems are deleted automatically by ON DELETE CASCADE.
            const string sql = """
                delete from Orders
                where Id = @Id
                """;

            int affectedRows = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Id", id)
            );

            return affectedRows > 0;
        }

        public async Task<IEnumerable<Order>> FindAllAsync()
        {
            // We only load the order and its address snapshot here, not the items.
            // Use the WithItems methods when item details are needed.
            string sql = SelectOrderWithSnapshotSql;

            return await template.QueryAsync(sql, MapOrderToRow);
        }

        public async Task<Order?> FindByIdAsync(int id)
        {
            string sql = SelectOrderWithSnapshotSql + """
                
                where o.Id = @Id
                """;

            Order? order = await template.QuerySingleAsync(
                sql,
                MapOrderToRow,
                new QueryParameter("@Id", id)
            );

            if (order is null)
            {
                return null;
            }

            order.Items = await FindOrderItemsByOrderIdAsync(order.Id);

            return order;
        }

        public async Task<IEnumerable<Order>> FindByCustomerIdAsync(int customerId)
        {
            string sql = SelectOrderWithSnapshotSql + """
                
                where o.CustomerId = @CustomerId
                """;

            List<Order> orders = (await template.QueryAsync(
                sql,
                MapOrderToRow,
                new QueryParameter("@CustomerId", customerId)
            )).ToList();

            await LoadItemsAsync(orders);

            return orders;
        }

        public async Task<IEnumerable<Order>> FindByRestaurantIdAsync(int restaurantId)
        {
            // Only orders with address snapshot, without items.
            string sql = SelectOrderWithSnapshotSql + """
                
                where o.RestaurantId = @RestaurantId
                """;

            return await template.QueryAsync(
                sql,
                MapOrderToRow,
                new QueryParameter("@RestaurantId", restaurantId)
            );
        }

        public async Task<IEnumerable<Order>> FindByStatusAsync(OrderStatus status)
        {
            // Only orders with address snapshot, without items.
            string sql = SelectOrderWithSnapshotSql + """
                
                where o.Status = @Status
                """;

            return await template.QueryAsync(
                sql,
                MapOrderToRow,
                new QueryParameter("@Status", (int)status)
            );
        }

        public async Task<IEnumerable<Order>> FindByStatusAsyncWithItemsAsync(OrderStatus status)
        {
            string sql = SelectOrderWithSnapshotSql + """
                
                where o.Status = @Status
                """;

            List<Order> orders = (await template.QueryAsync(
                sql,
                MapOrderToRow,
                new QueryParameter("@Status", (int)status)
            )).ToList();

            await LoadItemsAsync(orders);

            return orders;
        }

        public async Task<IEnumerable<Order>> FindByRestaurantIdAndStatusWithItemsAsync(
            int restaurantId,
            OrderStatus status)
        {
            string sql = SelectOrderWithSnapshotSql + """
                
                where o.RestaurantId = @RestaurantId
                  and o.Status = @Status
                """;

            List<Order> orders = (await template.QueryAsync(
                sql,
                MapOrderToRow,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@Status", (int)status)
            )).ToList();

            await LoadItemsAsync(orders);

            return orders;
        }

        public async Task<bool> UpdateStatusAsync(int orderId, OrderStatus status)
        {
            const string sql = """
                update Orders
                set Status = @Status
                where Id = @Id
                """;

            int affectedRows = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Id", orderId),
                new QueryParameter("@Status", (int)status)
            );

            return affectedRows > 0;
        }

        public async Task<bool> UpdatePaymentStatusAsync(int orderId, PaymentStatus paymentStatus)
        {
            const string sql = """
                update Orders
                set PaymentStatus = @PaymentStatus
                where Id = @Id
                """;

            int affectedRows = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Id", orderId),
                new QueryParameter("@PaymentStatus", (int)paymentStatus)
            );

            return affectedRows > 0;
        }
    }
}