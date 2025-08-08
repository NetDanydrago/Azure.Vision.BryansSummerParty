using Azure.AI.Vision.ImageAnalysis;
using Azure.VisionServices;
using Azure.VisionServices.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Azure.VisionService.UnitTest
{
    public class VisionAIServiceTests
    {

        private IServiceProvider CreateServiceProvider()
        {
            var Services = new ServiceCollection();
            Services.AddVisionServices(Options =>
            {
                Options.VisionEndPoint = "";
                Options.VisionKey = "";
            });
            return Services.BuildServiceProvider();
        }


        [Fact]
        public async Task ImageAnalysisIntegration_ReturnsTagsCaptionAndObjects_ForValidImageUri()
        {
            // Arrange
            var TestImageUri = new Uri("https://sectur.puebla.gob.mx/media/k2/items/cache/e7a6f6b910c37abcb54adf404e3a392a_L.jpg");
            IServiceProvider ServiceProvider = CreateServiceProvider();
            VisionAIService VisionService = ServiceProvider.GetRequiredService<VisionAIService>();
            var ImagesOptions = new ImageAnalysisOptions()
            {
                Language = "en",
                GenderNeutralCaption = false,
            };
            VisualFeatures Features = VisualFeatures.Tags | VisualFeatures.Caption | VisualFeatures.Objects;
            // Act

            ImageAnalysisResult ImageDetect = await VisionService.ImageAnalysisAsync(TestImageUri,Features, ImagesOptions);

            // Assert
            Assert.NotNull(ImageDetect.Tags);
            Assert.NotNull(ImageDetect.Caption);
            Assert.NotNull(ImageDetect.Objects);
        }

        [Fact]
        public async Task ImageAnalysisIntegration_ReturnsOpticalCharacterRecognition_ForValidImageUri()
        {
            // Arrange
            var TestImageUri = new Uri("");
            IServiceProvider ServiceProvider = CreateServiceProvider();
            VisionAIService VisionService = ServiceProvider.GetRequiredService<VisionAIService>();
            VisualFeatures Features = VisualFeatures.Read;
            var ImagesOptions = new ImageAnalysisOptions()
            {
                Language = "en",
                GenderNeutralCaption = false,
            };
            // Act
            ImageAnalysisResult ImageDetect = await VisionService.ImageAnalysisAsync(TestImageUri, Features, ImagesOptions);
            // Assert
            Assert.NotNull(ImageDetect.Read);

        }

    }
}