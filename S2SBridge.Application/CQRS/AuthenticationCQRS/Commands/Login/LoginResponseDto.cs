using System.Text.Json.Serialization;

namespace S2SBridge.Application.CQRS.AuthenticationCQRS.Commands.Login
{
    public sealed record LoginResponseDto(
        string AccessToken,
        int ExpiresIn,
        LoginUserDto User
    )
    {
        [JsonIgnore]
        public string RefreshToken { get; init; } =
            string.Empty;

        [JsonIgnore]
        public DateTime RefreshTokenExpiresAtUtc
        {
            get;
            init;
        }
    }
}