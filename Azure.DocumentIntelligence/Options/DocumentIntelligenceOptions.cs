namespace Azure.DocumentIntelligence.Options;
public class DocumentIntelligenceOptions
{
    public const string SectionKey = nameof(DocumentIntelligenceOptions);
    public string DocumentEndPoint { get; set; }
    public string DocumentKey { get; set; }
}
