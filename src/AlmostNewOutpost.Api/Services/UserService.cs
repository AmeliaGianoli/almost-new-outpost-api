using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Requests;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Models.Rows;
using AlmostNewOutpost.Api.Repositories;
using Microsoft.AspNetCore.Identity;
using AlmostNewOutpost.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace AlmostNewOutpost.Api.Services
{
    public class UserService : IUserService
    {
        private readonly IUserAdminRepository _users;
        private readonly IUserRepository _user;
        private readonly IAdminRolesRepository _roles;
        private readonly IPasswordHasher<UserRow> _passwordHasher;
        public UserService(
            IUserAdminRepository users, 
            IUserRepository userRepository, 
            IAdminRolesRepository roles, 
            IPasswordHasher<UserRow> passwordHasher)
        {
            _users = users;
            _user = userRepository;
            _roles = roles;
            _passwordHasher = passwordHasher;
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

        public async Task<UserOperationStatus> CreateUserAsync(CreateUserRequest request)
        {
            string username = request.Username.Trim();
            bool usernameTaken = await _users.IsUsernameTakenAsync(username);
            if (usernameTaken)
            {
                return UserOperationStatus.UsernameTaken;
            }
            if (request.RoleId == null)
            {
                return UserOperationStatus.RoleNotFound;
            }

            var role = await _roles.FindByIdAsync(request.RoleId.Value);
            if (role == null)
            {
                return UserOperationStatus.RoleNotFound;
            }

            string passwordHash = _passwordHasher.HashPassword(
                new UserRow(),
                request.Password);

            var newUser = new User
            {
                Username = username,
                PasswordHash = passwordHash,
                RoleId = request.RoleId.Value,

            };
            // Add the new user to the DbContext so Entity Framework tracks it.
            try
            {
                await _users.AddAsync(newUser);

                // Save the new user to the database.
                await _users.SaveChangesAsync();
            }
            catch (DbUpdateException exception)
                // Only handle the exception if MySQL reports a duplicate-key error (1062).
                when (DatabaseErrors.GetErrorNumber(exception) == DatabaseErrors.DuplicateKey)
            {
                // Convert the database error into a service-level operation status.
                return UserOperationStatus.UsernameTaken;
            }

            // The user was successfully created.
            return UserOperationStatus.Success;
        }
        public async Task<AdminUserDto?> FindUserByUsernameAsync(string username)
        {
            return await _users.FindByUsernameAsync(username);
        }

        public async Task<UserOperationStatus> UpdateUserAsync(int id, UpdateUserRequest request)
        {
            // Find the user
            User? user = await _users.FindByIdAsync(id);

            if (user == null)
            {
                return UserOperationStatus.NotFound;
            }

            // Check whether the username is already taken
            string username = request.Username.Trim();

            bool usernameTaken = await _users.IsUsernameTakenAsync(username, id);

            if (usernameTaken)
            {
                return UserOperationStatus.UsernameTaken;
            }

            // Check whether the requested role exists
            if (request.RoleId == null)
            {
                return UserOperationStatus.RoleNotFound;
            }

            var role = await _roles.FindByIdAsync(request.RoleId.Value);

            if (role == null)
            {
                return UserOperationStatus.RoleNotFound;
            }

            // Update the user
            user.Username = username;
            user.RoleId = request.RoleId.Value;

            // Save the updated username and role ID to the database.
            try
            {
                await _users.SaveChangesAsync();
            }
            catch (DbUpdateException exception)
                // Only handle the exception if MySQL reports a duplicate-key error (1062).
                when (DatabaseErrors.GetErrorNumber(exception) == DatabaseErrors.DuplicateKey)
            {
                // Convert the database error into a service-level operation status.
                return UserOperationStatus.UsernameTaken;
            }

            // The user was successfully updated.
            return UserOperationStatus.Success;
        }

    }
}
