using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;
//using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlmostNewOutpost.Api.Repositories
{
    public class AdminRolesRepository : IAdminRolesRepository
    {
        private readonly OutpostDbContext _db;
        public AdminRolesRepository(OutpostDbContext db)
        {
            _db = db;
        }
        public async Task<List<RoleDto>> GetAll()
        {
            List<RoleDto> roles = await _db.Roles
                .OrderBy(role => role.RoleId)
                .Select(role => new RoleDto { RoleId = role.RoleId, RoleName = role.RoleName })
                .ToListAsync();

            return(roles);
        }
        public async Task<RoleDto?> FindByIdAsync(int roleId)
        {
            RoleDto? adminRole = await (
                from role in _db.Roles
                where role.RoleId == roleId
                select new RoleDto { RoleId = role.RoleId, 
                    RoleName = role.RoleName }
                ).FirstOrDefaultAsync();

            return adminRole;
        }

        //public async Task<bool> RoleIdExistsAsync(int? roleId)
        //{
        //    return await _db.Roles.AnyAsync(role => role.RoleId == roleId);
        //}

    }
}
