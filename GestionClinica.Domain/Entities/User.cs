using GestionClinica.Domain.Entities.Base;
using GestionClinica.Domain.Enums;
using GestionClinica.Domain.ValueObjects;

namespace GestionClinica.Domain.Entities
{
	public class User : BaseEntity
	{
		public string FullName { get; set; }
		public Email Email { get; set; }
		public string PasswordHash { get; set; }
		public UserRole Role { get; set; }
		public bool IsBlocked { get; set; }
		public DateTime LastLogin { get; set; }
	}
}