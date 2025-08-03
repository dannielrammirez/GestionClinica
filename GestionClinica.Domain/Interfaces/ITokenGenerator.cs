using GestionClinica.Domain.Entities;
using GestionClinica.Domain.Entities.Auth;
using System.Security.Claims;

namespace GestionClinica.Domain.Interfaces
{
	public interface ITokenGenerator
	{
		string GenerateAccessToken(User user);
		RefreshToken GenerateRefreshToken(Guid userId);
		ClaimsPrincipal? ValidateToken(string token);
	}
}