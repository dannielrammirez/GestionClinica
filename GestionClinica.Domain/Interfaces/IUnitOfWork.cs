namespace GestionClinica.Domain.Interfaces
{
	public interface IUnitOfWork : IDisposable
	{
		IUserRepository Users { get; }
		IDoctorRepository Doctors { get; }
		IPatientRepository Patients { get; }
		IAppointmentRepository Appointments { get; }
		IRefreshTokenRepository RefreshTokens { get; }

		Task<int> CommitAsync(CancellationToken cancellationToken = default);
	}
}