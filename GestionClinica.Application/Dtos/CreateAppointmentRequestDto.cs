namespace GestionClinica.Application.Dtos
{
	public class CreateAppointmentRequestDto
	{
		public Guid DoctorId { get; set; }
		public DateTime ScheduledAt { get; set; }
		public string Reason { get; set; }
	}
}