using BITE.Core.Entities;

namespace BITE.Core.Interfaces
{
    public interface IUserDaoAsync
    {
        Task<IEnumerable<User>> FindAllAsync();
        Task<User?> FindByIdAsync(int id);
        Task<User?> FindByUsernameAsync(string username);

        Task<User> CreateAsync(User user);
        Task<bool> UpdateAsync(User user);
        Task<bool> DeleteAsync(int id);

        Task<bool> ExistsAsync(int id);
    }
}