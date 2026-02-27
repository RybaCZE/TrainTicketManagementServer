using Microsoft.AspNetCore.Mvc;
using TicketManagement.Services;

namespace TicketManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<ActionResult> Login(LoginDto dto)
        {
            var token = await _authService.Login(dto.Username, dto.Password);

            if (token == null)
                return Unauthorized(new { message = "Invalid username or password" });

            return Ok(new { token });
        }

        // POST: api/auth/register (only for creating new users - can be disabled in production)
        [HttpPost("register")]
        public async Task<ActionResult> Register(RegisterDto dto)
        {
            var user = await _authService.Register(dto.Username, dto.Password, dto.Role);

            if (user == null)
                return BadRequest(new { message = "Username already exists" });

            return Ok(new { message = "User created successfully", username = user.Username, role = user.Role });
        }
    }

    public class LoginDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class RegisterDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "Cashier"; // Default role
    }
}