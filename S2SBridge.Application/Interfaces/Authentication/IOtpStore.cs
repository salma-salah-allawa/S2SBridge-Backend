using S2SBridge.Application.Authentication.Enums;

namespace S2SBridge.Application.Interfaces.Authentication
{
    public interface IOtpStore
    {
        Task<OtpIssueResult> TryIssueAsync(
            Guid userId,
            OtpPurpose purpose,
            string otpHash,
            TimeSpan expiration,
            TimeSpan cooldown,
            int maxRequests,
            TimeSpan rateLimitWindow,
            CancellationToken cancellationToken = default);

        Task<OtpVerificationResult> VerifyAndConsumeAsync(
            Guid userId,
            OtpPurpose purpose,
            string otpHash,
            int maxFailedAttempts,
            CancellationToken cancellationToken = default);

        Task DeleteAsync(
            Guid userId,
            OtpPurpose purpose,
            CancellationToken cancellationToken = default);

        Task<bool> TryStoreTemporarySecretAsync(
            Guid userId,
            OtpPurpose purpose,
            string secretHash,
            TimeSpan expiration,
            CancellationToken cancellationToken = default);

        Task<bool> TryReserveSecretAsync(
            Guid userId,
            OtpPurpose purpose,
            string secretHash,
            string operationId,
            CancellationToken cancellationToken = default);

        Task<bool> CompleteSecretReservationAsync(
            Guid userId,
            OtpPurpose purpose,
            string operationId,
            CancellationToken cancellationToken = default);

        Task<bool> ReleaseSecretReservationAsync(
            Guid userId,
            OtpPurpose purpose,
            string secretHash,
            string operationId,
            CancellationToken cancellationToken = default);

        Task<bool> DeleteIfMatchesAsync(
            Guid userId,
            OtpPurpose purpose,
            string otpHash,
            CancellationToken cancellationToken = default);
    }
}