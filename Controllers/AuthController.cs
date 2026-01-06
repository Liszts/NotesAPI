using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using NotesApi.Data;
using NotesApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace NotesApi.Controllers
{
    [ApiController]
    [Route("")]
    public class AuthController(AppDbContext context, IConfiguration configuration) : ControllerBase
    {
        [HttpPost("register")]
        public IActionResult Register([FromBody] User user)
        {
            if (context.Users.Any(u => u.Email == user.Email))
                return BadRequest("Email already exists");

            context.Users.Add(user);
            context.SaveChanges();

            return Created("", user);
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] User loginData)
        {
            var user = context.Users.FirstOrDefault(u =>
                u.Email == loginData.Email && u.Password == loginData.Password);

            if (user == null)
                return Unauthorized("Invalid credentials");

            var tokenHandler = new JwtSecurityTokenHandler();

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity([
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email)
                ]),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(configuration["JwtKey"] ?? throw new InvalidOperationException())),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            return new JsonResult(tokenString);
        }
    }
}