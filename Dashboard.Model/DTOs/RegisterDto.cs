using Dashboard.Model;

namespace Dashboard.Api.DTOs
{
	public class RegisterDto
	{
		public required string Username { get; set; }
		public required string Lastname { get; set; }
		public required string Firstname { get; set; }
		public required string Email { get; set; }
		public required string Password { get; set; }
	}
}