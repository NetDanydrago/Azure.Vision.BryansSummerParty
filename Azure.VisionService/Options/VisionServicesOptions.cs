namespace Azure.VisionServices.Options
{
    public class VisionServicesOptions
    {

        public const string SectionKey = nameof(VisionServicesOptions);
        public string VisionEndPoint { get; set; }
        public string VisionKey { get; set; }
    }
}
