using Microsoft.AspNetCore.Mvc;
using MovieCollection.API.Data;
using MovieCollection.API.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace MovieCollection.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly MovieDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(MovieDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // 1. რეგისტრაცია
        [HttpPost("register")]
        public async Task<IActionResult> Register(User user)
        {
            // ვამოწმებთ, ხომ არ არის უკვე დაკავებული ეს სახელი
            var userExists = await _context.Users.AnyAsync(u => u.Username == user.Username);
            if (userExists)
                return BadRequest("მომხმარებელი ამ სახელით უკვე არსებობს!");

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "მომხმარებელი წარმატებით შეიქმნა!" });
        }

        // 2. ლოგინი
        [HttpPost("login")]
        public async Task<IActionResult> Login(User user)
        {
            // ვეძებთ მომხმარებელს ბაზაში სახელით და პაროლით
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == user.Username && u.Password == user.Password);

            if (existingUser == null)
                return Unauthorized("არასწორი მომხმარებელი ან პაროლი!");

            // თუ იუზერი მოიძებნა, ვუგენერირებთ ტოკენს
            var jwtSettings = _config.GetSection("Jwt");
            var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username)
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpireMinutes"])),
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256)
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new { token = tokenString });
        }
    }
}