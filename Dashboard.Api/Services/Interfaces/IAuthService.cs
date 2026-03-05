using Dashboard.Model;
using Dashboard.Api.DTOs;

namespace Dashboard.Api.Services.Interfaces
{
	public interface IAuthService
	{
		Task RegisterAsync(RegisterDto dto);

		Task<AuthResponseDto> LoginAsync(LoginDto dto);
	}
}