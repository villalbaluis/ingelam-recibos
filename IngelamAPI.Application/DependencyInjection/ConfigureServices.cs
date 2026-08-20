using IngelamAPI.Application.Interfaces;
using IngelamAPI.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace IngelamAPI.Application.DependencyInjection;

public static class ConfigureServices
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IReciboService, ReciboService>();
        services.AddScoped<IMuestreoService, MuestreoService>();
        services.AddScoped<ILoteInspeccionService, LoteInspeccionService>();

        return services;
    }
}