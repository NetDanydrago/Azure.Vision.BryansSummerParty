using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Azure.DocumentIntelligence;
using Azure.DocumentIntelligence.Options;

namespace Blazor.Client;
public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);
        builder.RootComponents.Add<App>("#app");
        builder.RootComponents.Add<HeadOutlet>("head::after");

        builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

        // Configurar Document Intelligence
        builder.Services.AddDocumentIntelligence(options => builder.Configuration.GetSection(DocumentIntelligenceOptions.SectionKey).Bind(options));

        await builder.Build().RunAsync();
    }
}
