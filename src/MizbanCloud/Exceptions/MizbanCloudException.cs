namespace MizbanCloud.Exceptions;

/// <summary>
/// Exception thrown when MizbanCloud API requests fail
/// </summary>
public class MizbanCloudException : Exception
{
    /// <summary>
    /// HTTP status code from the API response
    /// </summary>
    public int StatusCode { get; }

    /// <summary>
    /// Field-specific error messages
    /// </summary>
    public Dictionary<string, string>? Fields { get; }

    /// <summary>
    /// List of invalid fields
    /// </summary>
    public List<string>? InvalidFields { get; }

    /// <summary>
    /// List of missing required fields
    /// </summary>
    public List<string>? MissingFields { get; }

    /// <summary>
    /// Full API response as dictionary
    /// </summary>
    public Dictionary<string, object?>? Response { get; }

    public MizbanCloudException(string message) : base(message)
    {
        StatusCode = 0;
    }

    public MizbanCloudException(string message, int statusCode) : base(message)
    {
        StatusCode = statusCode;
    }

    public MizbanCloudException(
        string message,
        int statusCode,
        Dictionary<string, object?>? response,
        Exception? innerException = null) : base(message, innerException)
    {
        StatusCode = statusCode;
        Response = response;

        if (response != null)
        {
            if (response.TryGetValue("fields", out var fields) && fields is Dictionary<string, string> fieldsDict)
            {
                Fields = fieldsDict;
            }

            if (response.TryGetValue("invalidFields", out var invalidFields) && invalidFields is List<string> invalidList)
            {
                InvalidFields = invalidList;
            }

            if (response.TryGetValue("missing_fields", out var missingFields) && missingFields is List<string> missingList)
            {
                MissingFields = missingList;
            }
        }
    }
}
