using GestionClinica.Domain.Entities;
using GestionClinica.Domain.Interfaces;
using GestionClinica.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionClinica.Infrastructure.Repositories
{
	public class DoctorRepository : IDoctorRepository
	{
		private readonly ApplicationDbContext _context;

		public DoctorRepository(ApplicationDbContext context)
		{
			_context = context;
		}

		public async Task<Doctor?> GetByIdAsync(Guid id)
		{
			return await _context.Doctors.FindAsync(id);
		}

		public async Task<List<Doctor>> GetAllAsync()
		{
			return await _context.Doctors.ToListAsync();
		}

		public async Task<List<Doctor>> SearchAsync(string? specialty, string? name)
		{
			var query = _context.Doctors.AsQueryable();

			if (!string.IsNullOrEmpty(specialty))
				query = query.Where(d => d.Specialty.Value.Contains(specialty));

			if (!string.IsNullOrEmpty(name))
				query = query.Where(d => d.FullName.Contains(name));

			return await query.ToListAsync();
		}

		public async Task AddAsync(Doctor doctor)
		{
			await _context.Doctors.AddAsync(doctor);
		}

		public void Update(Doctor doctor)
		{
			_context.Doctors.Update(doctor);
		}
	}
}