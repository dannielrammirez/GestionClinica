using GestionClinica.Domain.Entities.Base;
using GestionClinica.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionClinica.Domain.Entities
{
	public class Patient : BaseEntity
	{
		public Guid IdUsuario { get; set; }
		public string Identification { get; set; }
		public Email Email { get; set; }
		public string City { get; set; }
		public string Bio { get; set; }
		public DateTime BirthDate { get; set; }
		[ForeignKey("IdUsuario")]
		public User User { get; set; }
	}
}