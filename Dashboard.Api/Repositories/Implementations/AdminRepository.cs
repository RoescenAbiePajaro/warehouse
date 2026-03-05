using Dashboard.Model;
using Dashboard.Api.Data;
using Microsoft.EntityFrameworkCore;
using Dashboard.Api.Repositories.Interfaces;

namespace Dashboard.Api.Repositories.Implementations
{
	public class AdminRepository : IAdminRepository
	{
		private readonly DashboardApiContext _context;

		public AdminRepository(DashboardApiContext context)
		{
			_context = context;
		}

		public async Task<bool> EmailExistsAsync(string email)
		{
			return await _context.Admins.AnyAsync(a => a.Email == email);
		}

		public async Task<Admin?> GetByEmailAsync(string email)
		{
			return await _context.Admins
				.FirstOrDefaultAsync(a => a.Email == email);
		}

		public async Task AddAsync(Admin admin)
		{
			await _context.Admins.AddAsync(admin);
		}

		public async Task SaveAsync()
		{
			await _context.SaveChangesAsync();
		}
	}
}