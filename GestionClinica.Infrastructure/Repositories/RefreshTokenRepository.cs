using GestionClinica.Domain.Entities.Auth;
using GestionClinica.Domain.Interfaces;
using GestionClinica.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionClinica.Infrastructure.Repositories
{
	public class RefreshTokenRepository : IRefreshTokenRepository
	{
		private readonly ApplicationDbContext _context;

		public RefreshTokenRepository(ApplicationDbContext context)
		{
			_context = context;
		}

		public async Task<RefreshToken?> GetByTokenAsync(string token)
		{
			return await _context.RefreshTokens
				.AsNoTracking()
				.FirstOrDefaultAsync(r => r.Token == token);
		}

		public async Task AddAsync(RefreshToken refreshToken)
		{
			await _context.RefreshTokens.AddAsync(refreshToken);
		}

		public void Revoke(RefreshToken refreshToken)
		{
			refreshToken.Revoke();
			_context.RefreshTokens.Update(refreshToken);
		}
	}
}