namespace Azure.DocumentIntelligence.Services;
public class DocumentService
{
    private readonly DocumentIntelligenceClient Client;


    public DocumentService(IOptions<DocumentIntelligenceOptions> options)
    {
        if (options.Value.DocumentKey == null || options.Value.DocumentEndPoint == null)
        {
            throw new ArgumentNullException("DocumentKey or DocumentEndPoint is not configured properly.");
        }
        Client = new DocumentIntelligenceClient(new Uri(options.Value.DocumentEndPoint), new AzureKeyCredential(options.Value.DocumentKey));
    }


    public async Task<AnalyzeResult> AnalyzeDocumenIntelligence(string modelId, string url)
    {
        Operation<AnalyzeResult> Operation = await Client.AnalyzeDocumentAsync(WaitUntil.Completed, modelId, new Uri(url));
        return Operation.Value;
    }

    public async Task<AnalyzeResult> AnalyzeDocumenIntelligence(string modelId, BinaryData data)
    {
        Operation<AnalyzeResult> Operation = await Client.AnalyzeDocumentAsync(WaitUntil.Completed, modelId, data);
        return Operation.Value;
    }

    public async Task<AnalyzeResult> AnalyzeDocumenIntelligenceKeyValuePairs(string modelId, BinaryData data)
    {
        AnalyzeDocumentOptions Options = new AnalyzeDocumentOptions(modelId, data);
        Options.Features.Add(new DocumentAnalysisFeature("keyValuePairs"));
        Operation<AnalyzeResult> Operation = await Client.AnalyzeDocumentAsync(WaitUntil.Completed, Options);
        return Operation.Value;
    }

    public async Task<AnalyzeResult> AnalyzeDocumenIntelligenceQueryFields(BinaryData data, string modelId, List<string> fields)
    {
        AnalyzeDocumentOptions options = new AnalyzeDocumentOptions(modelId, data);
        options.Features.Add(new DocumentAnalysisFeature("queryFields"));
        foreach (var field in fields)
        {
            options.QueryFields.Add(field);
        }
        Operation<AnalyzeResult> Operation = await Client.AnalyzeDocumentAsync(WaitUntil.Completed, options);
        return Operation.Value;
    }

}
