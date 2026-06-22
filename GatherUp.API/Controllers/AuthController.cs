using GatherUp.core.DO;
using GatherUp.core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace GatherUp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IRepository<EventManager> _managerRepo;
        private readonly IRepository<EventHost> _hostRepo;
        private readonly IConfiguration _config;

        public AuthController(IRepository<EventManager> managerRepo, IRepository<EventHost> hostRepo, IConfiguration config)
        {
            _managerRepo = managerRepo;
            _hostRepo = hostRepo;
            _config = config;
        }

        public record LoginRequest(string Email, string Password);

        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // בדוק אם הוא מנהל
            var manager = _managerRepo.GetAll().FirstOrDefault(m => m.Email == request.Email);
            if (manager != null)
                return Ok(new { token = GenerateToken(manager.Id, manager.Name, "Manager") });

            // בדוק אם הוא מארח
            var host = _hostRepo.GetAll().FirstOrDefault(h => h.Email == request.Email);
            if (host != null)
                return Ok(new { token = GenerateToken(host.Id, host.Name, "Host") });

            return Unauthorized("Invalid credentials");
        }

        private string GenerateToken(int id, string name, string role)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, id.ToString()),
                new Claim(ClaimTypes.Name, name),
                new Claim(ClaimTypes.Role, role)
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(8),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
