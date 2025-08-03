using GestionClinica.Domain.Enums;
using GestionClinica.Domain.ValueObjects;

namespace GestionClinica.Application.Dtos
{
	public class RegisterUserRequestDto
	{
		public string FullName { get; set; }
		public Email Email { get; set; }
		public string Password { get; set; }
		public UserRole Role { get; set; }
	}
}