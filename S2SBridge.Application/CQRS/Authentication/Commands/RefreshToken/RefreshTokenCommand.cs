using MediatR;
using S2SBridge.Application.Common.Results;

namespace S2SBridge.Application.CQRS.Authentication.Commands.RefreshToken
{
    public sealed record RefreshTokenCommand(
        string RefreshToken
    ) : IRequest<ResultT<RefreshTokenResponseDto>>;
}