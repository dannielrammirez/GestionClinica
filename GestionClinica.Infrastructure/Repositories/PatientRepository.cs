using GestionClinica.Domain.Entities;
using GestionClinica.Domain.Interfaces;
using GestionClinica.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionClinica.Infrastructure.Repositories
{
	public class PatientRepository : IPatientRepository
	{
		private readonly ApplicationDbContext _context;

		public PatientRepository(ApplicationDbContext context)
		{
			_context = context;
		}

		public async Task<Patient?> GetByIdAsync(Guid id)
		{
			return await _context.Patients
				.Include(p => p.User)
				.FirstOrDefaultAsync(p => p.Id == id);
		}

		public async Task<Patient?> GetByUserIdAsync(Guid userId)
		{
			return await _context.Patients
				.Include(p => p.User)
				.FirstOrDefaultAsync(p => p.IdUsuario == userId);
		}

		public async Task<List<Patient>> GetAllAsync()
		{
			return await _context.Patients.Include(p => p.User).ToListAsync();
		}

		public async Task AddAsync(Patient patient)
		{
			await _context.Patients.AddAsync(patient);
		}

		public void Update(Patient patient)
		{
			_context.Patients.Update(patient);
		}
	}
}