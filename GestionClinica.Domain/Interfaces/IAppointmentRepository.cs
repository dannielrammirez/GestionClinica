using GestionClinica.Domain.Entities;

namespace GestionClinica.Domain.Interfaces
{
	public interface IAppointmentRepository
	{
		Task<Appointment?> GetByIdAsync(Guid id);
		Task<List<Appointment>> GetByDoctorIdAsync(Guid doctorId);
		Task<List<Appointment>> GetByPatientIdAsync(Guid patientId);
		Task AddAsync(Appointment appointment);
		void Update(Appointment appointment);
		void Delete(Appointment appointment);
	}
}