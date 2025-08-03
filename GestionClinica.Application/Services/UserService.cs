using GestionClinica.Application.Dtos;
using GestionClinica.Application.Services.Interfaces;
using GestionClinica.Domain.Exceptions;
using GestionClinica.Domain.Interfaces;

namespace GestionClinica.Application.Services
{
	public class UserService : IUserService
	{
		private readonly IUnitOfWork _unitOfWork;

		public UserService(IUnitOfWork unitOfWork)
		{
			_unitOfWork = unitOfWork;
		}

		public async Task<List<UserProfileDto>> GetAllAsync()
		{
			var users = await _unitOfWork.Users.GetAllAsync();

			return users.Select(u => new UserProfileDto
			{
				Id = u.Id,
				FullName = u.FullName,
				Email = u.Email.Value,
				Role = u.Role.ToString(),
				IsBlocked = u.IsBlocked,
				CreatedAt = u.CreatedAt
			}).ToList();
		}

		public async Task<UserProfileDto> GetByIdAsync(Guid id)
		{
			var user = await _unitOfWork.Users.GetByIdAsync(id)
					   ?? throw new DomainException("Usuario no encontrado");

			return new UserProfileDto
			{
				Id = user.Id,
				FullName = user.FullName,
				Email = user.Email.Value,
				Role = user.Role.ToString(),
				IsBlocked = user.IsBlocked,
				CreatedAt = user.CreatedAt
			};
		}

		public async Task ToggleBlockAsync(Guid id)
		{
			var user = await _unitOfWork.Users.GetByIdAsync(id)
					   ?? throw new DomainException("Usuario no encontrado");

			user.IsBlocked = !user.IsBlocked;
			_unitOfWork.Users.Update(user);
			await _unitOfWork.CommitAsync();
		}
	}
}