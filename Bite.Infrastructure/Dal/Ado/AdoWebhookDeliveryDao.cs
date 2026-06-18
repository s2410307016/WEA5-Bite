using BITE.Core.Entities;
using BITE.Infrastructure.Dal.Common;
using BITE.Infrastructure.Interfaces;
using System.Data;

namespace BITE.Infrastructure.Dal.Ado
{
    public class AdoWebhookDeliveryDao(IConnectionFactory connectionFactory) : IWebhookDeliveryDaoAsync
    {
        private readonly AdoTemplate template = new AdoTemplate(connectionFactory);

        private static WebhookDelivery MapWebhookDeliveryToRow(IDataRecord row)
        {
            return new WebhookDelivery
            {
                Id = (int)row["Id"],
                OrderId = (int)row["OrderId"],
                RestaurantId = (int)row["RestaurantId"],
                WebhookUrl = (string)row["WebhookUrl"],
                Payload = (string)row["Payload"],
                Attempts = (int)row["Attempts"],
                LastError = row["LastError"] == DBNull.Value ? null : (string)row["LastError"],
                SentAt = row["SentAt"] == DBNull.Value ? null : (DateTime)row["SentAt"],
                CreatedAt = (DateTime)row["CreatedAt"]
            };
        }

        //public async Task CreateAsync(WebhookDelivery webhookDelivery)
        //{
        //    const string sql = """
        //        insert into WebhookDelivery(OrderId, RestaurantId, WebhookUrl, Payload)
        //        values(@OrderId, @RestaurantId, @WebhookUrl, @Payload)
        //        """;

        //    await template.ExecuteAsync(sql,
        //        new QueryParameter("@OrderId", webhookDelivery.OrderId),
        //        new QueryParameter("@RestaurantId", webhookDelivery.RestaurantId),
        //        new QueryParameter("@WebhookUrl", webhookDelivery.WebhookUrl),
        //        new QueryParameter("@Payload", webhookDelivery.Payload)
        //    );
        //}

        public async Task<IEnumerable<WebhookDelivery>> FindPendingAsync(int maxAttempts)
        {
            const string sql = """
                select Id, OrderId, RestaurantId, WebhookUrl, Payload,
                       Attempts, LastError, SentAt, CreatedAt
                from WebhookDelivery
                where SentAt is null
                  and Attempts < @MaxAttempts
                order by CreatedAt
                """;

            return await template.QueryAsync(sql, MapWebhookDeliveryToRow, new QueryParameter("@MaxAttempts", maxAttempts));
        }

        public async Task MarkAsSentAsync(int webhookDeliveryId)
        {
            const string sql = """
                update WebhookDelivery
                set SentAt = SYSUTCDATETIME(),
                    LastError = null
                where Id = @Id
                """;

            await template.ExecuteAsync(sql, new QueryParameter("@Id", webhookDeliveryId));
        }

        public async Task MarkAsFailedAsync(int webhookDeliveryId, string errorMessage)
        {
            const string sql = """
                update WebhookDelivery
                set Attempts = Attempts + 1,
                    LastError = @LastError
                where Id = @Id
                """;

            await template.ExecuteAsync(sql,
                new QueryParameter("@Id", webhookDeliveryId),
                new QueryParameter("@LastError", errorMessage)
            );
        }
    }
}