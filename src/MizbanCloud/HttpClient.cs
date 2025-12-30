using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using MizbanCloud.Exceptions;

namespace MizbanCloud;

/// <summary>
/// Internal HTTP client for MizbanCloud API requests
/// </summary>
public class MizbanCloudHttpClient : IDisposable
{
    private readonly System.Net.Http.HttpClient _client;
    private readonly string _baseUrl;
    private string? _token;
    private string _language;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNameCaseInsensitive = true
    };

    public MizbanCloudHttpClient(MizbanCloudConfig? config = null)
    {
        config ??= new MizbanCloudConfig();

        _baseUrl = config.BaseUrl.TrimEnd('/');
        _language = config.Language;

        _client = new System.Net.Http.HttpClient
        {
            Timeout = TimeSpan.FromSeconds(config.Timeout)
        };

        _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        if (config.Headers != null)
        {
            foreach (var header in config.Headers)
            {
                _client.DefaultRequestHeaders.TryAddWithoutValidation(header.Key, header.Value);
            }
        }
    }

    /// <summary>
    /// Set authentication token
    /// </summary>
    public void SetToken(string? token)
    {
        _token = token;
    }

    /// <summary>
    /// Get current token
    /// </summary>
    public string? GetToken() => _token;

    /// <summary>
    /// Set response language
    /// </summary>
    public void SetLanguage(string language)
    {
        _language = language;
    }

    /// <summary>
    /// Get current language
    /// </summary>
    public string GetLanguage() => _language;

    /// <summary>
    /// Make GET request
    /// </summary>
    public async Task<Dictionary<string, object?>> GetAsync(string path, Dictionary<string, object>? data = null)
    {
        return await RequestAsync(HttpMethod.Get, path, data);
    }

    /// <summary>
    /// Make POST request
    /// </summary>
    public async Task<Dictionary<string, object?>> PostAsync(string path, Dictionary<string, object>? data = null)
    {
        return await RequestAsync(HttpMethod.Post, path, data);
    }

    /// <summary>
    /// Make PUT request
    /// </summary>
    public async Task<Dictionary<string, object?>> PutAsync(string path, Dictionary<string, object>? data = null)
    {
        return await RequestAsync(HttpMethod.Put, path, data);
    }

    /// <summary>
    /// Make DELETE request
    /// </summary>
    public async Task<Dictionary<string, object?>> DeleteAsync(string path, Dictionary<string, object>? data = null)
    {
        return await RequestAsync(HttpMethod.Delete, path, data);
    }

    private async Task<Dictionary<string, object?>> RequestAsync(
        HttpMethod method,
        string path,
        Dictionary<string, object>? data = null)
    {
        var url = _baseUrl + path;

        // Add query params for GET requests
        if (method == HttpMethod.Get && data != null && data.Count > 0)
        {
            var queryString = string.Join("&",
                data.Select(kvp => $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value?.ToString() ?? "")}"));
            url += "?" + queryString;
        }

        using var request = new HttpRequestMessage(method, url);

        // Add headers
        request.Headers.Add("Accept-Language", _language);

        if (_token != null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
        }

        // Add form data for non-GET requests
        if (method != HttpMethod.Get && data != null && data.Count > 0)
        {
            var formData = new List<KeyValuePair<string, string>>();
            FlattenDictionary(data, formData, "");
            request.Content = new FormUrlEncodedContent(formData);
        }

        try
        {
            using var response = await _client.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();

            Dictionary<string, object?>? body = null;

            if (!string.IsNullOrEmpty(content))
            {
                body = JsonSerializer.Deserialize<Dictionary<string, object?>>(content, JsonOptions);
            }

            body ??= new Dictionary<string, object?>();

            // Check for API-level errors
            if (body.TryGetValue("success", out var success) && success is JsonElement successElement)
            {
                if (successElement.ValueKind == JsonValueKind.False)
                {
                    var message = body.TryGetValue("message", out var msg) && msg is JsonElement msgElement
                        ? msgElement.GetString() ?? "Operation failed"
                        : "Operation failed";

                    throw new MizbanCloudException(message, (int)response.StatusCode, body);
                }
            }

            if (!response.IsSuccessStatusCode)
            {
                var message = body.TryGetValue("message", out var msg) && msg is JsonElement msgElement
                    ? msgElement.GetString() ?? response.ReasonPhrase ?? "Request failed"
                    : response.ReasonPhrase ?? "Request failed";

                throw new MizbanCloudException(message, (int)response.StatusCode, body);
            }

            return body;
        }
        catch (HttpRequestException ex)
        {
            throw new MizbanCloudException(ex.Message, 0, null, ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new MizbanCloudException("Request timeout", 0, null, ex);
        }
    }

    private static void FlattenDictionary(
        Dictionary<string, object> data,
        List<KeyValuePair<string, string>> result,
        string prefix)
    {
        foreach (var kvp in data)
        {
            var key = string.IsNullOrEmpty(prefix) ? kvp.Key : $"{prefix}[{kvp.Key}]";

            if (kvp.Value is Dictionary<string, object> nestedDict)
            {
                FlattenDictionary(nestedDict, result, key);
            }
            else if (kvp.Value is IEnumerable<object> list && kvp.Value is not string)
            {
                var index = 0;
                foreach (var item in list)
                {
                    result.Add(new KeyValuePair<string, string>($"{key}[{index}]", item?.ToString() ?? ""));
                    index++;
                }
            }
            else
            {
                result.Add(new KeyValuePair<string, string>(key, kvp.Value?.ToString() ?? ""));
            }
        }
    }

    public void Dispose()
    {
        _client.Dispose();
        GC.SuppressFinalize(this);
    }
}
