using Azure.AI.DocumentIntelligence;
using Azure.DocumentIntelligence.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Azure.DocumentIntelligence.IntegrationTest;

public class DocumentIntelligenceTest
{
    private IServiceProvider CreateServiceProvider()
    {
        var Services = new ServiceCollection();
        Services.AddDocumentIntelligence(options =>
        {
            options.DocumentEndPoint = "";
            options.DocumentKey = "";
        });
        return Services.BuildServiceProvider();
    }


    [Fact]
    public async Task DocumentIntelligence_PrebuildReadModel_GetAnalyzeResult()
    {
        // Arrange
        var TestDocumentUri = "";
        IServiceProvider ServiceProvider = CreateServiceProvider();
        DocumentService DocumentService = ServiceProvider.GetRequiredService<DocumentService>();
       AnalyzeResult Result = await DocumentService.AnalyzeDocumenIntelligence("prebuilt-read", TestDocumentUri);
        // Assert
        Assert.NotNull(Result);

    }

    [Fact]
    public async Task DocumentIntelligence_PrebuildLayoutModel_GetAnalyzeResult()
    {
        // Arrange
        var TestDocumentUri = "";
        IServiceProvider ServiceProvider = CreateServiceProvider();
        DocumentService DocumentService = ServiceProvider.GetRequiredService<DocumentService>();
        AnalyzeResult Result = await DocumentService.AnalyzeDocumenIntelligence("prebuilt-layout", TestDocumentUri);
        // Assert
        Assert.NotNull(Result);
    }
}
