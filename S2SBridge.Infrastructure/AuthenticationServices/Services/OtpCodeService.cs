namespace S2SBridge.Infrastructure.AuthenticationServices.Services
{
    public sealed class OtpCodeService : IOtpCodeService
    {
        private readonly byte[] _hmacKey;

        public OtpCodeService(IOptions<OtpSecurityOptions> options)
        {
            var configuredKey = options.Value.HmacKey;

            if (string.IsNullOrWhiteSpace(configuredKey))
            {
                throw new InvalidOperationException(
                    "OtpSecurity:HmacKey is missing.");
            }

            try
            {
                _hmacKey = Convert.FromBase64String(configuredKey);
            }
            catch (FormatException)
            {
                throw new InvalidOperationException(
                    "OtpSecurity:HmacKey must be valid Base64.");
            }

            if (_hmacKey.Length < 32)
            {
                throw new InvalidOperationException(
                    "OTP HMAC key must contain at least 32 bytes.");
            }
        }

        public string GenerateCode()
        {
            var number = RandomNumberGenerator.GetInt32(
                0, 1_000_000);

            return number.ToString("D6");
        }

        public string ComputeDigest(
            Guid userId,
            string secret,
            OtpPurpose purpose)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(secret);

            var purposeName = GetPurposeName(purpose);

            var message = $"{purposeName}:{userId:N}:{secret}";

            var messageBytes = Encoding.UTF8.GetBytes(message);

            var digest = HMACSHA256.HashData(
                _hmacKey,
                messageBytes);

            return Convert.ToHexString(digest);
        }

        private static string GetPurposeName(OtpPurpose purpose)
        {
            return purpose switch
            {
                OtpPurpose.EmailVerification
                    => "email-verification",

                OtpPurpose.PasswordReset
                    => "password-reset",

                OtpPurpose.PasswordResetToken
                    => "password-reset-token",

                _ => throw new ArgumentOutOfRangeException(
                    nameof(purpose))
            };
        }
    }
}