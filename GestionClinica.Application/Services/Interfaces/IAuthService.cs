using GestionClinica.Application.Dtos;

namespace GestionClinica.Application.Services.Interfaces
{
	public interface IAuthService
	{
		Task<AuthResponseDto> RegisterAsync(RegisterUserRequestDto dto);
		Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);
		Task<AuthResponseDto> RefreshTokenAsync(string refreshToken);
		Task<UserProfileDto> GetCurrentUserAsync(Guid userId);
	}
}