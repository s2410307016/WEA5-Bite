using BITE.Core.Entities;
using BITE.Infrastructure.Dal.Common;
using BITE.Infrastructure.Interfaces;
using System.Data;
using System.Data.Common;

namespace BITE.Infrastructure.Dal.Ado
{
    public class AdoOpeningTimeDao(IConnectionFactory connectionFactory) : IOpeningTimeDaoAsync
    {
        private readonly AdoTemplate template = new AdoTemplate(connectionFactory);

        #region MapperFunctions

        private static OpeningTimes MapOpeningTimeToRow(IDataRecord row)
        {
            return new OpeningTimes
            {
                Id = (int)row["Id"],
                RestaurantId = (int)row["RestaurantId"],

                DayOfWeek = row["DayOfWeek"] == DBNull.Value
                    ? null
                    : (DayOfWeek)(int)row["DayOfWeek"],

                Date = row["Date"] == DBNull.Value
                    ? null
                    : DateOnly.FromDateTime((DateTime)row["Date"]),

                Open = row["OpenFrom"] == DBNull.Value
                    ? null
                    : TimeOnly.FromTimeSpan((TimeSpan)row["OpenFrom"]),

                Close = row["OpenTo"] == DBNull.Value
                    ? null
                    : TimeOnly.FromTimeSpan((TimeSpan)row["OpenTo"]),

                IsClosed = (bool)row["IsClosed"]
            };
        }

        #endregion

        #region HelperFunctions

        private async Task<int> InsertOpeningTimeAsync(
            DbConnection connection,
            DbTransaction transaction,
            int restaurantId,
            OpeningTimes openingTime)
        {
            const string sql = """
                insert into OpeningTimes (RestaurantId, DayOfWeek, Date, OpenFrom, OpenTo, IsClosed)
                output inserted.Id
                values (@RestaurantId, @DayOfWeek, @Date, @OpenFrom, @OpenTo, @IsClosed)
                """;

            return await template.ExecuteScalarAsync<int>(
                connection,
                transaction,
                sql,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@DayOfWeek", openingTime.DayOfWeek is null ? null : (int)openingTime.DayOfWeek),
                new QueryParameter("@Date", openingTime.Date?.ToDateTime(TimeOnly.MinValue)),
                new QueryParameter("@OpenFrom", openingTime.Open?.ToTimeSpan()),
                new QueryParameter("@OpenTo", openingTime.Close?.ToTimeSpan()),
                new QueryParameter("@IsClosed", openingTime.IsClosed)
            );
        }

        #endregion

        public async Task<IEnumerable<OpeningTimes>> FindAllAsync()
        {
            const string sql = """
                select Id, RestaurantId, DayOfWeek, Date, OpenFrom, OpenTo, IsClosed
                from OpeningTimes
                """;

            return await template.QueryAsync(sql, MapOpeningTimeToRow);
        }

        public async Task<IEnumerable<OpeningTimes>> FindByRestaurantIdAsync(int restaurantId)
        {
            const string sql = """
                select Id, RestaurantId, DayOfWeek, Date, OpenFrom, OpenTo, IsClosed
                from OpeningTimes
                where RestaurantId = @RestaurantId
                """;

            return await template.QueryAsync(
                sql,
                MapOpeningTimeToRow,
                new QueryParameter("@RestaurantId", restaurantId)
            );
        }

        public async Task<OpeningTimes?> FindByIdAsync(int id)
        {
            const string sql = """
                select Id, RestaurantId, DayOfWeek, Date, OpenFrom, OpenTo, IsClosed
                from OpeningTimes
                where Id = @Id
                """;

            return await template.QuerySingleAsync(
                sql,
                MapOpeningTimeToRow,
                new QueryParameter("@Id", id)
            );
        }

        public async Task<OpeningTimes?> FindByRestaurantIdAndOpeningTimeIdAsync(int restaurantId, int openingTimeId)
        {
            const string sql = """
                select Id, RestaurantId, DayOfWeek, Date, OpenFrom, OpenTo, IsClosed
                from OpeningTimes
                where Id = @OpeningTimeId
                  and RestaurantId = @RestaurantId
                """;

            return await template.QuerySingleAsync(
                sql,
                MapOpeningTimeToRow,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@OpeningTimeId", openingTimeId)
            );
        }

