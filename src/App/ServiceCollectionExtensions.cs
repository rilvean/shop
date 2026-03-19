using App.Services;
using Microsoft.Extensions.DependencyInjection;

namespace App;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddAppServices(this IServiceCollection services)
	{
		services.AddScoped<AuthorizationService>();
		services.AddScoped<DocumentService>();
		services.AddScoped<ProductService>();
		services.AddScoped<ShelfService>();

		return services;
	}
}