namespace MizbanCloud;

/// <summary>
/// Configuration options for MizbanCloud SDK
/// </summary>
public class MizbanCloudConfig
{
    /// <summary>
    /// API base URL (default: https://auth.mizbancloud.com)
    /// </summary>
    public string BaseUrl { get; set; } = "https://auth.mizbancloud.com";

    /// <summary>
    /// Request timeout in seconds (default: 30)
    /// </summary>
    public int Timeout { get; set; } = 30;

    /// <summary>
    /// Response language: "en" or "fa" (default: "en")
    /// </summary>
    public string Language { get; set; } = "en";

    /// <summary>
    /// Additional headers to include in all requests
    /// </summary>
    public Dictionary<string, string>? Headers { get; set; }
}
