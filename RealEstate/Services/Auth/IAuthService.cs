using RealEstate.Dto.Auth;
using RealEstate.Models;

namespace RealEstate.Services.Auth
{
	public interface IAuthService
	{
		Task<string> Register(RegisterDto registerDto);
		Task<string> Login(LoginDto loginDto);
		string GenerateJwtToken(UserModel user);
	}
}
