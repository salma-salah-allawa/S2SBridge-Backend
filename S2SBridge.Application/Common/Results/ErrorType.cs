using System.Text.Json.Serialization;

namespace S2SBridge.Application.Common.Results
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ErrorType
    {
        Failure,
        Validation,
        NotFound,
        Conflict,
        Unauthorized,
        Forbidden,
        None,
        BadRequest
    }
}
