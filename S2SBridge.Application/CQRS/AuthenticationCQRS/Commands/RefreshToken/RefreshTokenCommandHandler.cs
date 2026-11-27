using MediatR;
using S2SBridge.Application.Common.Results;
using S2SBridge.Application.Interfaces.Authentication;

namespace S2SBridge.Application.CQRS.AuthenticationCQRS.Commands.RefreshToken
{
    public sealed class RefreshTokenCommandHandler
        : IRequestHandler<
            RefreshTokenCommand,
            ResultT<RefreshTokenResponseDto>>
    {
        private readonly IAuthenticationService
            _authenticationService;

        public RefreshTokenCommandHandler(
            IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        public async Task<ResultT<RefreshTokenResponseDto>> Handle(
            RefreshTokenCommand request,
            CancellationToken cancellationToken)
        {
            return await _authenticationService.RefreshAsync(
                request.RefreshToken,
                cancellationToken);
        }
    }
}