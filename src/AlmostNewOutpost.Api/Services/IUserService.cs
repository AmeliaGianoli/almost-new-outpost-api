using AlmostNewOutpost.Api.Models.Requests;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Models.Rows;
using Microsoft.AspNetCore.Mvc;

namespace AlmostNewOutpost.Api.Services
{
    public interface IUserService
    {
        Task<List<AdminUserDto>> GetAllAsync(bool includeArchived);
        Task<UserOperationStatus> ArchivedAsync(int userId);
        Task<UserOperationStatus> RestoreAsync(int userId);
        Task<AdminUserDto?> FindUserAsync(int id);
        //Task<AdminUserDto> CreateUserAsync(CreateUserRequest request);

        Task<List<AdminUserDto>> GetByRoleAsync(int roleId);
    }
}
