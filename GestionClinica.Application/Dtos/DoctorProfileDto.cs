namespace GestionClinica.Application.Dtos
{
	public class DoctorProfileDto
	{
		public Guid Id { get; set; }
		public string FullName { get; set; }
		public string Specialty { get; set; }
		public string City { get; set; }
		public string Bio { get; set; }
		public DateTime CreatedAt { get; set; }
	}
}