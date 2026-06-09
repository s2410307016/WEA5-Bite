using BITE.Core.Entities;
using BITE.Core.Enums;
using BITE.Core.Interfaces;
using BITE.Infrastructure.Dal.Common;
using System.Data;

namespace BITE.Infrastructure.Dal.Ado
{
    public class AdoUserDao(IConnectionFactory connectionFactory) : IUserDaoAsync
    {
        private readonly AdoTemplate template = new AdoTemplate(connectionFactory);

        #region MapperFunctions

        private static User MapUserToRow(IDataRecord row)
        {
            return new User
            {
                Id = (int)row["Id"],
                Username = (string)row["Username"],
                FirstName = (string)row["FirstName"],
                LastName = (string)row["LastName"],
                Role = (UserRole)(int)row["Role"],
                PasswordHash = (string)row["PasswordHash"],
                OAuthProvider = row["OAuthProvider"] as string,
                OAuthSubjectId = row["OAuthSubjectId"] as string
            };
        }

        #endregion

        public async Task<IEnumerable<User>> FindAllAsync()
        {
            const string sql = """
                select Id, Username, FirstName, LastName, Role, PasswordHash, OAuthProvider, OAuthSubjectId
                from Users
                """;

            return await template.QueryAsync(sql, MapUserToRow);
        }

        public async Task<User?> FindByIdAsync(int id)
        {
            const string sql = """
                select Id, Username, FirstName, LastName, Role, PasswordHash, OAuthProvider, OAuthSubjectId
                from Users
                where Id = @Id
                """;

            return await template.QuerySingleAsync(
                sql,
                MapUserToRow,
                new QueryParameter("@Id", id)
            );
        }

        public async Task<User?> FindByUsernameAsync(string username)
        {
            const string sql = """
                select Id, Username, FirstName, LastName, Role, PasswordHash, OAuthProvider, OAuthSubjectId
                from Users
                where Username = @Username
                """;

            return await template.QuerySingleAsync(
                sql,
                MapUserToRow,
                new QueryParameter("@Username", username)
            );
        }

        public async Task<User> CreateAsync(User user)
        {
            const string sql = """
                insert into Users (Username, FirstName, LastName, Role, PasswordHash, OAuthProvider, OAuthSubjectId)
                output inserted.Id
                values (@Username, @FirstName, @LastName, @Role, @PasswordHash, @OAuthProvider, @OAuthSubjectId)
                """;

            user.Id = await template.ExecuteScalarAsync<int>(
                sql,
                new QueryParameter("@Username", user.Username),
                new QueryParameter("@FirstName", user.FirstName),
                new QueryParameter("@LastName", user.LastName),
                new QueryParameter("@Role", (int)user.Role),
                new QueryParameter("@PasswordHash", user.PasswordHash),
                new QueryParameter("@OAuthProvider", user.OAuthProvider),
                new QueryParameter("@OAuthSubjectId", user.OAuthSubjectId)
            );

            return user;
        }

        public async Task<bool> UpdateAsync(User user)
        {
            const string sql = """
                update Users
                set Username = @Username,
                    FirstName = @FirstName,
                    LastName = @LastName,
                    Role = @Role,
                    PasswordHash = @PasswordHash,
                    OAuthProvider = @OAuthProvider,
                    OAuthSubjectId = @OAuthSubjectId
                where Id = @Id
                """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Id", user.Id),
                new QueryParameter("@Username", user.Username),
                new QueryParameter("@FirstName", user.FirstName),
                new QueryParameter("@LastName", user.LastName),
                new QueryParameter("@Role", (int)user.Role),
                new QueryParameter("@PasswordHash", user.PasswordHash),
                new QueryParameter("@OAuthProvider", user.OAuthProvider),
                new QueryParameter("@OAuthSubjectId", user.OAuthSubjectId)
            );

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = """
                delete from Users
                where Id = @Id
                """;

            int rowsAffected = await template.ExecuteAsync(
                sql,
                new QueryParameter("@Id", id)
            );

            return rowsAffected > 0;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            const string sql = """
                select count(*)
                from Users
                where Id = @Id
                """;

            int count = await template.ExecuteScalarAsync<int>(
                sql,
                new QueryParameter("@Id", id)
            );

            return count > 0;
        }
    }
}