using MediatR;
using S2SBridge.Application.Common.Results;


namespace S2SBridge.Application.CQRS.Authentication.Commands.VerifyEmail
{
    public sealed record VerifyEmailCommand(string Email, string OtpCode) : IRequest<Result>;
}
