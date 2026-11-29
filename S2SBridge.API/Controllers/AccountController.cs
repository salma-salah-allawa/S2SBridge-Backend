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