using Microsoft.AspNetCore.Identity;
using S2SBridge.Application.Common.Results;
using S2SBridge.Application.CQRS.Authentication.Commands.Login;
using S2SBridge.Application.CQRS.Authentication.Commands.RefreshToken;
using S2SBridge.Application.Interfaces.Authentication;
using S2SBridge.Infrastructure.Identity;

namespace S2SBridge.Infrastructure.AuthenticationServices.Services
{
    public sealed class AuthenticationService
        : IAuthenticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IRefreshTokenService _refreshTokenService;

        public AuthenticationService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IJwtTokenService jwtTokenService,
    IRefreshTokenService refreshTokenService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtTokenService = jwtTokenService;
            _refreshTokenService = refreshTokenService;
        }

        public async Task<ResultT<LoginResponseDto>> LoginAsync(
            string email,
            string password,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var user = await _userManager.FindByEmailAsync(
                email.Trim());

            if (user is null)
                return InvalidCredentials();

            var signInResult =
                await _signInManager.CheckPasswordSignInAsync(
                    user,
                    password,
                    lockoutOnFailure: true);

            if (!signInResult.Succeeded)
                return InvalidCredentials();

            if (!await _userManager.IsEmailConfirmedAsync(user))
            {
                return ResultT<LoginResponseDto>.Failure(
                    new Error(
                        "Auth.EmailNotVerified",
                        "Please verify your email before logging in.",
                        ErrorType.Forbidden));
            }

            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Count != 1)
            {
                return ResultT<LoginResponseDto>.Failure(
                    new Error(
                        "Auth.InvalidUserRole",
                        "The user account has an invalid role configuration.",
                        ErrorType.Forbidden));
            }

            var role = roles.Single();

            var accessToken = _jwtTokenService.GenerateAccessToken(
                user.Id,
                user.Email!,
                roles);

            var userDto = new LoginUserDto(
                user.Id,
                user.FullName,
                user.Email!,
                role);

            var refreshToken =
    await _refreshTokenService.CreateAsync(
        user.Id,
        cancellationToken);

            var response = new LoginResponseDto(
                accessToken,
                _jwtTokenService.AccessTokenExpirationSeconds,
                userDto)
            {
                RefreshToken = refreshToken.Token,

                RefreshTokenExpiresAtUtc =
                    refreshToken.ExpiresAtUtc
            };

            return ResultT<LoginResponseDto>.Success(response);
        }

        public async Task<ResultT<RefreshTokenResponseDto>> RefreshAsync(
    string refreshToken,
    CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(refreshToken))
                return InvalidRefreshToken();

            var rotationResult =
                await _refreshTokenService.RotateAsync(
                    refreshToken,
                    cancellationToken);

            if (rotationResult is null)
                return InvalidRefreshToken();

            var user = await _userManager.FindByIdAsync(
                rotationResult.UserId.ToString());

            if (user is null)
            {
                await _refreshTokenService.LogoutAsync(
                    rotationResult.Token,
                    cancellationToken);

                return InvalidRefreshToken();
            }

            if (!await _userManager.IsEmailConfirmedAsync(user))
            {
                await _refreshTokenService.LogoutAsync(rotationResult.Token, cancellationToken);
                return InvalidRefreshToken();
            }

            if (await _userManager.IsLockedOutAsync(user))
            {
                await _refreshTokenService.LogoutAsync(rotationResult.Token, cancellationToken);
                return InvalidRefreshToken();
            }

            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Count != 1)
            {
                await _refreshTokenService.LogoutAsync(rotationResult.Token, cancellationToken);
                return InvalidRefreshToken();
            }

            var accessToken =
                _jwtTokenService.GenerateAccessToken(
                    user.Id,
                    user.Email!,
                    roles);

            var response = new RefreshTokenResponseDto(
                accessToken,
                _jwtTokenService.AccessTokenExpirationSeconds)
            {
                RefreshToken = rotationResult.Token,

                RefreshTokenExpiresAtUtc =
                    rotationResult.ExpiresAtUtc
            };

            return ResultT<RefreshTokenResponseDto>.Success(
                response);
        }

        public Task LogoutAsync(string rawToken, CancellationToken cancellationToken = default)
            => _refreshTokenService.LogoutAsync(rawToken, cancellationToken);

        private static ResultT<RefreshTokenResponseDto>
    InvalidRefreshToken()
        {
            return ResultT<RefreshTokenResponseDto>.Failure(
                new Error(
                    "Auth.InvalidRefreshToken",
                    "Invalid or expired session.",
                    ErrorType.Unauthorized));
        }

        private static ResultT<LoginResponseDto> InvalidCredentials()
        {
            return ResultT<LoginResponseDto>.Failure(
                new Error(
                    "Auth.InvalidCredentials",
                    "Invalid email or password.",
                    ErrorType.Unauthorized));
        }
    }
}