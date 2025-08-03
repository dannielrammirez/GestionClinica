using GestionClinica.Application.Dtos;
using GestionClinica.Application.Services.Interfaces;

namespace GestionClinica.Application.Services
{
	public class NotificationService : INotificationService
	{
		public Task SendAppointmentNotificationAsync(AppointmentNotificationDto dto)
		{
			Console.WriteLine($"Notificando cita {dto.AppointmentId} a los usuarios...");
			return Task.CompletedTask;
		}
	}
}