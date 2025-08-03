using GestionClinica.Application.Dtos;
using GestionClinica.Application.Services.Interfaces;
using GestionClinica.Domain.Exceptions;
using GestionClinica.Domain.Interfaces;

namespace GestionClinica.Application.Services
{
	public class DoctorService : IDoctorService
	{
		private readonly IUnitOfWork _unitOfWork;

		public DoctorService(IUnitOfWork unitOfWork)
		{
			_unitOfWork = unitOfWork;
		}

		public async Task<DoctorProfileDto> GetByIdAsync(Guid id)
		{
			var doctor = await _unitOfWork.Doctors.GetByIdAsync(id)
						  ?? throw new DomainException("Doctor no encontrado");

			return new DoctorProfileDto
			{
				Id = doctor.Id,
				FullName = doctor.FullName,
				Specialty = doctor.Specialty.Value,
				CreatedAt = doctor.CreatedAt
			};
		}

		public async Task<List<DoctorProfileDto>> SearchAsync(DoctorSearchFilterDto filter)
		{
			var doctors = await _unitOfWork.Doctors.SearchAsync(filter.Specialty, filter.FullName);

			return doctors.Select(d => new DoctorProfileDto
			{
				Id = d.Id,
				FullName = d.FullName,
				Specialty = d.Specialty.Value,
				CreatedAt = d.CreatedAt
			}).ToList();
		}

		public async Task<List<AppointmentDto>> GetDoctorScheduleAsync(Guid doctorId)
		{
			var appointments = await _unitOfWork.Appointments.GetByDoctorIdAsync(doctorId);

			return appointments.Select(a => new AppointmentDto
			{
				Id = a.Id,
				DoctorId = a.IdDoctor,
				PatientId = a.IdPatient,
				ScheduledAt = a.ScheduledAt,
				Reason = a.Reason,
				Status = a.Status.ToString()
			}).ToList();
		}
	}
}