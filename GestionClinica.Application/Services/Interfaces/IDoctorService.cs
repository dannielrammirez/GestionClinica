using GestionClinica.Application.Dtos;

namespace GestionClinica.Application.Services.Interfaces
{
	public interface IDoctorService
	{
		Task<List<DoctorProfileDto>> SearchAsync(DoctorSearchFilterDto filter);
		Task<DoctorProfileDto> GetByIdAsync(Guid id);
		Task<List<AppointmentDto>> GetDoctorScheduleAsync(Guid doctorId);
	}
}