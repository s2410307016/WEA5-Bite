using BITE.Core.Entities;
using BITE.Core.Enums;
using BITE.Core.Interfaces;
using BITE.Infrastructure.Dal.Common;
using System.Data;
using System.Data.Common;
using System.Transactions;
using System.Xml.Linq;

namespace BITE.Infrastructure.Dal.Ado
{
    public class AdoOrderDao(IConnectionFactory connectionFactory) : IOrderDaoAsync
    {
        private readonly AdoTemplate template = new AdoTemplate(connectionFactory);
        private static string SelectOrderWithSnapshotSql => """
            select 
                o.Id,
                o.OrderDate,
                o.OrderStatus,
                o.TotalPrice,
                o.Phone,
                o.Email,
                o.Note,
                o.RestaurantId,
                o.CustomerOrderToken,

                d.Id as DeliveryAddressId,
                d.OrderId as DeliveryAddressOrderId,
                d.Street as DeliveryStreet,
                d.StreetNumber as DeliveryStreetNumber,
                d.City as DeliveryCity,
                d.PostalCode as DeliveryPostalCode,
                d.Country as DeliveryCountry,
                d.Latitude as DeliveryLatitude,
                d.Longitude as DeliveryLongitude
            from Orders o
            inner join DeliveryAddress d on d.OrderId = o.Id
            """;


        //#region MapperFunctions

        //private static MenuItem MapMenuItemToRow(IDataRecord row)
        //{
        //    return new MenuItem
        //    {
        //        Id = (int)row["Id"],
        //        MenuId = (int)row["MenuId"],
        //        Name = (string)row["Name"],
        //        Description = row["Description"] as string,
        //        Price = (decimal)row["Price"],
        //        Ingredients = [],
        //        Categories = []
        //    };
        //}

        //#endregion

        //#region HelperFunctions



        //private async Task LoadItemsAsync(DbConnection connection,
        //                                  DbTransaction transaction,
        //                                  IEnumerable<Order> orders)
        //{
        //    foreach (Order order in orders)
        //    {
        //        order.Items = await FindOrderItemsByOrderIdAsync(connection, transaction, order.Id);
        //    }
        //}

        //#endregion



        //public async Task<bool> DeleteAsync(int id)
        //{
        //    // DeliveryAddress and OrderItems are deleted automatically by ON DELETE CASCADE.
        //    const string sql = """
        //        delete from Orders
        //        where Id = @Id
        //        """;

        //    int affectedRows = await template.ExecuteAsync(
        //        sql,
        //        new QueryParameter("@Id", id)
        //    );

        //    return affectedRows > 0;
        //}

        //public async Task<IEnumerable<Order>> FindAllAsync()
        //{
        //    // We only load the order and its address snapshot here, not the items.
        //    // Use the WithItems methods when item details are needed.
        //    string sql = SelectOrderWithSnapshotSql;

        //    return await template.QueryAsync(sql, MapOrderToRow);
        //}




        //public async Task<IEnumerable<Order>> FindByOrderStatusAsync(OrderStatus orderStatus)
        //{
        //    // Only orders with address snapshot, without items.
        //    string sql = SelectOrderWithSnapshotSql + """

        //        where o.OrderStatus = @OrderStatus
        //        """;

        //    return await template.QueryAsync(
        //        sql,
        //        MapOrderToRow,
        //        new QueryParameter("@OrderStatus", (int)orderStatus)
        //    );
        //}

        //public async Task<IEnumerable<Order>> FindByOrderStatusAsyncWithItemsAsync(OrderStatus orderStatus)
        //{
        //    await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
        //    await using DbTransaction transaction = await connection.BeginTransactionAsync();

        //    string sql = SelectOrderWithSnapshotSql + """

        //        where o.Status = @Status
        //        """;

        //    List<Order> orders = (await template.QueryAsync(
        //        connection,
        //        transaction,
        //        sql,
        //        MapOrderToRow,
        //        new QueryParameter("@Status", (int)status))).ToList();

        //    await LoadItemsAsync(connection, transaction, orders);

