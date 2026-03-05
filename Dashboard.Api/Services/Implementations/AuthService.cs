using Dashboard.Model;
using Dashboard.Api.Data;
using Dashboard.Api.DTOs;
using Dashboard.Api.Services.Interfaces;
using Dashboard.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dashboard.Api.Services.Implementations
{
	public class AuthService : IAuthService
	{
		private readonly IAdminRepository _adminRepository;
		private readonly ITokenService _tokenService;

		public AuthService (
			IAdminRepository adminRepository,
			ITokenService tokenService)
		{
			_adminRepository = adminRepository;
			_tokenService = tokenService;
		}

		// REGISTER
		public async Task RegisterAsync(RegisterDto dto)
		{
			bool emailExists = await _adminRepository.EmailExistsAsync(dto.Email);

			if (emailExists) 
				throw new Exception("Email already exists");

			var admin = new Admin
			{
				Username = dto.Username,
				Firstname = dto.Firstname,
				Lastname = dto.Lastname,
				Email = dto.Email,
				PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
				CreatedAt = DateTime.UtcNow
			};

			await _adminRepository.AddAsync(admin);
			await _adminRepository.SaveAsync();
		}

		// LOGIN
		public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
		{
			var admin = await _adminRepository.GetByEmailAsync(dto.Email);

			if (admin == null)
				throw new Exception("Invalid Credentials");

			bool valid = BCrypt.Net.BCrypt.Verify(
				dto.Password,
				admin.PasswordHash
			);

			if (!valid)
				throw new Exception("Invalid Credentials");

			var token = await _tokenService.GenerateTokenAsync(admin);

			return new AuthResponseDto
			{
				Token = token,
				Id = admin.Id,
				Username = admin.Username,
				Email = admin.Email
			};
		}
	}

}