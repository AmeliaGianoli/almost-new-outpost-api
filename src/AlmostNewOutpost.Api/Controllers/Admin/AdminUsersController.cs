using AlmostNewOutpost.Api.Models.Requests;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AlmostNewOutpost.Api.Controllers.Admin
{
    /// <summary>
    /// Connects each user to their role
    /// </summary>
    [ApiController]
    [Route("api/admin/users")]
    public class AdminUsersController : ControllerBase
    {
        private readonly IUserService _userService;
        public AdminUsersController(IUserService userService)
        {

            _userService = userService;
        }

        
        [HttpGet]
        public async Task<ActionResult<List<AdminUserDto>>> GetAll([FromQuery] bool includeArchived = false)
        {
            List<AdminUserDto> users = await _userService.GetAllAsync(includeArchived);
            return Ok(users);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<AdminUserDto>> GetById([FromRoute] int id)
        {
            AdminUserDto? adminUser = await _userService.FindUserAsync(id);


            if (adminUser == null)
            {
                return Problem(title: "User not found.", statusCode: StatusCodes.Status404NotFound);
            }
            return Ok(adminUser);
        }


        [HttpPost]
        public async Task<ActionResult<AdminUserDto>> Create(CreateUserRequest request)
        {
            UserOperationStatus status = await _userService.CreateUserAsync(request);

            if (status != UserOperationStatus.Success)
            {
                return MapStatusToResponse(status);
            }

            AdminUserDto? created = await _userService.FindUserByUsernameAsync(request.Username.Trim());

            if (created == null)
            {
                return Problem(
                    title: "The user was created, but could not be retrieved.",
                    statusCode: StatusCodes.Status500InternalServerError);
            }

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<AdminUserDto>> Update(UpdateUserRequest request, [FromRoute] int id)
        {
            // Ask the service to update the user and return the operation status
            UserOperationStatus status = await _userService.UpdateUserAsync(id, request);

            // If the update failed, convert the operation status into an HTTP response
            if (status != UserOperationStatus.Success)
            {
                return MapStatusToResponse(status);
            }

            // Retrieve the updated user as an AdminUserDto
            AdminUserDto? updated = await _userService.FindUserAsync(id);

            // Handle the unlikely case where the user cannot be retrieved after updating
            if (updated == null)
            {
                return Problem(
                    title: "The user was updated, but could not be retrieved.",
                    statusCode: StatusCodes.Status500InternalServerError);
            }

            // Return HTTP 200 OK with the updated user information
            return Ok(updated);
            
        }

        [HttpPost("{id:int}/archive")]
        public async Task<IActionResult> Archive(int id)
        {
            UserOperationStatus status = await _userService.ArchivedAsync(id);

            switch (status)
            {
                case UserOperationStatus.Success:
                    return NoContent();
                case UserOperationStatus.NotFound:
                    return Problem(title: "User not found.", 
                        statusCode: StatusCodes.Status404NotFound);
                case UserOperationStatus.AlreadyArchived:
                    return Problem(title: "User is already archived.", 
                        statusCode: StatusCodes.Status409Conflict);
                default:
                    return Problem(title: "Something went wrong.", 
                        statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost("{id:int}/restore")]
        public async Task<IActionResult> Restore(int id)
        {
            UserOperationStatus status = await _userService.RestoreAsync(id);

            switch (status)
            {
                case UserOperationStatus.Success:
                    return NoContent();
                case UserOperationStatus.NotFound:
                    return Problem(title: "User not found.",
                        statusCode: StatusCodes.Status404NotFound);
                case UserOperationStatus.NotArchived:
                    return Problem(title: "User is not archived.",
                        statusCode: StatusCodes.Status409Conflict);
                default:
                    return Problem(title: "Something went wrong.",
                        statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        private ActionResult MapStatusToResponse(UserOperationStatus status)
        {
            switch (status)
            {
                case UserOperationStatus.UsernameTaken:
                    return Problem(title: "That username is already taken.", statusCode: StatusCodes.Status409Conflict);
                case UserOperationStatus.RoleNotFound:
                    ModelState.AddModelError(nameof(CreateUserRequest.RoleId), "Choose a role that exists.");
                    return ValidationProblem(ModelState);
                case UserOperationStatus.NotFound:
                    return Problem(title: "User not found.", statusCode: StatusCodes.Status404NotFound);
                default:
                    return Problem(title: "Something went wrong.", statusCode: StatusCodes.Status500InternalServerError);
            }
        }
    }
}
