using MediatR;
using S2SBridge.Application.Common.Results;

namespace S2SBridge.Application.CQRS.AuthenticationCQRS.Commands.Login
{
    public sealed record LoginCommand(
        string Email,
        string Password
    ) : IRequest<ResultT<LoginResponseDto>>;
}