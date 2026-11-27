
namespace S2SBridge.Application.Authentication.Settings
{
    public class EmailVerificationOptions
    {
        public const string SectionName = "EmailVerification";

        public int OtpLength { get; set; } = 6;

        public int ExpirationMinutes { get; set; } = 5;

        public int MaxFailedAttempts { get; set; } = 5;

        public int ResendCooldownSeconds { get; set; } = 60;

        public int MaxOtpRequestsPerWindow { get; set; } = 5;

        public int RateLimitWindowMinutes { get; set; } = 60;
    }
}
