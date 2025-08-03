using GestionClinica.Domain.Entities;
using GestionClinica.Domain.Interfaces;
using GestionClinica.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionClinica.Infrastructure.Repositories
{
	public class UserRepository : IUserRepository
	{
		private readonly ApplicationDbContext _context;

		public UserRepository(ApplicationDbContext context)
		{
			_context = context;
		}

		public async Task<User?> GetByIdAsync(Guid id)
		{
			return await _context.Users
				.AsNoTracking()
				.FirstOrDefaultAsync(u => u.Id == id);
		}

		public async Task<User?> GetByEmailAsync(string email)
		{
			return await _context.Users
				.AsNoTracking()
				.FirstOrDefaultAsync(u => u.Email.Value == email);
		}

		public async Task<List<User>> GetAllAsync()
		{
			return await _context.Users
				.AsNoTracking()
				.ToListAsync();
		}

		public async Task AddAsync(User user)
		{
			await _context.Users.AddAsync(user);
		}

		public void Update(User user)
		{
			_context.Users.Update(user);
		}

		public void Delete(User user)
		{
			_context.Users.Remove(user);
		}
	}
}