using Microsoft.AspNetCore.RateLimiting;
using S2SBridge.API.RateLimiting;

namespace S2SBridge.API.Controllers
{
    public sealed class AccountController : ApiBaseController
    {
        private readonly ISender _sender;

        public AccountController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost("register/founder")]
        [EnableRateLimiting(RateLimitPolicies.Register)]
        public async Task<ActionResult<Guid>> RegisterFounder(
            [FromBody] RegisterFounderCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                command, cancellationToken);

            if (!result.IsSuccess)
                return ToActionResult(result);

            return StatusCode(
                StatusCodes.Status201Created, result.Value);
        }

        [HttpPost("register/student")]
        [EnableRateLimiting(RateLimitPolicies.Register)]
        public async Task<ActionResult<Guid>> RegisterStudent(
            [FromBody] RegisterStudentCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                command, cancellationToken);

            if (!result.IsSuccess)
                return ToActionResult(result);

            return StatusCode(
                StatusCodes.Status201Created, result.Value);
        }

        [HttpPost("verify-email")]
        [EnableRateLimiting(RateLimitPolicies.VerifyEmail)]
        public async Task<IActionResult> VerifyEmail(
            [FromBody] VerifyEmailCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                command, cancellationToken);

            if (!result.IsSuccess)
                return ToActionResult(result);

            return Ok(new
            {
                Message = "Email verified successfully."
            });
        }

        [HttpPost("resend-verification-otp")]
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicies.ResendVerificationOtp)]
        public async Task<IActionResult> ResendVerificationOtp(
            [FromBody] ResendVerificationOtpCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                command, cancellationToken);

            if (!result.IsSuccess)
                return ToActionResult(result);

            return Ok(new
            {
                Message = "If the account is eligible, a verification code will be sent."
            });
        }


        [HttpPost("forgot-password")]
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicies.ForgotPassword)]
        public async Task<ActionResult<bool>> ForgotPassword(
            [FromBody] ForgetPasswordCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                command, cancellationToken);

            if (!result.IsSuccess)
                return ToActionResult(result);

            return Ok(new
            {
                Message = "If the account is eligible, a password reset code will be sent to the registered email."
            });
        }

        [HttpPost("validate-reset-otp")]
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicies.ValidateResetOtp)]
        public async Task<ActionResult<string>> ValidateOtp(
            [FromBody] ValidateOtpCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                command, cancellationToken);

            if (!result.IsSuccess)
                return ToActionResult(result);

            return Ok(new
            {
                Message = "OTP validated successfully.",
                ResetToken = result.Value
            });
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        [EnableRateLimiting(RateLimitPolicies.ResetPassword)]
        public async Task<ActionResult<bool>> ResetPassword(
            [FromBody] ResetPasswordCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                command, cancellationToken);

            if (!result.IsSuccess)
                return ToActionResult(result);

            return Ok(new
            {
                Message = "Password reset successfully."
            });
        }
    }
}