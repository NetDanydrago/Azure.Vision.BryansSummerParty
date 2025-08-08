using Azure.DocumentIntelligence.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Azure.DocumentIntelligence;
public static class DependencyContainer
{
    public static IServiceCollection AddDocumentIntelligence(this IServiceCollection services, Action<DocumentIntelligenceOptions> configureDocumentIntelligenceOptions)
    {
        // Register the DocumentReadService as an implementation of IDocumentReadService
        services.AddScoped<DocumentService>();
        services.Configure(configureDocumentIntelligenceOptions);
        return services;
    }
}
