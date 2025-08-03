using GestionClinica.Domain.Entities.Base;

namespace GestionClinica.Domain.Entities.Auth
{
	public class RefreshToken : BaseEntity
	{
		public Guid IdUser { get; private set; }
		public string Token { get; private set; }
		public string? ReplacedByToken { get; private set; }
		public bool IsRevoked { get; private set; }
		public DateTime Expires { get; private set; }

		public User User { get; private set; }

		private RefreshToken() { }

		public RefreshToken(Guid userId, string token, DateTime expires)
		{
			IdUser = userId;
			Token = token;
			Expires = expires;
			IsRevoked = false;
		}

		public void Revoke(string? replacedByToken = null)
		{
			IsRevoked = true;
			ReplacedByToken = replacedByToken;
		}

		public bool IsActive => !IsRevoked && DateTime.UtcNow <= Expires;
	}
}