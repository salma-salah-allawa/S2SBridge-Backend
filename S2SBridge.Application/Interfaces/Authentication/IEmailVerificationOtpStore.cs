using S2SBridge.Application.Authentication.Enums;

namespace S2SBridge.Application.Interfaces.Authentication
{
    public interface IEmailVerificationOtpStore
    {
        Task<OtpIssueResult> TryIssueAsync(Guid userId,string otpHash,TimeSpan expiration,TimeSpan cooldown,int maxRequests,TimeSpan rateLimitWindow,CancellationToken cancellationToken = default);
        Task<OtpVerificationResult> VerifyAndConsumeAsync(Guid userId,string otpHash,int maxFailedAttempts,CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}
