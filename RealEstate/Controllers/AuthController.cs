using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NuGet.Common;
using RealEstate.Dto.Auth;
using RealEstate.Services.Auth;

namespace RealEstate.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AuthController : ControllerBase
	{
		private readonly IAuthService _authService;

		public AuthController(IAuthService authService)
		{
			_authService = authService;
		}

		[HttpPost("register")]
		public async Task<IActionResult> Register(RegisterDto registerDto)
		{
			var result = await _authService.Register(registerDto);

			if (result == "User already exists")
			{
				return BadRequest(result);
			}

			return Ok(result);
		}

		[HttpPost("login")]
		public async Task<IActionResult> Login(LoginDto loginDto)
		{
			var token = await _authService.Login(loginDto);

			if (token == null)
			{
				return Unauthorized("Invalid email or password.");
			}

			return Ok(new { Token = token });
		}
	}
}
