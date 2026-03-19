using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RealEstate.Dto.Auth;
using RealEstate.Models;

namespace RealEstate.Services.Auth
{
	public class AuthService : IAuthService
	{
		private readonly RealEstateContext _context;
		private readonly IConfiguration _config;

		public AuthService(RealEstateContext context, IConfiguration config)
		{
			_context = context;
			_config = config;
		}


		//----------------login--------------
		public async Task<string> Login(LoginDto loginDto)
		{
			var user = await _context.Users
				.FirstOrDefaultAsync(x => x.Email == loginDto.Email);

			if (user == null)
				return "User not found";

			if (user.Password != HashPassword(loginDto.Password))
				return "Invalid password";

			return GenerateJwtToken(user);
		}

		private string HashPassword(string password)
		{
			using (SHA256 sha = SHA256.Create())
			{
				var bytes = Encoding.UTF8.GetBytes(password);
				var hash = sha.ComputeHash(bytes);
				return Convert.ToBase64String(hash);
			}
		}


		//-------------------Register------------
		public async Task<string> Register(RegisterDto registerDto)
		{
			var existingUser = await _context.Users
	.FirstOrDefaultAsync(x => x.Email == registerDto.Email);

			if (existingUser != null)
				return "User already exists";

			var user = new UserModel
			{
				Name = registerDto.Name,
				Role = registerDto.Role,
				Email = registerDto.Email,
				Phone = registerDto.Phone,
				Password = HashPassword(registerDto.Password)
			};

			_context.Users.Add(user);
			await _context.SaveChangesAsync();

			return "User registered successfully";

		}

		
		//------------------Generate token-------------
		public string GenerateJwtToken(UserModel user)
		{
			var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
			var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

			var claims = new[] {
			new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
			new Claim(ClaimTypes.Email, user.Email),
			new Claim(ClaimTypes.Role, user.Role)
		};

			var token = new JwtSecurityToken(
				issuer: _config["Jwt:Issuer"],
				audience: _config["Jwt:Audience"],
				claims: claims,
				expires: DateTime.Now.AddHours(2),
				signingCredentials: credentials);

			return new JwtSecurityTokenHandler().WriteToken(token);
		}
	}
}
