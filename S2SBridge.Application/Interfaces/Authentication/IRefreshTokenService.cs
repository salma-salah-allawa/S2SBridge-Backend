namespace S2SBridge.Application.Interfaces.Authentication
{
    public interface IRefreshTokenService
    {
        Task<RefreshTokenResult> CreateAsync(
            Guid userId,
            CancellationToken cancellationToken = default);

        Task<RefreshTokenRotationResult?> RotateAsync(
            string rawToken,
            CancellationToken cancellationToken = default);
        Task LogoutAsync(string rawToken, CancellationToken cancellationToken = default);
    }
}