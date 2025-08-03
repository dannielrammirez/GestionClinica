using GestionClinica.Domain.Entities.Auth;

namespace GestionClinica.Domain.Interfaces
{
	public interface IRefreshTokenRepository
	{
		Task<RefreshToken?> GetByTokenAsync(string token);
		Task AddAsync(RefreshToken token);
		void Revoke(RefreshToken token);
	}
}