        //    await transaction.CommitAsync();
        //    return orders;
        //}

        //public async Task<IEnumerable<Order>> FindByRestaurantIdAndOrderStatusWithItemsAsync(int restaurantId,
        //                                                                                     OrderStatus orderStatus)
        //{
        //    await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
        //    await using DbTransaction transaction = await connection.BeginTransactionAsync();

        //    string sql = SelectOrderWithSnapshotSql + """

        //        where o.RestaurantId = @RestaurantId
        //          and o.OrderStatus = @OrderStatus
        //        """;

        //    List<Order> orders = (await template.QueryAsync(
        //        connection,
        //        transaction,
        //        sql,
        //        MapOrderToRow,
        //        new QueryParameter("@RestaurantId", restaurantId),
        //        new QueryParameter("@OrderStatus", (int)orderStatus))).ToList();

        //    await LoadItemsAsync(connection, transaction, orders);

        //    return orders;
        //}




        //-------------------------------------------------------------------------------------------------------
        //-------------------------------------------------------------------------------------------------------
        //-------------------------------------------------------------------------------------------------------
        //-------------------------------------------------------------------------------------------------------
        //-------------------------------------------------------------------------------------------------------


        #region MapperFunctions

        private static Order MapOrderToRow(IDataRecord row)
        {
            return new Order
            {
                Id = (int)row["Id"],
                OrderDate = (DateTime)row["OrderDate"],
                OrderStatus = (OrderStatus)(int)row["OrderStatus"],
                TotalPrice = (decimal)row["TotalPrice"],

                Phone = (string)row["Phone"],
                Email = (string)row["Email"],
                Note = row["Note"] as string,

                RestaurantId = (int)row["RestaurantId"],
                CustomerOrderToken = (string)row["CustomerOrderToken"],

                // The delivery address is stored as snapshot data in its own table.
                // This guarantees that an order keeps its original delivery address,
                // even if the customer or restaurant address changes later.
                DeliveryAddress = new DeliveryAddress
                {
                    Id = (int)row["DeliveryAddressId"],
                    OrderId = (int)row["DeliveryAddressOrderId"],
                    Street = (string)row["DeliveryStreet"],
                    StreetNumber = (string)row["DeliveryStreetNumber"],
                    City = (string)row["DeliveryCity"],
                    PostalCode = (string)row["DeliveryPostalCode"],
                    Country = (string)row["DeliveryCountry"],
                    Coordinates = new Coordinates(
                        (decimal)row["DeliveryLatitude"],
                        (decimal)row["DeliveryLongitude"])
                },

                Items = [],
                OrderStatusTokens = []
            };
        }

        private static OrderItem MapOrderItemToRow(IDataRecord row)
        {
            return new OrderItem
            {
                Id = (int)row["Id"],
                OrderId = (int)row["OrderId"],
                MenuItemId = row["MenuItemId"] == DBNull.Value
                    ? null
                    : (int)row["MenuItemId"],
                Name = (string)row["Name"],
                Description = row["Description"] as string,
                Quantity = (int)row["Quantity"],
                Price = (decimal)row["Price"]
            };
        }

        private static OrderStatusToken MapOrderStatusTokenToRow(IDataRecord row)
        {
            return new OrderStatusToken
            {
                Id = (int)row["Id"],
                OrderId = (int)row["OrderId"],
                Token = (string)row["Token"],
                TargetStatus = (OrderStatus)(int)row["TargetStatus"],
                ExpiresAt = (DateTime)row["ExpiresAt"],
                CreatedAt = (DateTime)row["CreatedAt"],
                UsedAt = row["UsedAt"] == DBNull.Value
                    ? null
                    : (DateTime)row["UsedAt"]
            };
        }

        #endregion

        #region HelperFunctions

        private async Task<List<OrderItem>> FindOrderItemsByOrderIdAsync(DbConnection connection,
                                                                         DbTransaction transaction,
                                                                         int orderId)
        {
            const string sql = """
                select Id, OrderId, MenuItemId, Name, Description, Quantity, Price
                from OrderItems
                where OrderId = @OrderId
                """;

            return (await template.QueryAsync(
                connection,
                transaction,
                sql,
                MapOrderItemToRow,
                new QueryParameter("@OrderId", orderId))).ToList();
        }

