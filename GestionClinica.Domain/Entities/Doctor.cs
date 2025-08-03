using GestionClinica.Domain.Entities.Base;
using GestionClinica.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionClinica.Domain.Entities
{
	public class Doctor : BaseEntity
	{
		public Guid IdUsuario { get; set; }
		public Specialty Specialty { get; set; }
		public string FullName { get; set; }
		public string LicenseNumber { get; set; }
		public string City { get; set; }
		public string CityBio { get; set; }
		[ForeignKey("IdUsuario")]
		public User User { get; set; }
	}
}