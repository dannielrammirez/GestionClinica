namespace GestionClinica.Application.Dtos
{
	public class DoctorDto
	{
		public Guid Id { get; set; }
		public string FullName { get; set; }
		public string Specialty { get; set; }
		public DateTime CreatedAt { get; set; }
	}
}