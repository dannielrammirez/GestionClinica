using GestionClinica.Domain.Entities.Base;
using GestionClinica.Domain.Enums;
using GestionClinica.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionClinica.Domain.Entities
{
	public class AppointmentNotification : BaseEntity
	{
		public Guid IdAppointment { get; set; }
		public NotificationType Type { get; set; }
		public Email EmailTo { get; set; }
		public DateTime TriggeredAt { get; set; }

		[ForeignKey("IdAppointment")]
		public Appointment Appointment { get; set; }
	}
}