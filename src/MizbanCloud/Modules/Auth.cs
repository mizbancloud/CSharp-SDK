namespace MizbanCloud.Modules;

/// <summary>
/// Authentication Module
/// Handles API token authentication and wallet info.
/// </summary>
public class Auth
{
    private readonly MizbanCloudHttpClient _client;

    internal Auth(MizbanCloudHttpClient client)
    {
        _client = client;
    }

    /// <summary>
    /// Set API token for authentication
    /// All subsequent requests will include this token
    /// </summary>
    public void SetApiToken(string token)
    {
        _client.SetToken(token);
    }

    /// <summary>
    /// Get current API token
    /// </summary>
    public string? GetApiToken()
    {
        return _client.GetToken();
    }

    /// <summary>
    /// Clear API token
    /// </summary>
    public void ClearApiToken()
    {
        _client.SetToken(null);
    }

    /// <summary>
    /// Get wallet balance and info
    /// </summary>
    public async Task<Dictionary<string, object?>> GetWalletAsync()
    {
        return await _client.GetAsync("/api/admin-temp-v1/financial/wallet");
    }
}
