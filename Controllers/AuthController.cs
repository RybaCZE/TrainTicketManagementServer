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

        [HttpPost("login")]
        public async Task<ActionResult> Login(LoginDto dto)
        {
            if (_authService.IsLockedOut(dto.Username))
            {
                var until = _authService.LockoutUntil(dto.Username);
                return StatusCode(429, new { message = $"Too many failed attempts. Try again after {until:HH:mm:ss} UTC." });
            }

            var token = await _authService.Login(dto.Username, dto.Password);

            if (token == null)
            {
                _authService.RecordFailedAttempt(dto.Username);
                return Unauthorized(new { message = "Invalid username or password" });
            }

            _authService.ClearLockout(dto.Username);
            return Ok(new { token });
        }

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
        public string Role { get; set; } = "Cashier";
    }
}