        public async Task<OpeningTimes> CreateAsync(int restaurantId, OpeningTimes openingTime)
        {
            await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
            await using DbTransaction transaction = await connection.BeginTransactionAsync();

            try
            {
                openingTime.RestaurantId = restaurantId;

                openingTime.Id = await InsertOpeningTimeAsync(
                    connection,
                    transaction,
                    restaurantId,
                    openingTime
                );

                await transaction.CommitAsync();

                return openingTime;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> UpdateAsync(OpeningTimes openingTime)
        {
            const string sql = """
                update OpeningTimes
                set DayOfWeek = @DayOfWeek,
                    Date = @Date,
                    OpenFrom = @OpenFrom,
                    OpenTo = @OpenTo,
                    IsClosed = @IsClosed
                where Id = @Id
                """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Id", openingTime.Id),
                new QueryParameter("@DayOfWeek", openingTime.DayOfWeek is null ? null : (int)openingTime.DayOfWeek),
                new QueryParameter("@Date", openingTime.Date?.ToDateTime(TimeOnly.MinValue)),
                new QueryParameter("@OpenFrom", openingTime.Open?.ToTimeSpan()),
                new QueryParameter("@OpenTo", openingTime.Close?.ToTimeSpan()),
                new QueryParameter("@IsClosed", openingTime.IsClosed)
            );

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = """
                delete from OpeningTimes
                where Id = @Id
                """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Id", id)
            );

            return rowsAffected > 0;
        }

        public async Task ReplaceForRestaurantAsync(int restaurantId, IEnumerable<OpeningTimes> openingTimes)
        {
            await using DbConnection connection = await connectionFactory.CreateConnectionAsync();
            await using DbTransaction transaction = await connection.BeginTransactionAsync();

            try
            {
                // Opening times are usually edited as a complete weekly/special-date set.
                // Therefore we delete the old rows for this restaurant and insert the new rows in one transaction.

                await template.ExecuteAsync(
                    connection,
                    transaction,
                    """
                    delete from OpeningTimes
                    where RestaurantId = @RestaurantId
                    """,
                    new QueryParameter("@RestaurantId", restaurantId)
                );

                foreach (OpeningTimes openingTime in openingTimes)
                {
                    openingTime.RestaurantId = restaurantId;

                    openingTime.Id = await InsertOpeningTimeAsync(
                        connection,
                        transaction,
                        restaurantId,
                        openingTime
                    );
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<OpeningTimes>> FindEffectiveForDateAsync(int restaurantId, DateOnly date) // if its a normal workday, but the date is set (date overrides)
        {
            const string specialDateSql = """
                select Id, RestaurantId, DayOfWeek, Date, OpenFrom, OpenTo, IsClosed
                from OpeningTimes
                where RestaurantId = @RestaurantId
                and Date = @Date
                """;

            List<OpeningTimes> specialOpeningTimes = (await template.QueryAsync(
                specialDateSql,
                MapOpeningTimeToRow,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@Date", date.ToDateTime(TimeOnly.MinValue))
            )).ToList();

            // A concrete date overrides the normal weekday rule.
            // Example: normally open on Monday, but closed on 2026-12-24.
            if (specialOpeningTimes.Count > 0)
            {
                return specialOpeningTimes;
            }

            const string weekdaySql = """
                select Id, RestaurantId, DayOfWeek, Date, OpenFrom, OpenTo, IsClosed
                from OpeningTimes
                where RestaurantId = @RestaurantId
                and DayOfWeek = @DayOfWeek
                """;

            return await template.QueryAsync(
                weekdaySql,
                MapOpeningTimeToRow,
                new QueryParameter("@RestaurantId", restaurantId),
                new QueryParameter("@DayOfWeek", (int)date.DayOfWeek)
            );
        }
    }
}