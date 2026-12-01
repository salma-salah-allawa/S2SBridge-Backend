using MediatR;
using S2SBridge.Application.Common.Results;
using S2SBridge.Application.Interfaces.Authentication;

namespace S2SBridge.Application.CQRS.AuthenticationCQRS.Commands.Logout;

public sealed class LogoutCommandHandler(IAuthenticationService authenticationService) : IRequestHandler<LogoutCommand, Result>
{
    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        await authenticationService.LogoutAsync(request.RefreshToken, cancellationToken);
        return Result.Success();
    }
}
