using Dashboard.Model;

namespace Dashboard.Api.DTOs
{
	public class LoginDto
	{
		public required string Email { get; set; }
		public required string Password { get; set; }
	}
}