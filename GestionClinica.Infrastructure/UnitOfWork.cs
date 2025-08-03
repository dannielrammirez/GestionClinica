using GestionClinica.Domain.Interfaces;
using GestionClinica.Infrastructure.Data;

namespace GestionClinica.Infrastructure
{
	public class UnitOfWork : IUnitOfWork
	{
		private readonly ApplicationDbContext _context;

		public UnitOfWork(ApplicationDbContext context,
						  IUserRepository users,
						  IDoctorRepository doctors,
						  IPatientRepository patients,
						  IRefreshTokenRepository refreshTokens,
						  IAppointmentRepository appointments)
		{
			_context = context;
			Users = users;
			Doctors = doctors;
			RefreshTokens = refreshTokens;
			Patients = patients;
			Appointments = appointments;
		}

		public IUserRepository Users { get; }
		public IDoctorRepository Doctors { get; }
		public IPatientRepository Patients { get; }
		public IAppointmentRepository Appointments { get; }
		public IRefreshTokenRepository RefreshTokens { get; }

		public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
			=> await _context.SaveChangesAsync(cancellationToken);

		public void Dispose()
			=> _context.Dispose();
	}
}