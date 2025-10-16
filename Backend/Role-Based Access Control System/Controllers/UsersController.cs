using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Role_Based_Access_Control_System.DTOS;
using Role_Based_Access_Control_System.Services;

namespace Role_Based_Access_Control_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? search,
            [FromQuery] string? role,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0 || pageSize > 100) pageSize = 10;

            var query = _userService.Query()
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .AsQueryable();

            // Filter by search: either username contains OR user ID matches
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.ToLower();

                // Try parse search as int for userId
                bool isUserId = int.TryParse(search, out int userId);

                if (isUserId)
                {
                    // Search user by Id or username contains
                    query = query.Where(u => u.Id == userId || u.Username.ToLower().Contains(search));
                }
                else
                {
                    query = query.Where(u => u.Username.ToLower().Contains(search));
                }
            }

            // Filter by role name
            if (!string.IsNullOrWhiteSpace(role))
            {
                role = role.ToLower();
                query = query.Where(u => u.UserRoles.Any(ur => ur.Role.Name.ToLower() == role));
            }

            var totalUsers = await query.CountAsync();

            var users = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var userDtos = users.Select(u => new UserDto
            {
                Id = u.Id,
                Username = u.Username,
                Roles = u.UserRoles.Select(ur => ur.Role.Name).ToList()
            });

            return Ok(new
            {
                totalItems = totalUsers,
                page,
                pageSize,
                totalPages = (int)Math.Ceiling(totalUsers / (double)pageSize),
                items = userDtos
            });
        }


        [HttpPost("{userId}/assign-role")]
        public async Task<IActionResult> AssignRole(int userId, [FromBody] string roleName)
        {
            try
            {
                await _userService.AssignRole(userId, roleName);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
