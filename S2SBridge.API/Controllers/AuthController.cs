using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using S2SBridge.API.RateLimiting;
using System.Security.Claims;
using S2SBridge.Application.CQRS.Authentication.Commands.Login;
using S2SBridge.Application.CQRS.Authentication.Commands.RefreshToken;
using S2SBridge.Application.CQRS.Authentication.Commands.Logout;


namespace S2SBridge.API.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public sealed class AuthController : ApiBaseController
    {
        private readonly ISender _sender;

        public AuthController(ISender sender)
        {
            _sender = sender;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        [EnableRateLimiting(RateLimitPolicies.Login)]
        public async Task<ActionResult<LoginResponseDto>> Login(
            [FromBody] LoginCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                command,
                cancellationToken);

            if (result.IsSuccess)
            {
                SetRefreshCookie(
                    result.Value.RefreshToken,
                    result.Value.RefreshTokenExpiresAtUtc);
            }

            return ToActionResult(result);
        }

        [AllowAnonymous]
        [HttpPost("refresh-token")]
        [EnableRateLimiting(RateLimitPolicies.RefreshToken)]
        public async Task<ActionResult<RefreshTokenResponseDto>> RefreshToken(
            CancellationToken cancellationToken)
        {
            var refreshToken =
                Request.Cookies["refreshToken"] ?? string.Empty;

            var result = await _sender.Send(
                new RefreshTokenCommand(refreshToken),
                cancellationToken);

            if (result.IsSuccess)
            {
                SetRefreshCookie(
                    result.Value.RefreshToken,
                    result.Value.RefreshTokenExpiresAtUtc);
            }
            else
            {
                ClearRefreshCookie();
            }

            return ToActionResult(result);
        }

        [AllowAnonymous]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                new LogoutCommand(
                    Request.Cookies["refreshToken"] ?? string.Empty),
                cancellationToken);

            ClearRefreshCookie();

            return ToActionResult(result);
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            return Ok(new
            {
                id = User.FindFirstValue(ClaimTypes.NameIdentifier),
                email = User.FindFirstValue(ClaimTypes.Email),
                role = User.FindFirstValue(ClaimTypes.Role)
            });
        }

        private void SetRefreshCookie(
            string refreshToken,
            DateTime expiresAtUtc)
        {
            Response.Cookies.Append(
                "refreshToken",
                refreshToken,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Lax,
                    Path = "/api/auth",
                    Expires = new DateTimeOffset(expiresAtUtc),
                    IsEssential = true
                });
        }

        private void ClearRefreshCookie()
        {
            Response.Cookies.Delete(
                "refreshToken",
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Lax,
                    Path = "/api/auth",
                    IsEssential = true
                });
        }
    }
}