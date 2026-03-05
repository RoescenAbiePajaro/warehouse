using Dashboard.Model;

namespace Dashboard.Api.DTOs
{
	public class AuthResponseDto
	{
		public string Token { get; set; } = string.Empty;
		public int Id { get; set; }
		public string Email { get; set; } = string.Empty;
		public string Username { get; set; } = string.Empty;
	}
}