using GestionClinica.Domain.Entities;

namespace GestionClinica.Domain.Interfaces
{
	public interface IDoctorRepository
	{
		Task<Doctor?> GetByIdAsync(Guid id);
		Task<List<Doctor>> GetAllAsync();
		Task<List<Doctor>> SearchAsync(string? specialty, string? name);
		Task AddAsync(Doctor doctor);
		void Update(Doctor doctor);
	}
}