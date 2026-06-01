using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SchoolAPI.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace SchoolAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AuthController : ControllerBase
	{
		private readonly SchoolDbContext _context;
		private readonly IConfiguration _config;

		public AuthController(SchoolDbContext context, IConfiguration config)
		{
			_context = context; _config = config;
		}

		private string HashPassword(string password)
		{
			using var sha256 = SHA256.Create();
			var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
			return BitConverter.ToString(bytes).Replace("-", "").ToLower();
		}

		[HttpPost("register")]
		public async Task<IActionResult> Register([FromBody] UserDto dto)
		{
			if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
				return BadRequest("Email already exists.");

			var user = new User
			{
				Name = dto.Name,
				Dob = dto.Dob,
				Designation = dto.Designation,
				Email = dto.Email,
				PasswordHash = HashPassword(dto.Password)
			};
			_context.Users.Add(user);
			await _context.SaveChangesAsync();
			return Ok("Account created successfully.");
		}

		[HttpPost("login")]
		public async Task<IActionResult> Login([FromBody] LoginDto dto)
		{
			var user = await _context.Users.SingleOrDefaultAsync(u => u.Email == dto.Email);
			if (user == null || user.PasswordHash != HashPassword(dto.Password))
				return Unauthorized("Invalid credentials.");

			var key = Encoding.ASCII.GetBytes(_config["Jwt:Key"]);
			var tokenDescriptor = new SecurityTokenDescriptor
			{
				Subject = new ClaimsIdentity(new[] {
					new Claim(ClaimTypes.Name, user.Email),
					new Claim(ClaimTypes.Role, user.Designation)
				}),
				Expires = DateTime.UtcNow.AddHours(2),
				Issuer = _config["Jwt:Issuer"],
				Audience = _config["Jwt:Audience"],
				SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
			};
			var tokenHandler = new JwtSecurityTokenHandler();
			return Ok(new { Token = tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor)), Role = user.Designation });
		}
	}
}