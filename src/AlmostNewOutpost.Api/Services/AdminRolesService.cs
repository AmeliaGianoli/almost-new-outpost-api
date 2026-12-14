using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Repositories;

namespace AlmostNewOutpost.Api.Services
{
    public class AdminRolesService : IAdminRolesService
    {
        private readonly IAdminRolesRepository _roles;
        private readonly IUserAdminRepository _users;
        public AdminRolesService(IAdminRolesRepository roles, IUserAdminRepository users)
        {
            _roles = roles;
            _users = users;
        }
        public async Task<List<RoleDto>> GetAll()
        {
            return await _roles.GetAll();
        }

        public async Task<RoleDto?> FindByIdAsync(int roleId)
        {
            return await _roles.FindByIdAsync(roleId);
        }

        public async Task<List<AdminUserDto>> GetByRoleAsync(int roleId)
        {
            RoleDto? roleExists = await _roles.FindByIdAsync(roleId);
            if (roleExists == null)
            {
                return null;
            }

            return await _users.GetByRoleAsync(roleId);
        }
    }
}
