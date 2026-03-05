using Dashboard.Model;

namespace Dashboard.Api.Services.Interfaces
{
	public interface ITokenService
	{
		Task<string> GenerateTokenAsync(Admin admin);
	}
}