using GestionClinica.Domain.Entities;

namespace GestionClinica.Domain.Interfaces
{
	public interface IUserRepository
	{
		Task<User?> GetByIdAsync(Guid id);
		Task<User?> GetByEmailAsync(string email);
		Task<List<User>> GetAllAsync();
		Task AddAsync(User user);
		void Update(User user);
		void Delete(User user);
	}
}