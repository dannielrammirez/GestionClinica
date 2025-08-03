using GestionClinica.Domain.Entities;
using GestionClinica.Domain.Entities.Auth;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GestionClinica.Infrastructure.Data
{
	public class ApplicationDbContext : DbContext
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
		{

		}

		public DbSet<User> Users => Set<User>();
		public DbSet<Doctor> Doctors => Set<Doctor>();
		public DbSet<Patient> Patients => Set<Patient>();
		public DbSet<Appointment> Appointments => Set<Appointment>();
		public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

			base.OnModelCreating(modelBuilder);
		}
	}
}