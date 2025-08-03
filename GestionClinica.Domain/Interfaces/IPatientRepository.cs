using GestionClinica.Domain.Entities;

namespace GestionClinica.Domain.Interfaces
{
	public interface IPatientRepository
	{
		Task<Patient?> GetByIdAsync(Guid id);
		Task<Patient?> GetByUserIdAsync(Guid userId);
		Task<List<Patient>> GetAllAsync();
		Task AddAsync(Patient patient);
		void Update(Patient patient);
	}
}