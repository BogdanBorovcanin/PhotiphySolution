namespace Photiphy.Infrastructure.Storage;

public sealed class S3StorageOptions
{
    public const string SectionName = "Storage";

    /// <summary>SeaweedFS S3 gateway endpoint, e.g. http://seaweedfs:8333.</summary>
    public string ServiceUrl { get; set; } = string.Empty;

    public string AccessKey { get; set; } = string.Empty;

    public string SecretKey { get; set; } = string.Empty;

    public string BucketName { get; set; } = string.Empty;

    /// <summary>Unused by SeaweedFS but required by the AWS SDK's signer.</summary>
    public string Region { get; set; } = "us-east-1";
}
