namespace S2SBridge.Application.CQRS.Authentication.Commands.ForgetPassword
{
    public sealed record ForgetPasswordCommand(
        string EmailOrPhoneNumber) : IRequest<ResultT<bool>>;
}
