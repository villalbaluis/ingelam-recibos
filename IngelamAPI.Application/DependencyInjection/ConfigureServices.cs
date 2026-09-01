using IngelamAPI.Application.Interfaces;
using IngelamAPI.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace IngelamAPI.Application.DependencyInjection;

public static class ConfigureServices
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IReceiptService, ReceiptService>();
        services.AddScoped<ISamplingService, SamplingService>();
        services.AddScoped<IInspectionLotService, InspectionLotService>();

        return services;
    }
}