        private async Task<List<OrderStatusToken>> FindOrderStatusTokensByOrderIdAsync(DbConnection connection,
                                                                                       DbTransaction transaction,
                                                                                       int orderId)
        {
            const string sql = """
                    select Id, OrderId, Token, TargetStatus, ExpiresAt, CreatedAt, UsedAt
                    from OrderStatusToken
                    where OrderId = @OrderId
                """;

            return (await template.QueryAsync(
                connection,
                transaction,
                sql,
                MapOrderStatusTokenToRow,
                new QueryParameter("@OrderId", orderId))).ToList();
        }

        private async Task<int> InsertOrderAsync(DbConnection connection,
                                                 DbTransaction transaction,
                                                 Order order)
        {
            const string sql = """
                insert into Orders (OrderDate, OrderStatus, TotalPrice, Phone, Email, Note, RestaurantId, CustomerOrderToken)
                output inserted.Id
                values (@OrderDate, @OrderStatus, @TotalPrice, @Phone, @Email, @Note, @RestaurantId, @CustomerOrderToken)
                """;

            return await template.ExecuteScalarAsync<int>(
                connection,
                transaction,
                sql,
                new QueryParameter("@OrderDate", order.OrderDate),
                new QueryParameter("@OrderStatus", (int)order.OrderStatus),
                new QueryParameter("@TotalPrice", order.TotalPrice),
                new QueryParameter("@Phone", order.Phone),
                new QueryParameter("@Email", order.Email),
                new QueryParameter("@Note", order.Note),
                new QueryParameter("@RestaurantId", order.RestaurantId),
                new QueryParameter("@CustomerOrderToken", order.CustomerOrderToken)
            );
        }

        private async Task InsertDeliveryAddressAsync(DbConnection connection,
                                                      DbTransaction transaction,
                                                      DeliveryAddress deliveryAddress)
        {
            const string sql = """
                insert into DeliveryAddress
                    (OrderId, Street, StreetNumber, City, PostalCode, Country, Latitude, Longitude)
                values
                    (@OrderId, @Street, @StreetNumber, @City, @PostalCode, @Country, @Latitude, @Longitude)
                """;

            await template.ExecuteAsync(
                connection,
                transaction,
                sql,
                new QueryParameter("@OrderId", deliveryAddress.OrderId),
                new QueryParameter("@Street", deliveryAddress.Street),
                new QueryParameter("@StreetNumber", deliveryAddress.StreetNumber),
                new QueryParameter("@City", deliveryAddress.City),
                new QueryParameter("@PostalCode", deliveryAddress.PostalCode),
                new QueryParameter("@Country", deliveryAddress.Country),
                new QueryParameter("@Latitude", deliveryAddress.Coordinates.Latitude),
                new QueryParameter("@Longitude", deliveryAddress.Coordinates.Longitude)
            );
        }

        private async Task InsertOrderItemAsync(DbConnection connection,
                                                DbTransaction transaction,
                                                OrderItem item)
        {
            const string sql = """
                insert into OrderItems
                    (OrderId, MenuItemId, Name, Description, Quantity, Price)
                values
                    (@OrderId, @MenuItemId, @Name, @Description, @Quantity, @Price)
                """;

            await template.ExecuteAsync(
                connection,
                transaction,
                sql,
                new QueryParameter("@OrderId", item.OrderId),
                new QueryParameter("@MenuItemId", item.MenuItemId),
                new QueryParameter("@Name", item.Name),
                new QueryParameter("@Description", item.Description),
                new QueryParameter("@Quantity", item.Quantity),
                new QueryParameter("@Price", item.Price)
            );
        }

