using GestionClinica.Application.Dtos;
using GestionClinica.Application.Services.Interfaces;
using GestionClinica.Domain.Entities;
using GestionClinica.Domain.Exceptions;
using GestionClinica.Domain.Interfaces;

namespace GestionClinica.Application.Services
{
	public class BookingService : IBookingService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly INotificationService? _notificationService;

		public BookingService(IUnitOfWork uow, INotificationService? notificationService = null)
		{
			_unitOfWork = uow;
			_notificationService = notificationService;
		}

		public async Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentRequestDto dto, Guid patientId)
		{
			var doctor = await _unitOfWork.Doctors.GetByIdAsync(dto.DoctorId)
						  ?? throw new DomainException("Doctor no encontrado");

			var appointment = new Appointment()
			{
				IdPatient = patientId,
				IdDoctor = dto.DoctorId,
				ScheduledAt = dto.ScheduledAt,
				Reason = dto.Reason
			};

			await _unitOfWork.Appointments.AddAsync(appointment);
			await _unitOfWork.CommitAsync();

			_notificationService?.SendAppointmentNotificationAsync(
				new AppointmentNotificationDto { AppointmentId = appointment.Id, /* ... */ });

			return new AppointmentDto
			{
				Id = appointment.Id,
				PatientId = appointment.IdPatient,
				DoctorId = appointment.IdDoctor,
				DoctorName = doctor.FullName,
				ScheduledAt = appointment.ScheduledAt,
				Reason = appointment.Reason,
				Status = appointment.Status.ToString()
			};
		}

		public async Task CancelAppointmentAsync(Guid appointmentId, Guid userId)
		{
			// Similar, con lógica de revocación o cancelación
			throw new NotImplementedException();
		}

		public async Task<AppointmentDto> GetAppointmentByIdAsync(Guid appointmentId) => throw new NotImplementedException();

		public async Task<List<AppointmentDto>> GetAppointmentsAsync(Guid userId, bool isDoctor) => throw new NotImplementedException();
	}
}