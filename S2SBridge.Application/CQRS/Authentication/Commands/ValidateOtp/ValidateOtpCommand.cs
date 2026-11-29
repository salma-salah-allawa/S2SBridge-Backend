namespace S2SBridge.Application.CQRS.Authentication.Commands.ValidateOtp
{
    public sealed record ValidateOtpCommand(
        string EmailOrPhoneNumber,
        string Code) : IRequest<ResultT<string>>;
}