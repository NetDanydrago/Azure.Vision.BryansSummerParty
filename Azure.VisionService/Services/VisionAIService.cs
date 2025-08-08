namespace Azure.VisionServices.Services
{
    public class VisionAIService 
    {
        private readonly ImageAnalysisClient Client;
        public VisionAIService(IOptions<VisionServicesOptions> options)
        {
            if (options.Value.VisionKey == null || options.Value.VisionEndPoint == null)
            {
                throw new ArgumentNullException("VisionKey or VisionEndPoint is not configured properly.");
            }
            Client =  new ImageAnalysisClient(new Uri(options.Value.VisionEndPoint), new AzureKeyCredential(options.Value.VisionKey));
        }

        public async Task<ImageAnalysisResult> ImageAnalysisAsync(Uri imageUrl,VisualFeatures features,ImageAnalysisOptions imageAnalysisOptions)
        {
            ImageAnalysisResult Result = default;
            try
            {
                Result = await Client.AnalyzeAsync(imageUrl, features, imageAnalysisOptions);
            }
            catch (RequestFailedException e)
            {
                throw new Exception("Error analyzing image", e);
            }
            return Result;
        }
    }
}
