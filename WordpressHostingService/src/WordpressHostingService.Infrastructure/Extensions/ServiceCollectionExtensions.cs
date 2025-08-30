using Microsoft.Extensions.DependencyInjection;

namespace WordpressHostingService.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            // Register infrastructure services here
            services.AddScoped<IContainerService, ContainerService>();
            services.AddScoped<IDatabaseService, DatabaseService>();
            services.AddScoped<IWordpressService, WordpressService>();

            return services;
        }
    }
}