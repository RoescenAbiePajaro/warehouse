using System.Text;
using Dashboard.Model;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Dashboard.Api.Services.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Dashboard.Api.Services.Implementations
{
	public class TokenService : ITokenService
	{
		private readonly IConfiguration _config;

		public TokenService(IConfiguration config)
		{
			_config = config;
		}

		public async Task<string> GenerateTokenAsync(Admin admin)
		{
			return await Task.Run(() =>
			{
				var claims = new[]
				{
					new Claim(ClaimTypes.NameIdentifier, admin.Id.ToString()),
					new Claim(ClaimTypes.Email, admin.Email),
					new Claim(ClaimTypes.Name, admin.Username)
				};

				var key = new SymmetricSecurityKey(
					Encoding.UTF8.GetBytes(_config["Jwt:Key"]!)
				);

				var creds = new SigningCredentials(
					key,
					SecurityAlgorithms.HmacSha256
				);

				var token = new JwtSecurityToken(
					issuer: _config["Jwt:Issuer"],
					audience: _config["Jwt:Audience"],
					claims: claims,
					expires: DateTime.UtcNow.AddHours(2),
					signingCredentials: creds
				);

				return new JwtSecurityTokenHandler().WriteToken(token);
			});
		}
	}
}