using MediatR;
using S2SBridge.Application.Common.Results;
using S2SBridge.Application.Interfaces.Authentication;

namespace S2SBridge.Application.CQRS.AuthenticationCQRS.Commands.Login
{
    public sealed class LoginCommandHandler
        : IRequestHandler<LoginCommand, ResultT<LoginResponseDto>>
    {
        private readonly IAuthenticationService _authenticationService;

        public LoginCommandHandler(
            IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        public async Task<ResultT<LoginResponseDto>> Handle(
            LoginCommand request,
            CancellationToken cancellationToken)
        {
            return await _authenticationService.LoginAsync(
                request.Email,
                request.Password,
                cancellationToken);
        }
    }
}