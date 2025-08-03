using GestionClinica.Domain.Interfaces;
using GestionClinica.Infrastructure.Data;
using GestionClinica.Infrastructure.Repositories;
using GestionClinica.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GestionClinica.Infrastructure.Extensions
{
	public static class ServiceCollectionExtensions
	{
		public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
		{
			// Registrar el DbContext con SQL Server (ajustar si usas otro motor)
			services.AddDbContext<ApplicationDbContext>(options =>
				options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

			// Repositorios
			services.AddScoped<IUserRepository, UserRepository>();
			services.AddScoped<IDoctorRepository, DoctorRepository>();
			services.AddScoped<IPatientRepository, PatientRepository>();
			services.AddScoped<IAppointmentRepository, AppointmentRepository>();
			services.AddScoped<ITokenGenerator, JwtTokenGenerator>();
			services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

			// Unit of Work
			services.AddScoped<IUnitOfWork, UnitOfWork>();
			return services;
		}
	}
}