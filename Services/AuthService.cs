using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TicketManagement.Data;
using TicketManagement.Models;

namespace TicketManagement.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        private static readonly Dictionary<string, (int Count, DateTime Until)> _lockouts = new();
        private const int MaxAttempts = 5;
        private const int LockoutMinutes = 15;

        public AuthService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public bool IsLockedOut(string username)
        {
            if (!_lockouts.TryGetValue(username, out var lockout)) return false;
            if (lockout.Item1 < MaxAttempts) return false;
            if (lockout.Item2 <= DateTime.UtcNow)
            {
                _lockouts.Remove(username);
                return false;
            }
            return true;
        }

        public DateTime LockoutUntil(string username) =>
            _lockouts.TryGetValue(username, out var lockout) ? lockout.Item2 : DateTime.UtcNow;

        public void RecordFailedAttempt(string username)
        {
            var current = _lockouts.GetValueOrDefault(username, (0, DateTime.UtcNow));
            var newCount = current.Item1 + 1;
            var lockoutUntil = newCount >= MaxAttempts
                ? DateTime.UtcNow.AddMinutes(LockoutMinutes)
                : DateTime.UtcNow.AddMinutes(1);
            _lockouts[username] = (newCount, lockoutUntil);
        }

        public void ClearLockout(string username) => _lockouts.Remove(username);

        public async Task<string?> Login(string username, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
                return null;

            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                return null;

            return GenerateJwtToken(user);
        }

        public async Task<User?> Register(string username, string password, string role)
        {
            if (await _context.Users.AnyAsync(u => u.Username == username))
                return null;

            var user = new User
            {
                Username = username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = role
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"];
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpirationMinutes"]!)),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}