using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Role_Based_Access_Control_System.DTOS;
using Role_Based_Access_Control_System.Models;
using Role_Based_Access_Control_System.Services;

namespace Role_Based_Access_Control_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ITokenService _tokenService;

        public AuthController(IUserService userService, ITokenService tokenService)
        {
            _userService = userService;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            var user = await _userService.Authenticate(req.Username, req.Password);
            if (user == null)
                return Unauthorized(new { message = "Username or password is incorrect" });

            var token = _tokenService.GenerateToken(user);

            var userDto = new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Roles = user.UserRoles.Select(ur => ur.Role.Name).ToList()
            };

            return Ok(new { token, user = userDto });
        }


        [HttpPost("register")]
       // [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            try
            {
                var user = await _userService.Register(req.Username, req.Password, req.Role);

                var userDto = new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Roles = user.UserRoles.Select(ur => ur.Role.Name).ToList()
                };

                return Ok(userDto);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}
