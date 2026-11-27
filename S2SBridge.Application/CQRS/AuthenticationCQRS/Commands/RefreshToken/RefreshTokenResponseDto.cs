using System.Text.Json.Serialization;

namespace S2SBridge.Application.CQRS.AuthenticationCQRS.Commands.RefreshToken
{
    public sealed record RefreshTokenResponseDto(
        string AccessToken,
        int ExpiresIn
    )
    {
        [JsonIgnore]
        public string RefreshToken { get; init; }
            = string.Empty;

        [JsonIgnore]
        public DateTime RefreshTokenExpiresAtUtc
        {
            get;
            init;
        }
    }
}