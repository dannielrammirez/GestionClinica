namespace GestionClinica.Application.Dtos
{
	public class DoctorSearchFilterDto
	{
		public string? Specialty { get; set; }
		public string? FullName { get; set; }
		public string? City { get; set; }
		public DateTime? AvailableOn { get; set; }
	}
}