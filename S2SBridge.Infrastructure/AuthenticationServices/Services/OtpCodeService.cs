using Microsoft.Extensions.Options;
using S2SBridge.Application.Interfaces.Authentication;
using S2SBridge.Infrastructure.AuthenticationServices.Settings;
using System.Security.Cryptography;
using System.Text;

namespace S2SBridge.Infrastructure.AuthenticationServices.Services
{
    public sealed class OtpCodeService : IOtpCodeService
    {
        private readonly byte[] _hmacKey;

        public OtpCodeService(IOptions<OtpSecurityOptions> options)
        {
            var configuredKey = options.Value.HmacKey;
            try
            {
                _hmacKey = Convert.FromBase64String(configuredKey);
            }
            catch (FormatException)
            {
                throw new InvalidOperationException("OtpSecurity:HmacKey must be valid Base64.");
            }

            if (_hmacKey.Length < 32)
            {
                throw new InvalidOperationException("OTP HMAC key must contain at least 32 bytes.");
            }
        }

        public string GenerateCode()
        {
            var number = RandomNumberGenerator.GetInt32(0,1_000_000);
            return number.ToString("D6");
        }

        public string ComputeDigest(Guid userId, string otpCode)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(otpCode);

            var message =$"email-verification:{userId:N}:{otpCode}";

            var messageBytes = Encoding.UTF8.GetBytes(message);

            var digest = HMACSHA256.HashData(_hmacKey,messageBytes);

            return Convert.ToHexString(digest);
        }
    }
}

