using GestionClinica.Application.Dtos;
using GestionClinica.Application.Services.Interfaces;
using GestionClinica.Domain.Entities;
using GestionClinica.Domain.Entities.Auth;
using GestionClinica.Domain.Exceptions;
using GestionClinica.Domain.Interfaces;

namespace GestionClinica.Application.Services
{
	public class AuthService : IAuthService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly ITokenGenerator _tokenGenerator;

		public AuthService(IUnitOfWork unitOfWork, ITokenGenerator tokenGenerator)
		{
			_unitOfWork = unitOfWork;
			_tokenGenerator = tokenGenerator;
		}

		public async Task<AuthResponseDto> RegisterAsync(RegisterUserRequestDto dto)
		{
			if (await _unitOfWork.Users.GetByEmailAsync(dto.Email.ToString()) != null)
				throw new DomainException("Email ya registrado");

			var user = new User(){
				FullName = dto.FullName,
				Email = dto.Email,
				PasswordHash = dto.Password,
				Role = dto.Role
			};
			await _unitOfWork.Users.AddAsync(user);

			var refreshToken = _tokenGenerator.GenerateRefreshToken(user.Id);
			await _unitOfWork.RefreshTokens.AddAsync(refreshToken);

			await _unitOfWork.CommitAsync();

			return GenerateAuthResponse(user, refreshToken);
		}

		public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
		{
			var user = await _unitOfWork.Users.GetByEmailAsync(dto.Email)
					   ?? throw new DomainException("Credenciales inválidas");

			var refreshToken = _tokenGenerator.GenerateRefreshToken(user.Id);
			await _unitOfWork.RefreshTokens.AddAsync(refreshToken);
			await _unitOfWork.CommitAsync();

			return GenerateAuthResponse(user, refreshToken);
		}

		public async Task<AuthResponseDto> RefreshTokenAsync(string token)
		{
			var refresh = await _unitOfWork.RefreshTokens.GetByTokenAsync(token)
						  ?? throw new DomainException("Token inválido");

			if (!refresh.IsActive)
				throw new DomainException("Token expirado o revocado");

			refresh.Revoke();
			_unitOfWork.RefreshTokens.Revoke(refresh);

			var user = await _unitOfWork.Users.GetByIdAsync(refresh.IdUser)
					   ?? throw new DomainException("Usuario no encontrado");

			var newToken = _tokenGenerator.GenerateRefreshToken(user.Id);
			await _unitOfWork.RefreshTokens.AddAsync(newToken);

			await _unitOfWork.CommitAsync();

			return GenerateAuthResponse(user, newToken);
		}

		public async Task<UserProfileDto> GetCurrentUserAsync(Guid userId)
		{
			var user = await _unitOfWork.Users.GetByIdAsync(userId)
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

		private AuthResponseDto GenerateAuthResponse(User user, RefreshToken refreshToken) =>
			new()
			{
				AccessToken = _tokenGenerator.GenerateAccessToken(user),
				RefreshToken = refreshToken.Token,
				ExpiresAt = refreshToken.Expires
			};
	}
}