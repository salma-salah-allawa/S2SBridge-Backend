using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using S2SBridge.Application.CQRS.AuthenticationCQRS.Commands.Login;
using S2SBridge.Application.CQRS.AuthenticationCQRS.Commands.RefreshToken;

namespace S2SBridge.API.Controllers
{
    public sealed class AuthController : ApiBaseController
    {
        private readonly ISender _sender;

        public AuthController(ISender sender)
        {
            _sender = sender;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDto>> Login(
       [FromBody] LoginCommand command,
       CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                command,
                cancellationToken);

            if (result.IsSuccess)
            {
                Response.Cookies.Append(
                    "refreshToken",
                    result.Value.RefreshToken,
                    new CookieOptions
                    {
                        HttpOnly = true,

                        Secure = true,

                        SameSite = SameSiteMode.Lax,

                        Path = "/api/auth",

                        Expires = new DateTimeOffset(
                            result.Value.RefreshTokenExpiresAtUtc),

                        IsEssential = true
                    });
            }

            return ToActionResult(result);
        }

        [AllowAnonymous]
        [HttpPost("refresh-token")]
        public async Task<ActionResult<RefreshTokenResponseDto>> RefreshToken(
    CancellationToken cancellationToken)
        {
            var refreshToken =
                Request.Cookies["refreshToken"];

            var command = new RefreshTokenCommand(
                refreshToken ?? string.Empty);

            var result = await _sender.Send(
                command,
                cancellationToken);

            if (result.IsSuccess)
            {
                Response.Cookies.Append(
                    "refreshToken",
                    result.Value.RefreshToken,
                    new CookieOptions
                    {
                        HttpOnly = true,

                        Secure = true,

                        SameSite = SameSiteMode.Lax,

                        Path = "/api/auth",

                        Expires = new DateTimeOffset(
                            result.Value.RefreshTokenExpiresAtUtc),

                        IsEssential = true
                    });
            }

            return ToActionResult(result);
        }
    }
}