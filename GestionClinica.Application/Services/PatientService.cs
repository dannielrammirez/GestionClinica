using GestionClinica.Application.Dtos;
using GestionClinica.Application.Services.Interfaces;
using GestionClinica.Domain.Exceptions;
using GestionClinica.Domain.Interfaces;

namespace GestionClinica.Application.Services
{
	public class PatientService : IPatientService
	{
		private readonly IUnitOfWork _unitOfWork;

		public PatientService(IUnitOfWork unitOfWork)
		{
			_unitOfWork = unitOfWork;
		}

		public async Task<PatientProfileDto> GetProfileAsync(Guid userId)
		{
			var patient = await _unitOfWork.Patients.GetByUserIdAsync(userId)
						  ?? throw new DomainException("Paciente no encontrado");

			return new PatientProfileDto
			{
				Id = patient.Id,
				FullName = patient.User.FullName,
				Email = patient.User.Email.Value,
				Identification = patient.Identification,
				City = patient.City,
				Bio = patient.Bio,
				BirthDate = patient.BirthDate
			};
		}

		public async Task UpdateProfileAsync(Guid userId, UpdatePatientRequestDto dto)
		{
			var patient = await _unitOfWork.Patients.GetByUserIdAsync(userId)
						  ?? throw new DomainException("Paciente no encontrado");

			patient.City = dto.City;
			patient.Bio = dto.Bio;

			_unitOfWork.Patients.Update(patient);
			await _unitOfWork.CommitAsync();
		}
	}

}