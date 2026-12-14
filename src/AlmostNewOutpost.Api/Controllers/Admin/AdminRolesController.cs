using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace AlmostNewOutpost.Api.Controllers.Admin
{
    /// <summary>
    /// retrieves roles by role ID and role name
    /// </summary>
    [ApiController]
    [Route("api/admin/roles")]
    public class AdminRolesController : ControllerBase
    {
        //private readonly OutpostDbContext _db;
        private readonly IAdminRolesService _roles;
        public AdminRolesController(IAdminRolesService rolesService)
        {
            //_db = db;
            _roles = rolesService;
        }

        

        [HttpGet]
        public async Task<ActionResult<List<RoleDto>>> GetAll()
        {

            List<RoleDto> roles = await _roles.GetAll();
            return Ok(roles);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<RoleDto>> GetById([FromRoute] int id)
        {
            RoleDto? role = await _roles.FindByIdAsync(id);
            if (role == null)
            {
                return Problem(title: "Role not found.", statusCode: StatusCodes.Status404NotFound);
            }
            return Ok(role);
        }

        [HttpGet("{roleId:int}/users")]
        public async Task<ActionResult<List<AdminUserDto>>> GetByRole([FromRoute] int roleId)
        {

            List<AdminUserDto> users = await _roles.GetByRoleAsync(roleId);
            if (users == null)
            {
                return Problem(title: "Role not found.", statusCode: StatusCodes.Status404NotFound);
            }

            return Ok(users);
        }

    }
}
