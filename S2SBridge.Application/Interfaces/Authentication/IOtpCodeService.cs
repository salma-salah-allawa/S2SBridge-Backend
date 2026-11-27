
namespace S2SBridge.Application.Interfaces.Authentication
{
    public interface IOtpCodeService
    {
        string GenerateCode();
        string ComputeDigest(Guid userId, string otpCode);
    }
}
