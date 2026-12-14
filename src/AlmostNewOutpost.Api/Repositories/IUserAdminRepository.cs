using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Models.Entities;
namespace AlmostNewOutpost.Api.Repositories
{
    public interface IUserAdminRepository
    {
        Task<List<AdminUserDto>> GetAllAsync(bool includeArchived);
        Task<User?> FindByIdAsync(int userId);
        Task SaveChangesAsync();
        Task<List<AdminUserDto>> GetByRoleAsync(int roleId);
        Task<bool> IsUsernameTakenAsync(string username, int? excludeUserId = null);
        Task AddAsync(User user);
        Task<AdminUserDto?> FindByUsernameAsync(string username);

    }
}
