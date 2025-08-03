namespace GestionClinica.Application.Dtos
{
	public class PatientProfileDto
	{
		public Guid Id { get; set; }
		public string FullName { get; set; }
		public string Email { get; set; }
		public string Identification { get; set; }
		public string City { get; set; }
		public string Bio { get; set; }
		public DateTime BirthDate { get; set; }
	}
}