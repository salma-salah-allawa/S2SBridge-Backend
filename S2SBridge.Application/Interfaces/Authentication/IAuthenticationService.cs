using S2SBridge.Application.Common.Results;
using S2SBridge.Application.CQRS.Authentication.Commands.Login;
using S2SBridge.Application.CQRS.Authentication.Commands.RefreshToken;

namespace S2SBridge.Application.Interfaces.Authentication
{
    public interface IAuthenticationService
    {
        Task<ResultT<LoginResponseDto>> LoginAsync(
            string email,
            string password,
            CancellationToken cancellationToken = default);

        Task<ResultT<RefreshTokenResponseDto>> RefreshAsync(
            string refreshToken,
            CancellationToken cancellationToken = default);

        Task LogoutAsync(
            string rawToken,
            CancellationToken cancellationToken = default);
    }
}