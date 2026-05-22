using BITE.Core.Entities;
using BITE.Core.Enums;
using BITE.Core.Interfaces;
using BITE.Infrastructure.Dal.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Text;

namespace BITE.Infrastructure.Dal.Ado
{
    public class AdoOrderDao(IConnectionFactory connectionFactory) : IOrderDaoAsync
    {
        private readonly AdoTemplate template = new AdoTemplate(connectionFactory);

        private Order MapOrderToRow(IDataRecord row) // map Order Address to Snapshot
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

        private OrderItem MapOrderItemToRow(IDataRecord row)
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

        private async Task<List<OrderItem>> FindOrderItemsByOrderIdAsync(int orderId)
        {
            const string sql = """
                select Id, OrderId, MenuItemId, Quantity, Price
                from OrderItems
                where OrderId = @OrderId
                """;

            return (await template.QueryAsync(sql, MapOrderItemToRow, new QueryParameter("@OrderId", orderId))).ToList();
        }

        public async Task<Order> CreateAsync(Order order)
        {
            const string sql = """
                insert into Orders (OrderDate, Status, TotalPrice, Note, RestaurantId, CustomerId, PaymentMethod, PaymentStatus, DeliveryStreet, DeliveryStreetNumber, DeliveryCity, DeliveryPostalCode, DeliveryCountry)
                output inserted.Id
                values (@OrderDate, @Status, @TotalPrice, @Note, @RestaurantId, @CustomerId, @PaymentMethod, @PaymentStatus, @DeliveryStreet, @DeliveryStreetNumber, @DeliveryCity, @DeliveryPostalCode, @DeliveryCountry)
                """;

            const string orderItemSql = """
                insert into OrderItem (OrderId, MenuItemId, Quantity, Price)
                values (@OrderId, @MenuItemId, @Quantity, @Price)
                """;

            await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
            await using DbTransaction transaction = await connection.BeginTransactionAsync();

            try
            {
                int orderId = await template.ExecuteScalarAsync<int>(connection, transaction, sql,
                        new QueryParameter("@OrderDate", order.OrderDate),
                        new QueryParameter("@Status", (int)order.Status),
                        new QueryParameter("@Note", order.Note),
                        new QueryParameter("@TotalPrice", order.totalPrice),

                        new QueryParameter("@RestaurantId", order.RestaurantId),
                        new QueryParameter("@CustomerId", order.CustomerId),

                        new QueryParameter("@PaymentMethod", (int)order.PaymentMethod),
                        new QueryParameter("@PaymentStatus", (int)order.PaymentStatus),

                        new QueryParameter("@DeliveryStreet", order.DeliveryAddress.Street),
                        new QueryParameter("@DeliveryStreetNumber", order.DeliveryAddress.StreetNumber),
                        new QueryParameter("@DeliveryCity", order.DeliveryAddress.City),
                        new QueryParameter("@DeliveryPostalCode", order.DeliveryAddress.PostalCode),
                        new QueryParameter("@DeliveryCountry", order.DeliveryAddress.Country)
                    );

                foreach (OrderItem item in order.Items)
                {
                    item.OrderId = orderId;

                    await template.ExecuteAsync(connection, transaction, orderItemSql,
                        new QueryParameter("@OrderId", orderId),
                        new QueryParameter("@MenuItemId", item.MenuItemId),
                        new QueryParameter("@Quantity", item.Quantity),
                        new QueryParameter("@Price", item.Price)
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

        public async Task<bool> DeleteAsync(int id) // we delete only Order - Orderitems will be deleted on Cascade in DB
        {
            const string sql = "delete from Orders where Id = @Id";

            int affectedRows = await template.ExecuteAsync(sql, new QueryParameter("@Id", id));

            return affectedRows > 0;
        }

        public async Task<IEnumerable<Order>> FindAllAsync() // we don't load all Items here, just the Orders
        {
            const string sql = """
                select Id, OrderDate, Status, TotalPrice, Note, RestaurantId, CustomerId, PaymentMethod, PaymentStatus, DeliveryStreet, DeliveryStreetNumber, DeliveryCity, DeliveryPostalCode, DeliveryCountry
                from Orders
                """;

            return await template.QueryAsync(sql, MapOrderToRow);
        }

        public async Task<IEnumerable<Order>> FindByCustomerIdAsync(int customerId) // we load all Orders + Items when we search with customerId
        {
            const string sql = """
                select Id, OrderDate, Status, TotalPrice, Note, RestaurantId, CustomerId, PaymentMethod, PaymentStatus, DeliveryStreet, DeliveryStreetNumber, DeliveryCity, DeliveryPostalCode, DeliveryCountry
                from Orders
                where CustomerId = @CustomerId
                """;

            List<Order> orders = (await template.QueryAsync(sql, MapOrderToRow, new QueryParameter("@CustomerId", customerId))).ToList();

            foreach (Order order in orders)
            {
                order.Items = await FindOrderItemsByOrderIdAsync(order.Id);
            }

            return orders;
        }

        public async Task<Order?> FindByIdAsync(int id) // load everything when we just search for 1 Order
        {
            const string sql = """
                select Id, OrderDate, Status, TotalPrice, Note, RestaurantId, CustomerId, PaymentMethod, PaymentStatus, DeliveryStreet, DeliveryStreetNumber, DeliveryCity, DeliveryPostalCode, DeliveryCountry
                from Orders
                where Id = @Id
                """;

            Order? order = await template.QuerySingleAsync(sql, MapOrderToRow, new QueryParameter("@Id", id));

            if (order is null)
            {
                return null;
            }

            order.Items = await FindOrderItemsByOrderIdAsync(order.Id);

            return order;
        }

        public async Task<IEnumerable<Order>> FindByRestaurantIdAndStatusWithItemsAsync(int restaurantId, OrderStatus status)
        {
            const string sql = """
                select Id, OrderDate, Status, TotalPrice, Note, RestaurantId, CustomerId, PaymentMethod, PaymentStatus, DeliveryStreet, DeliveryStreetNumber, DeliveryCity, DeliveryPostalCode, DeliveryCountry
                from Orders
                where RestaurantId = @RestaurantId
                  and Status = @Status
                """;

            List<Order> orders = (await template.QueryAsync(sql, MapOrderToRow, new QueryParameter("@RestaurantId", restaurantId), new QueryParameter("@Status", (int)status))).ToList();

            foreach (Order order in orders)
            {
                order.Items = await FindOrderItemsByOrderIdAsync(order.Id);
            }

            return orders;
        }

        public async Task<IEnumerable<Order>> FindByRestaurantIdAsync(int restaurantId) // just load Orders without items
        {
            const string sql = """
                select Id, OrderDate, Status, TotalPrice, Note, RestaurantId, CustomerId, PaymentMethod, PaymentStatus, DeliveryStreet, DeliveryStreetNumber, DeliveryCity, DeliveryPostalCode, DeliveryCountry
                from Orders
                where RestaurantId = @RestaurantId
                """;

            return await template.QueryAsync(sql, MapOrderToRow, new QueryParameter("@RestaurantId", restaurantId));
        }

        public async Task<IEnumerable<Order>> FindByStatusAsync(OrderStatus status) // no Items here
        {
            const string sql = """
                select Id, OrderDate, Status, TotalPrice, Note, RestaurantId, CustomerId, PaymentMethod, PaymentStatus, DeliveryStreet, DeliveryStreetNumber, DeliveryCity, DeliveryPostalCode, DeliveryCountry
                from Orders
                where Status = @Status
                """;

            return await template.QueryAsync(sql, MapOrderToRow, new QueryParameter("@Status", (int)status));
        }

        public async Task<IEnumerable<Order>> FindByStatusAsyncWithItemsAsync(OrderStatus status) // if a restaurant wants to see what needs to be prepared and wants the list aswell
        {
            const string sql = """
                select Id, OrderDate, Status, TotalPrice, Note, RestaurantId, CustomerId, PaymentMethod, PaymentStatus, DeliveryStreet, DeliveryStreetNumber, DeliveryCity, DeliveryPostalCode, DeliveryCountry
                from Orders
                where Status = @Status
                """;

            List<Order> orders = (await template.QueryAsync(sql, MapOrderToRow, new QueryParameter("@Status", (int)status))).ToList();

            foreach (Order order in orders)
            {
                order.Items = await FindOrderItemsByOrderIdAsync(order.Id);
            }

            return orders;
        }

        public async Task<bool> UpdatePaymentStatusAsync(int orderId, PaymentStatus paymentStatus)
        {
            const string sql = """
                update Orders set PaymentStatus = @PaymentStatus where Id = @Id
                """;

            int affectedRows = await template.ExecuteAsync(sql, new QueryParameter("@Id", orderId), new QueryParameter("@PaymentStatus", (int)paymentStatus));

            return affectedRows > 0;
        }

        public async Task<bool> UpdateStatusAsync(int orderId, OrderStatus status)
        {
            const string sql = """
                update Orders set Status = @Status where Id = @Id
                """;

            int affectedRows = await template.ExecuteAsync(sql, new QueryParameter("@Id", orderId), new QueryParameter("@Status", (int)status));

            return affectedRows > 0;
        }
    }
}
