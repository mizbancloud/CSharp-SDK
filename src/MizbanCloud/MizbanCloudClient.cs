using MizbanCloud.Modules;

namespace MizbanCloud;

/// <summary>
/// MizbanCloud SDK Client
/// Official SDK for interacting with MizbanCloud CDN and Cloud APIs.
/// </summary>
/// <example>
/// <code>
/// using MizbanCloud;
///
/// var client = new MizbanCloudClient(new MizbanCloudConfig
/// {
///     BaseUrl = "https://auth.mizbancloud.com"
/// });
///
/// // Set API token
/// client.SetToken("your-api-token");
///
/// // List domains
/// var domains = await client.Cdn.ListDomainsAsync();
///
/// // List servers
/// var servers = await client.Cloud.ListServersAsync();
/// </code>
/// </example>
public class MizbanCloudClient : IDisposable
{
    private readonly MizbanCloudHttpClient _httpClient;

    /// <summary>
    /// Authentication module - API token management, wallet
    /// </summary>
    public Auth Auth { get; }

    /// <summary>
    /// CDN module - domains, DNS, SSL, cache, security
    /// </summary>
    public Cdn Cdn { get; }

    /// <summary>
    /// Cloud module - servers, firewall, networks, volumes
    /// </summary>
    public Cloud Cloud { get; }

    /// <summary>
    /// Statics module - datacenters, OS list, catalog data
    /// </summary>
    public Statics Statics { get; }

    /// <summary>
    /// Create a new MizbanCloud SDK client
    /// </summary>
    /// <param name="config">Configuration options</param>
    public MizbanCloudClient(MizbanCloudConfig? config = null)
    {
        _httpClient = new MizbanCloudHttpClient(config);

        Auth = new Auth(_httpClient);
        Cdn = new Cdn(_httpClient);
        Cloud = new Cloud(_httpClient);
        Statics = new Statics(_httpClient);
    }

    /// <summary>
    /// Set API token for authentication
    /// All subsequent requests will include this token
    /// </summary>
    public void SetToken(string token)
    {
        _httpClient.SetToken(token);
    }

    /// <summary>
    /// Get current API token
    /// </summary>
    public string? GetToken()
    {
        return _httpClient.GetToken();
    }

    /// <summary>
    /// Set language for API responses
    /// </summary>
    public void SetLanguage(string language)
    {
        _httpClient.SetLanguage(language);
    }

    /// <summary>
    /// Get current language setting
    /// </summary>
    public string GetLanguage()
    {
        return _httpClient.GetLanguage();
    }

    /// <summary>
    /// Check if API token is set
    /// </summary>
    public bool IsAuthenticated()
    {
        return _httpClient.GetToken() != null;
    }

    /// <summary>
    /// Dispose the client and release resources
    /// </summary>
    public void Dispose()
    {
        _httpClient.Dispose();
        GC.SuppressFinalize(this);
    }
}
