namespace MizbanCloud.Modules;

/// <summary>
/// Statics Module
/// Catalog data: datacenters, operating systems, cache times, sliders.
/// </summary>
public class Statics
{
    private readonly MizbanCloudHttpClient _client;

    internal Statics(MizbanCloudHttpClient client)
    {
        _client = client;
    }

    /// <summary>
    /// List all available datacenters
    /// Returns datacenter options for server creation
    /// </summary>
    public async Task<Dictionary<string, object?>> ListDatacentersAsync()
    {
        return await _client.GetAsync("/api/v1/static/datacenters");
    }

    /// <summary>
    /// List all available operating systems
    /// Returns OS options for server creation
    /// </summary>
    public async Task<Dictionary<string, object?>> ListOperatingSystemsAsync()
    {
        return await _client.GetAsync("/api/v1/static/os-list");
    }

    /// <summary>
    /// Get cache time options
    /// Returns predefined cache TTL options
    /// </summary>
    public async Task<Dictionary<string, object?>> GetCacheTimesAsync()
    {
        return await _client.GetAsync("/api/v1/static/cache-times");
    }

    /// <summary>
    /// Get promotional sliders/banners
    /// </summary>
    public async Task<Dictionary<string, object?>> GetSlidersAsync()
    {
        return await _client.GetAsync("/api/v1/static/sliders");
    }
}
