using Azure.VisionServices.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Azure.VisionServices;

public static class DependencyContainer
{
    public static IServiceCollection AddVisionServices(this IServiceCollection services, Action<VisionServicesOptions> configureVisionServiceOptions)
    {
        // Register the VisionService as an implementation of IVisionService
        services.AddScoped<VisionAIService>();
        services.Configure(configureVisionServiceOptions);
        return services;
    }
}
