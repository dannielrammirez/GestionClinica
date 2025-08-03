using GestionClinica.Domain.Entities.Base;
using GestionClinica.Domain.Enums;

namespace GestionClinica.Domain.Entities
{
	public class Appointment : BaseEntity
	{
		public Guid IdDoctor { get; set; }
		public Guid IdPatient { get; set; }
		public DateTime ScheduledAt { get; set; }
		public AppointmentStatus Status { get; set; }
		public string Reason { get; set; }
		public Doctor Doctor { get; set; }
		public Patient Patient { get; set; }
	}
}