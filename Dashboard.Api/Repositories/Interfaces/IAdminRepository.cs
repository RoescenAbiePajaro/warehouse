using Dashboard.Model;

namespace Dashboard.Api.Repositories.Interfaces
{
	public interface IAdminRepository
	{
		Task<bool> EmailExistsAsync(string Email);

		Task<Admin> GetByEmailAsync(string Email);

		Task AddAsync(Admin admin);

		Task SaveAsync();
	}
}