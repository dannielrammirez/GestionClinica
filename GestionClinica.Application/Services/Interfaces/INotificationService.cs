using GestionClinica.Application.Dtos;

namespace GestionClinica.Application.Services.Interfaces
{
	public interface INotificationService
	{
		Task SendAppointmentNotificationAsync(AppointmentNotificationDto dto);
	}
}