using GestionClinica.Domain.Entities.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionClinica.Infrastructure.Configurations
{
	public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
	{
		public void Configure(EntityTypeBuilder<RefreshToken> builder)
		{
			builder.ToTable("RefreshTokens");

			builder.Property(r => r.Token)
				.IsRequired()
				.HasMaxLength(512);

			builder.Property(r => r.ReplacedByToken)
				.HasMaxLength(512);

			builder.Property(r => r.Expires)
				.IsRequired();

			builder.Property(r => r.IsRevoked)
				.IsRequired();

			builder.HasOne(r => r.User)
				.WithMany() // o WithMany(u => u.RefreshTokens) si agregas esa colección
				.HasForeignKey(r => r.IdUser)
				.OnDelete(DeleteBehavior.Cascade);
		}
	}
}