using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace AlmostNewOutpost.Api.Repositories
{
    public class UserAdminRepository : IUserAdminRepository
    {
        private readonly OutpostDbContext _db;
        public UserAdminRepository(OutpostDbContext db)
        {
            _db = db;
        }
        public async Task<List<AdminUserDto>> GetAllAsync(bool includeArchived)
        {
            List<AdminUserDto> users = await(
               from user in _db.Users
               join role in _db.Roles on user.RoleId equals role.RoleId
               where includeArchived || user.ArchivedAtUtc == null
               orderby user.Username
               select new AdminUserDto
               {
                   Id = user.UserId,
                   Username = user.Username,
                   RoleId = role.RoleId,
                   Role = role.RoleName,
                   ArchivedAtUtc = user.ArchivedAtUtc,
               }).ToListAsync();

            return(users);
        }

        public async Task<User?> FindByIdAsync(int userId)
        {
            return await _db.Users.FindAsync(userId);
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }

        public async Task<AdminUserDto?> FindUserAsync(int id)
        {
            AdminUserDto? adminUser = await (
                            from user in _db.Users
                            join role in _db.Roles on user.RoleId equals role.RoleId
                            where user.UserId == id
                            select new AdminUserDto
                            {
                                Id = user.UserId,
                                Username = user.Username,
                                RoleId = role.RoleId,
                                Role = role.RoleName,
                                ArchivedAtUtc = user.ArchivedAtUtc,
                            }).FirstOrDefaultAsync();
            return adminUser;

        }

        public async Task<List<AdminUserDto>> GetByRoleAsync(int roleId)
        {
            List<AdminUserDto> users = await (
               from user in _db.Users
               join role in _db.Roles on user.RoleId equals role.RoleId
               where role.RoleId == roleId 
               && user.ArchivedAtUtc == null
               orderby user.Username
               select new AdminUserDto
               {
                   Id = user.UserId,
                   Username = user.Username,
                   RoleId = role.RoleId,
                   Role = role.RoleName,
                   ArchivedAtUtc = user.ArchivedAtUtc,
               }).ToListAsync();

            return (users);
        }
        public async Task<bool> IsUsernameTakenAsync(string username, int? excludeUserId = null)
        {
            return await _db.Users.AnyAsync(user => user.Username == username &&
            (excludeUserId == null || user.UserId != excludeUserId));
        }

        public async Task AddAsync(User user)
        {
            await _db.Users.AddAsync(user);
        }

        public async Task<AdminUserDto?> FindByUsernameAsync(string username)
        {
            return await (
                from u in _db.Users
                join r in _db.Roles on u.RoleId equals r.RoleId
                where u.Username == username
                select new AdminUserDto
                {
                    Id = u.UserId,
                    Username = u.Username,
                    RoleId = r.RoleId,
                    Role = r.RoleName,
                    ArchivedAtUtc = u.ArchivedAtUtc
                }
        ).FirstOrDefaultAsync();
        }
    }
}
