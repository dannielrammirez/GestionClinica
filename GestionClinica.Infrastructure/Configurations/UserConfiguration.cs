using GestionClinica.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionClinica.Infrastructure.Configurations
{
	public class UserConfiguration : IEntityTypeConfiguration<User>
	{
		public void Configure(EntityTypeBuilder<User> builder)
		{
			builder.ToTable("Users");

			builder.Property(u => u.FullName)
				.IsRequired()
				.HasMaxLength(100);

			builder.OwnsOne(u => u.Email, email =>
			{
				email.Property(e => e.Value)
					.HasColumnName("Email")
					.IsRequired()
					.HasMaxLength(255);
			});

			builder.Property(u => u.PasswordHash)
				.IsRequired()
				.HasMaxLength(255);

			builder.Property(u => u.Role)
				.IsRequired()
				.HasConversion<string>();

			builder.Property(u => u.IsBlocked)
				.IsRequired();
		}
	}
}