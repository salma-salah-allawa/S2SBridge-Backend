using S2SBridge.Application.Common.Results;

namespace S2SBridge.Application.Interfaces.Authentication
{
    public interface IPasswordRecoveryService
    {
        public Task<ResultT<bool>> ForgotPasswordAsync(
            string EmailOrPhoneNumber,
            CancellationToken cancellationToken = default);

        public  Task<ResultT<string>> ValidateOtpAsync(
            string emailOrPhoneNumber,
            string code,
            CancellationToken cancellationToken = default);

        public  Task<ResultT<bool>> ResetPasswordAsync(
            string emailOrPhoneNumber,
            string resetToken,
            string newPassword,
            string confirmPassword,
            CancellationToken cancellationToken = default);
    }
}
