namespace GestionClinica.Application.Dtos
{
	public class AppointmentNotificationDto
	{
		public Guid AppointmentId { get; set; }
		public string ToEmail { get; set; }
		public string Subject { get; set; }
		public string Body { get; set; }
		public DateTime TriggeredAt { get; set; }
	}
}