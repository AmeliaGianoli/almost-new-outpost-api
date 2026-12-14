using AlmostNewOutpost.Api.Models.Requests;
using AlmostNewOutpost.Api.Models.Responses;


namespace AlmostNewOutpost.Api.Services
{
    public interface IUserService
    {
        Task<List<AdminUserDto>> GetAllAsync(bool includeArchived);
        Task<UserOperationStatus> ArchivedAsync(int userId);
        Task<UserOperationStatus> RestoreAsync(int userId);
        Task<AdminUserDto?> FindUserAsync(int id);
        Task<UserOperationStatus> CreateUserAsync(CreateUserRequest request);
        Task<AdminUserDto?> FindUserByUsernameAsync(string username);
        Task<UserOperationStatus> UpdateUserAsync(int id, UpdateUserRequest request);
    }
}
