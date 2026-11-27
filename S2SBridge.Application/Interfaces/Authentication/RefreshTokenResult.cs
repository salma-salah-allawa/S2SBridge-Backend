namespace S2SBridge.Application.Interfaces.Authentication
{
    public sealed record RefreshTokenResult(
        string Token,
        DateTime ExpiresAtUtc
    );
}