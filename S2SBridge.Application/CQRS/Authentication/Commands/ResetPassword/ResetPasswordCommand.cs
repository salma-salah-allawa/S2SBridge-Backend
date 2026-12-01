namespace S2SBridge.Application.CQRS.Authentication.Commands.ResetPassword
{
    public sealed record ResetPasswordCommand(
        string EmailOrPhoneNumber,
        string ResetToken,
        string NewPassword,
        string ConfirmPassword) : IRequest<ResultT<bool>>;
}