using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Requests;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Models.Rows;
using AlmostNewOutpost.Api.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlmostNewOutpost.Api.Services
{
    public class UserService : IUserService
    {
        private readonly IUserAdminRepository _users;
        private readonly IUserRepository _user;
        private readonly IAdminRolesRepository _roles;
        public UserService(IUserAdminRepository users, IUserRepository userRepository, IAdminRolesRepository roles)
        {
            _users = users;
            _user = userRepository;
            _roles = roles;
        }

        public async Task<List<AdminUserDto>> GetAllAsync(bool includeArchived)
        {
            return await _users.GetAllAsync(includeArchived);
        }

        public async Task<UserOperationStatus> ArchivedAsync(int userId)
        {
            User? user = await _users.FindByIdAsync(userId);
            if (user == null)
            {
                return UserOperationStatus.NotFound;
            }
            if (user.ArchivedAtUtc != null)
            {
                return UserOperationStatus.AlreadyArchived;
            }
            user.ArchivedAtUtc = DateTime.UtcNow;
            await _users.SaveChangesAsync();
            return UserOperationStatus.Success;
        }

        public async Task<UserOperationStatus> RestoreAsync(int userId)
        {
            User? user = await _users.FindByIdAsync(userId);
            if (user == null)
            {
                return UserOperationStatus.NotFound;
            }
            if (user.ArchivedAtUtc == null)
            {
                return UserOperationStatus.NotArchived;
            }
            user.ArchivedAtUtc = null;
            await _users.SaveChangesAsync();
            return UserOperationStatus.Success;
        }


        public async Task<AdminUserDto?> FindUserAsync(int id)
        {
            return await _user.FindUserAsync(id);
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

        //public async Task<AdminUserDto> CreateUserAsync(CreateUserRequest request)
        //{
        //int? roleId = request.RoleId;
        //bool RoleIdExist = await _roles.RoleIdExistsAsync(roleId);
        //if (!RoleIdExist)
        //{
        //throw new InvalidOperationException("Choose a role that exists.");
        //}

        //}
    }
}
