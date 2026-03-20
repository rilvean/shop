using App.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
	{
		services.AddScoped<IUnitOfWork, UnitOfWork>();

		return services;
	}

	public static IServiceCollection DbConnect(this IServiceCollection services, string connectionString)
	{
		services.AddDbContext<AppDbContext>(builder =>
			builder.UseSqlServer(connectionString));

		return services;
	}
}