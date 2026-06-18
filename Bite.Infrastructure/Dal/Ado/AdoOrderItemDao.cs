//using BITE.Core.Entities;
//using BITE.Core.Interfaces;
//using BITE.Infrastructure.Dal.Common;
//using System.Data;
//using System.Data.Common;

//namespace BITE.Infrastructure.Dal.Ado
//{
//    public class AdoOrderItemDao(IConnectionFactory connectionFactory) : IOrderItemDaoAsync
//    {
//        private readonly AdoTemplate template = new AdoTemplate(connectionFactory);

//        #region MapperFunctions

//        private static OrderItem MapOrderItemToRow(IDataRecord row)
//        {
//            return new OrderItem
//            {
//                Id = (int)row["Id"],
//                OrderId = (int)row["OrderId"],
//                MenuItemId = (int)row["MenuItemId"],
//                Name = (string)row["Name"],
//                Description = row["Description"] as string,
//                Quantity = (int)row["Quantity"],
//                Price = (decimal)row["Price"]
//            };
//        }

//        #endregion

//        #region HelperFunctions

//        private async Task<int> InsertOrderItemAsync(
//            DbConnection connection,
//            DbTransaction transaction,
//            int orderId,
//            OrderItem orderItem)
//        {
//            const string sql = """
//                insert into OrderItems (OrderId, MenuItemId, Quantity, Price)
//                output inserted.Id
//                values (@OrderId, @MenuItemId, @Quantity, @Price)
//                """;

//            return await template.ExecuteScalarAsync<int>(
//                connection,
//                transaction,
//                sql,
//                new QueryParameter("@OrderId", orderId),
//                new QueryParameter("@MenuItemId", orderItem.MenuItemId),
//                new QueryParameter("@Quantity", orderItem.Quantity),
//                new QueryParameter("@Price", orderItem.Price)
//            );
//        }

//        #endregion

//        public async Task<IEnumerable<OrderItem>> FindAllAsync()
//        {
//            const string sql = """
//                select Id, OrderId, MenuItemId, Name, Description, Quantity, Price
//                from OrderItems
//                """;

//            return await template.QueryAsync(sql, MapOrderItemToRow);
//        }

//        public async Task<IEnumerable<OrderItem>> FindByOrderIdAsync(int orderId)
//        {
//            const string sql = """
//                select Id, OrderId, MenuItemId, Name, Description, Quantity, Price
//                from OrderItems
//                where OrderId = @OrderId
//                """;

//            return await template.QueryAsync(
//                sql,
//                MapOrderItemToRow,
//                new QueryParameter("@OrderId", orderId)
//            );
//        }

//        public async Task<OrderItem?> FindByIdAsync(int id)
//        {
//            const string sql = """
//                select Id, OrderId, MenuItemId, Name, Description, Quantity, Price
//                from OrderItems
//                where Id = @Id
//                """;

//            return await template.QuerySingleAsync(
//                sql,
//                MapOrderItemToRow,
//                new QueryParameter("@Id", id)
//            );
//        }

//        public async Task<OrderItem> CreateAsync(int orderId, OrderItem orderItem)
//        {
//            await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
//            await using DbTransaction transaction = await connection.BeginTransactionAsync();

//            try
//            {
//                orderItem.OrderId = orderId;

//                orderItem.Id = await InsertOrderItemAsync(
//                    connection,
//                    transaction,
//                    orderId,
//                    orderItem
//                );

//                await transaction.CommitAsync();

//                return orderItem;
//            }
//            catch
//            {
//                await transaction.RollbackAsync();
//                throw;
//            }
//        }

//        public async Task<bool> UpdateAsync(OrderItem orderItem)
//        {
//            const string sql = """
//                update OrderItems
//                set OrderId = @OrderId,
//                    MenuItemId = @MenuItemId,
//                    Name = @Name,
//                    Description = @Description, 
//                    Quantity = @Quantity,
//                    Price = @Price
//                where Id = @Id
//                """;

//            int affectedRows = await template.ExecuteAsync(
//                sql,
//                new QueryParameter("@Id", orderItem.Id),
//                new QueryParameter("@OrderId", orderItem.OrderId),
//                new QueryParameter("@MenuItemId", orderItem.MenuItemId),
//                new QueryParameter("@Name", orderItem.Name),
//                new QueryParameter("@Description", orderItem.Description),
//                new QueryParameter("@Quantity", orderItem.Quantity),
//                new QueryParameter("@Price", orderItem.Price)
//            );

//            return affectedRows > 0;
//        }

//        public async Task<bool> DeleteAsync(int id)
//        {
//            const string sql = """
//                delete from OrderItems
//                where Id = @Id
//                """;

//            int affectedRows = await template.ExecuteAsync(
//                sql,
//                new QueryParameter("@Id", id)
//            );

//            return affectedRows > 0;
//        }

//        public async Task ReplaceForOrderAsync(int orderId, IEnumerable<OrderItem> orderItems)
//        {
//            await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
//            await using DbTransaction transaction = await connection.BeginTransactionAsync();

//            try
//            {
//                // OrderItems are usually part of one complete order.
//                // If we replace them, we delete the old rows and insert the new rows in one transaction.
//                await template.ExecuteAsync(
//                    connection,
//                    transaction,
//                    """
//                    delete from OrderItems
//                    where OrderId = @OrderId
//                    """,
//                    new QueryParameter("@OrderId", orderId)
//                );

//                foreach (OrderItem orderItem in orderItems)
//                {
//                    orderItem.OrderId = orderId;

//                    orderItem.Id = await InsertOrderItemAsync(
//                        connection,
//                        transaction,
//                        orderId,
//                        orderItem
//                    );
//                }

//                await transaction.CommitAsync();
//            }
//            catch
//            {
//                await transaction.RollbackAsync();
//                throw;
//            }
//        }
//    }
//}