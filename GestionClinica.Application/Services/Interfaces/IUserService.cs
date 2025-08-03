using GestionClinica.Application.Dtos;

namespace GestionClinica.Application.Services.Interfaces
{
	public interface IUserService
	{
		Task<List<UserProfileDto>> GetAllAsync();
		Task<UserProfileDto> GetByIdAsync(Guid id);
		Task ToggleBlockAsync(Guid id);
	}
}