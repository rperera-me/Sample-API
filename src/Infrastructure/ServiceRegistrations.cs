using Application.Interfaces;
using Application.QueryHandlers;
using Domain.Repositories;
using Infrastructure.ExternalServices;
using Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Infrastructure
{
    public static class ServiceRegistrations
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            services.AddScoped<ICityTemperatureRepository, CityTemperatureRepository>();
            services.AddScoped<ICityTemperatureQueryHandler, CityTemperatureQueryHandler>();

            services.Configure<OpenWeatherExternalApiMapOptions>(config.GetSection("OpenWeatherMap"));

            services.AddHttpClient<ICityTemperatureExternalApiClient, OpenWeatherExternalApiMapClient>((provider, client) =>
            {
                var opts = provider.GetRequiredService<IOptions<OpenWeatherExternalApiMapOptions>>().Value;
                client.BaseAddress = new Uri(opts.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(10);
            });

            return services;
        }
    }
}
