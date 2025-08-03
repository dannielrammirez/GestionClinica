using GestionClinica.Domain.Entities;
using GestionClinica.Domain.Interfaces;
using GestionClinica.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionClinica.Infrastructure.Repositories
{
	public class AppointmentRepository : IAppointmentRepository
	{
		private readonly ApplicationDbContext _context;

		public AppointmentRepository(ApplicationDbContext context)
		{
			_context = context;
		}

		public async Task<Appointment?> GetByIdAsync(Guid id)
		{
			return await _context.Appointments
				.Include(a => a.Patient)
				.Include(a => a.Doctor)
				.FirstOrDefaultAsync(a => a.Id == id);
		}

		public async Task<List<Appointment>> GetByDoctorIdAsync(Guid doctorId)
		{
			return await _context.Appointments
				.Where(a => a.IdDoctor == doctorId)
				.ToListAsync();
		}

		public async Task<List<Appointment>> GetByPatientIdAsync(Guid patientId)
		{
			return await _context.Appointments
				.Where(a => a.IdPatient == patientId)
				.ToListAsync();
		}

		public async Task AddAsync(Appointment appointment)
		{
			await _context.Appointments.AddAsync(appointment);
		}

		public void Update(Appointment appointment)
		{
			_context.Appointments.Update(appointment);
		}

		public void Delete(Appointment appointment)
		{
			_context.Appointments.Remove(appointment);
		}
	}
}