        private async Task InsertOrderStatusTokenAsync(DbConnection connection,
                                                       DbTransaction transaction,
                                                       OrderStatusToken token)
        {
            const string sql = """
                insert into OrderStatusToken
                    (OrderId, Token, TargetStatus, ExpiresAt, CreatedAt, UsedAt)
                values
                    (@OrderId, @Token, @TargetStatus, @ExpiresAt, @CreatedAt, @UsedAt)
                """;

            await template.ExecuteAsync(
                connection,
                transaction,
                sql,
                new QueryParameter("@OrderId", token.OrderId),
                new QueryParameter("@Token", token.Token),
                new QueryParameter("@TargetStatus", (int)token.TargetStatus),
                new QueryParameter("@ExpiresAt", token.ExpiresAt),
                new QueryParameter("@CreatedAt", token.CreatedAt),
                new QueryParameter("@UsedAt", token.UsedAt)
                );
        }

        private async Task InsertWebhookDeliveryAsync(DbConnection connection,
                                                      DbTransaction transaction,
                                                      WebhookDelivery webhookDelivery)
        {
            const string sql = """
                insert into WebhookDelivery (OrderId, RestaurantId, WebhookUrl, Payload)
                values (@OrderId, @RestaurantId, @WebhookUrl, @Payload)
                """;

            await template.ExecuteAsync(
                connection,
                transaction,
                sql,
                new QueryParameter("@OrderId", webhookDelivery.OrderId),
                new QueryParameter("@RestaurantId", webhookDelivery.RestaurantId),
                new QueryParameter("@WebhookUrl", webhookDelivery.WebhookUrl),
                new QueryParameter("@Payload", webhookDelivery.Payload)
            );
        }

        private static string GenerateWebhookPayload(Order order)
        {
            //if (order.DeliveryAddress is null)
            //{
            //    throw new InvalidOperationException("Delivery address is required for webhook payload.");
            //}

            //if (order.DeliveryAddress.Coordinates is null)
            //{
            //    throw new InvalidOperationException("Coordinates are required for webhook payload.");
            //}

            var payload = new
            {
                orderId = order.Id,
                restaurantId = order.RestaurantId,
                items = order.Items.Select(i => new
                {
                    menuItemId = i.MenuItemId,
                    quantity = i.Quantity,
                    price = i.Price
                }),
                deliveryAddress = new
                {
                    street = order.DeliveryAddress!.Street,
                    streetNumber = order.DeliveryAddress.StreetNumber,
                    city = order.DeliveryAddress.City,
                    postalCode = order.DeliveryAddress.PostalCode,
                    country = order.DeliveryAddress.Country,
                    latitude = order.DeliveryAddress.Coordinates.Latitude,
                    longitude = order.DeliveryAddress.Coordinates.Longitude
                },
                note = order.Note,
                totalPrice = order.TotalPrice,

                tokens = order.OrderStatusTokens.Select(t => new
                {
                    targetStatus = t.TargetStatus.ToString(),
                    token = t.Token,
                    expiresAt = t.ExpiresAt,
                    createdAt = t.CreatedAt,
                    usedAt = t.UsedAt
                })
            };

            return System.Text.Json.JsonSerializer.Serialize(payload);
        }



        #endregion

