using GestionClinica.Application.Dtos;

namespace GestionClinica.Application.Services.Interfaces
{
	public interface IBookingService
	{
		Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentRequestDto dto, Guid patientId);
		Task CancelAppointmentAsync(Guid appointmentId, Guid userId);
		Task<AppointmentDto> GetAppointmentByIdAsync(Guid appointmentId);
		Task<List<AppointmentDto>> GetAppointmentsAsync(Guid userId, bool isDoctor);
	}
}