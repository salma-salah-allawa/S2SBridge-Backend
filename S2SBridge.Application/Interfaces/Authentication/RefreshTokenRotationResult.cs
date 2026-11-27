namespace S2SBridge.Application.Interfaces.Authentication
{
    public sealed record RefreshTokenRotationResult(
        Guid UserId,
        string Token,
        DateTime ExpiresAtUtc
    );
}