        public async Task<List<Order>> FindByRestaurantIdAsync(int restaurantId)
        {
            await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
            await using DbTransaction transaction = await connection.BeginTransactionAsync();

            try
            {
                string sql = SelectOrderWithSnapshotSql + """
                
                    where o.RestaurantId = @RestaurantId
                    """;

                var orders = await template.QueryAsync(
                    connection,
                    transaction,
                    sql,
                    MapOrderToRow,
                    new QueryParameter("@RestaurantId", restaurantId));

                foreach (var order in orders)
                {
                    order.OrderStatusTokens = await FindOrderStatusTokensByOrderIdAsync(connection, transaction, order.Id);
                    order.Items = await FindOrderItemsByOrderIdAsync(connection, transaction, order.Id);
                }

                await transaction.CommitAsync();
                return orders.ToList();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<Order?> FindByIdAsync(int restaurantId, int orderId)
        {
            await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
            await using DbTransaction transaction = await connection.BeginTransactionAsync();

            try
            {
                string sql = SelectOrderWithSnapshotSql + """
                
                    where o.Id = @Id
                    and   o.RestaurantId = @RestaurantId
                    """;

                Order? order = await template.QuerySingleAsync(
                    connection,
                    transaction,
                    sql,
                    MapOrderToRow,
                    new QueryParameter("@Id", orderId),
                    new QueryParameter("@RestaurantId", restaurantId));

                if (order is null)
                {
                    await transaction.RollbackAsync();
                    return null;
                }

                order.OrderStatusTokens = await FindOrderStatusTokensByOrderIdAsync(connection, transaction, order.Id);
                order.Items = await FindOrderItemsByOrderIdAsync(connection, transaction, order.Id);

                await transaction.CommitAsync();
                return order;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<Order?> FindByTokenAsync(string token)
        {
            await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
            await using DbTransaction transaction = await connection.BeginTransactionAsync();

            try
            {
                //The blank line is important for concatenation!!!!
                string sql = SelectOrderWithSnapshotSql + """

                where o.CustomerOrderToken = @Token
                """;

                Order? order =  await template.QuerySingleAsync(
                    connection,
                    transaction,
                    sql,
                    MapOrderToRow,
                    new QueryParameter("@Token", token));

                if (order is null)
                {
                    await transaction.RollbackAsync();
                    return null;
                }

                order.Items = await FindOrderItemsByOrderIdAsync(connection, transaction, order.Id);

                await transaction.CommitAsync();
                return order;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<Order> CreateAsync(Restaurant restaurant, Order order)
        {
            await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
            await using DbTransaction transaction = await connection.BeginTransactionAsync();

            try
            {
                int orderId = await InsertOrderAsync(connection, transaction, order);
                order.Id = orderId;

                order.DeliveryAddress!.OrderId = orderId;

                await InsertDeliveryAddressAsync(
                    connection,
                    transaction,
                    order.DeliveryAddress
                );

                foreach (var token in order.OrderStatusTokens)
                {
                    token.OrderId = orderId;

                    await InsertOrderStatusTokenAsync(
                        connection,
                        transaction,
                        token);
                }

                foreach (OrderItem item in order.Items)
                {
                    item.OrderId = orderId;

                    await InsertOrderItemAsync(
                        connection,
                        transaction,
                        item
                    );
                }

                var webhookDelivery = new WebhookDelivery
                {
                    OrderId = orderId,
                    RestaurantId = order.RestaurantId,
                    WebhookUrl = restaurant.WebhookUrl,
                    Payload = GenerateWebhookPayload(order)
                };

                await InsertWebhookDeliveryAsync(
                    connection,
                    transaction,
                    webhookDelivery);


                await transaction.CommitAsync();
                return order;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus orderStatus)
        {
            const string sql = """
                update Orders
                set OrderStatus = @OrderStatus
                where Id = @Id
                """;

            int affectedRows = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Id", orderId),
                new QueryParameter("@OrderStatus", (int)orderStatus)
            );

            return affectedRows > 0;
        }


        public async Task<bool> UpdateOrderStatusViaTokenAsync(int orderId, OrderStatus targetStatus, IEnumerable<OrderStatusToken> tokenList)
        {
            await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
            await using DbTransaction transaction = await connection.BeginTransactionAsync();

            try
            {

                const string orderSql = """
                    update Orders
                    set OrderStatus = @OrderStatus
                    where Id = @Id
                    """;

                int affectedRows = await template.ExecuteAsync(
                    connection,
                    transaction,
                    orderSql,
                    new QueryParameter("@Id", orderId),
                    new QueryParameter("@OrderStatus", (int)targetStatus)
                );

                const string orderStatusSql = """
                    update OrderStatusToken
                    set UsedAt = @UsedAt
                    where Id = @Id
                    """;

                foreach(var token in tokenList)
                {
                    await template.ExecuteAsync(
                        connection,
                        transaction,
                        orderStatusSql,
                        new QueryParameter("@UsedAt", token.UsedAt),
                        new QueryParameter("@Id", token.Id));
                }

                await transaction.CommitAsync();
                return affectedRows > 0;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

    }
}