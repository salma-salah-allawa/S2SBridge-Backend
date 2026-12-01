
using S2SBridge.Application.Authentication.Enums;

namespace S2SBridge.Application.Interfaces.Authentication
{
    public interface IOtpCodeService
    {
        string GenerateCode();

        string ComputeDigest(
            Guid userId,
            string secret,
            OtpPurpose purpose);
    }
}
