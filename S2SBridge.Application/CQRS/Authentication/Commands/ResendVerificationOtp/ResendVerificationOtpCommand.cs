using MediatR;
using S2SBridge.Application.Common.Results;


namespace S2SBridge.Application.CQRS.Authentication.Commands.ResendVerificationOtp
{
    public sealed record ResendVerificationOtpCommand(string Email) : IRequest<Result>;
}
