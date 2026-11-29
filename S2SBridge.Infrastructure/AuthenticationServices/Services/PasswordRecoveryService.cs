namespace S2SBridge.Infrastructure.AuthenticationServices.Services
{
    public class PasswordRecoveryService : IPasswordRecoveryService
    {
        private readonly ILogger<PasswordRecoveryService> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IOtpCodeService _otpCode;
        private readonly IOtpStore _otpStore;
        private readonly IEmailJobScheduler _emailJob;

        public PasswordRecoveryService(ILogger<PasswordRecoveryService> logger,
            UserManager<ApplicationUser> userManager,
            IOtpCodeService otpCode,
            IOtpStore otpStore,
            IEmailJobScheduler emailJob)
        {
            _logger = logger;
            _userManager = userManager;
            _otpCode = otpCode;
            _otpStore = otpStore;
            _emailJob = emailJob;
        }


        private async Task<ApplicationUser?> FindUserAsync(
           string emailOrPhoneNumber,
           CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(emailOrPhoneNumber))
                return null;

            emailOrPhoneNumber = emailOrPhoneNumber.Trim();

            if (emailOrPhoneNumber.Contains('@'))
            {
                return await _userManager.FindByEmailAsync(
                    emailOrPhoneNumber);
            }

            return await _userManager.Users.FirstOrDefaultAsync(
                u => u.PhoneNumber == emailOrPhoneNumber,
                cancellationToken);
        }

        private static ResultT<bool> InvalidResetRequest()
        {
            return ResultT<bool>.Failure(
                new Error(
                    "ResetPassword.InvalidRequest",
                    "Invalid or expired password reset request.",
                    ErrorType.BadRequest));
        }

        public async Task<ResultT<bool>> ForgotPasswordAsync(
        string EmailOrPhoneNumber,
        CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(EmailOrPhoneNumber))
            {
                return ResultT<bool>.Success(true);
            }

            var user = await FindUserAsync(
                EmailOrPhoneNumber,
                cancellationToken);

            if (user is null || !user.EmailConfirmed ||
                string.IsNullOrWhiteSpace(user.Email))
            {
                return ResultT<bool>.Success(true);
            }

            var otpCode = _otpCode.GenerateCode();

            var otpHash = _otpCode.ComputeDigest(
                user.Id,
                otpCode,
                OtpPurpose.PasswordReset);

            var issueResult = await _otpStore.TryIssueAsync(
                user.Id,
                OtpPurpose.PasswordReset,
                otpHash,
                TimeSpan.FromMinutes(5),
                TimeSpan.FromSeconds(60),
                3,
                TimeSpan.FromMinutes(15),
                cancellationToken);

            if (issueResult != OtpIssueResult.Success)
            {
                return ResultT<bool>.Success(true);
            }

            try
            {
                _emailJob.EnqueueEmail(
                   user.Email,
                    "S2SBridge - Password Reset",
                    $"Your password reset code is: <h2>{otpCode}</h2>" +
                    "<p>This code expires in 5 minutes.</p>");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to enqueue password reset email for user {UserId}.",
                    user.Id);

                using var cleanupCts =
                    new CancellationTokenSource(TimeSpan.FromSeconds(5));

                try
                {
                    await _otpStore.DeleteIfMatchesAsync(
                        user.Id,
                        OtpPurpose.PasswordReset,
                        otpHash,
                        cleanupCts.Token);
                }
                catch (Exception cleanupEx)
                {
                    _logger.LogError(
                        cleanupEx,
                        "Failed to clean up password reset OTP for user {UserId}.",
                        user.Id);
                }

                return ResultT<bool>.Success(true);
            }

            return ResultT<bool>.Success(true);
        }

        public async Task<ResultT<string>> ValidateOtpAsync(
            string emailOrPhoneNumber,
            string code,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(emailOrPhoneNumber) ||
                string.IsNullOrWhiteSpace(code))
            {
                return ResultT<string>.Failure(
                    new Error(
                        "OTP.Invalid",
                        "Invalid or expired verification code.",
                        ErrorType.BadRequest));
            }

            emailOrPhoneNumber = emailOrPhoneNumber.Trim();
            code = code.Trim();

            if (code.Length != 6 ||
                !code.All(char.IsAsciiDigit))
            {
                return ResultT<string>.Failure(
                    new Error(
                        "OTP.Invalid",
                        "Invalid or expired verification code.",
                        ErrorType.BadRequest));
            }

            var user = await FindUserAsync(
                emailOrPhoneNumber,
                cancellationToken);

            if (user is null || !user.EmailConfirmed)
            {
                return ResultT<string>.Failure(
                    new Error(
                        "OTP.Invalid",
                        "Invalid or expired verification code.",
                        ErrorType.BadRequest));
            }

            var otpHash = _otpCode.ComputeDigest(
                user.Id,
                code,
                OtpPurpose.PasswordReset);

            var isValid = await _otpStore.VerifyAndConsumeAsync(
                user.Id,
                OtpPurpose.PasswordReset,
                otpHash,
                maxFailedAttempts: 5,
                cancellationToken);

            if (isValid != OtpVerificationResult.Success)
            {
                return ResultT<string>.Failure(
                    new Error(
                        "OTP.Invalid",
                        "Invalid or expired verification code.",
                        ErrorType.BadRequest));
            }

            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(
                user);

            var resetTokenHash = _otpCode.ComputeDigest(
                user.Id,
                resetToken,
                OtpPurpose.PasswordResetToken);

            var stored = await _otpStore.TryStoreTemporarySecretAsync(
                user.Id,
                OtpPurpose.PasswordResetToken,
                resetTokenHash,
                TimeSpan.FromMinutes(10),
                cancellationToken);

            if (!stored)
            {
                return ResultT<string>.Failure(
                    new Error(
                        "ResetPassword.OperationInProgress",
                        "A password reset operation is already in progress. " +
                        "Please try again later.",
                        ErrorType.BadRequest));
            }

            return ResultT<string>.Success(resetToken);
        }

        public async Task<ResultT<bool>> ResetPasswordAsync(
            string emailOrPhoneNumber,
            string resetToken,
            string newPassword,
            string confirmPassword,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(emailOrPhoneNumber) ||
                string.IsNullOrWhiteSpace(resetToken) ||
                string.IsNullOrWhiteSpace(newPassword) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                return ResultT<bool>.Failure(
                    new Error(
                        "ResetPassword.BadRequest",
                        "All fields are required.",
                        ErrorType.BadRequest));
            }

            if (!string.Equals(
                newPassword,
                confirmPassword,
                StringComparison.Ordinal))
            {
                return ResultT<bool>.Failure(
                    new Error(
                        "ResetPassword.PasswordMismatch",
                        "Password and confirmation password do not match.",
                        ErrorType.BadRequest));
            }

            emailOrPhoneNumber = emailOrPhoneNumber.Trim();

            var user = await FindUserAsync(
                emailOrPhoneNumber,
                cancellationToken);

            if (user is null || !user.EmailConfirmed)
            {
                return InvalidResetRequest();
            }

            var resetTokenHash = _otpCode.ComputeDigest(
                user.Id,
                resetToken,
                OtpPurpose.PasswordResetToken);

            var operationId = Guid.NewGuid().ToString("N");

            var reserved = await _otpStore.TryReserveSecretAsync(
                user.Id,
                OtpPurpose.PasswordResetToken,
                resetTokenHash,
                operationId,
                cancellationToken);

            if (!reserved)
            {
                return InvalidResetRequest();
            }

            IdentityResult identityResult;

            try
            {
                identityResult = await _userManager.ResetPasswordAsync(
                    user,
                    resetToken,
                    newPassword);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Password reset outcome is uncertain for user {UserId}.",
                    user.Id);

                throw;
            }


            if (!identityResult.Succeeded)
            {
                await ReleaseReservationSafelyAsync(
                    user.Id,
                    resetTokenHash,
                    operationId);

                var errors = string.Join(
                    "; ",
                    identityResult.Errors.Select(x => x.Description));

                return ResultT<bool>.Failure(
                    new Error(
                        "ResetPassword.Failed",
                        errors,
                        ErrorType.BadRequest));
            }

            await CompleteReservationSafelyAsync(
                user.Id,
                operationId);

            return ResultT<bool>.Success(true);

        }

        private async Task ReleaseReservationSafelyAsync(
            Guid userId,
            string secretHash,
            string operationId)
        {
            using var cleanupCts =
                new CancellationTokenSource(TimeSpan.FromSeconds(5));

            try
            {
                var released =
                    await _otpStore.ReleaseSecretReservationAsync(
                        userId,
                        OtpPurpose.PasswordResetToken,
                        secretHash,
                        operationId,
                        cleanupCts.Token);

                if (!released)
                {
                    _logger.LogWarning(
                        "Could not release password reset reservation " +
                        "for user {UserId}.",
                        userId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to release password reset reservation " +
                    "for user {UserId}.",
                    userId);
            }
        }

        private async Task CompleteReservationSafelyAsync(
            Guid userId,
            string operationId)
        {
            using var cleanupCts =
                new CancellationTokenSource(TimeSpan.FromSeconds(5));

            try
            {
                var completed =
                    await _otpStore.CompleteSecretReservationAsync(
                        userId,
                        OtpPurpose.PasswordResetToken,
                        operationId,
                        cleanupCts.Token);

                if (!completed)
                {
                    _logger.LogCritical(
                        "Password changed successfully for user {UserId}, " +
                        "but Redis reservation could not be completed.",
                        userId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(
                    ex,
                    "Password changed successfully for user {UserId}, " +
                    "but Redis cleanup failed.",
                    userId);
            }
        }
    }
}
