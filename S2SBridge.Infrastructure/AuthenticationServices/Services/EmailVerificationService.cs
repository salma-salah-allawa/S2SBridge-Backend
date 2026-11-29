using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using S2SBridge.Application.Authentication.Enums;
using S2SBridge.Application.Authentication.Settings;
using S2SBridge.Application.Common.Results;
using S2SBridge.Application.Interfaces.Authentication;
using S2SBridge.Infrastructure.Identity;

namespace S2SBridge.Infrastructure.AuthenticationServices.Services
{
    public class EmailVerificationService : IEmailVerificationService
    {
        private readonly IOtpCodeService _otpCodeService;
        private readonly IOtpStore _otpStore;
        private readonly IEmailSender _emailSender;
        private readonly EmailVerificationOptions _options;
        private readonly UserManager<ApplicationUser> _userManager;

        public EmailVerificationService(IOtpCodeService otpCodeService, IOtpStore otpStore, IEmailSender emailSender, IOptions<EmailVerificationOptions> options, UserManager<ApplicationUser> userManager)
        {
            _otpCodeService = otpCodeService;
            _otpStore = otpStore;
            _emailSender = emailSender;
            _options = options.Value;
            _userManager = userManager;
        }
        public async Task<OtpIssueResult> SendVerificationCodeAsync(Guid userId, string email, CancellationToken cancellationToken = default)
        {
            var code = _otpCodeService.GenerateCode();

            var otpDigest = _otpCodeService.ComputeDigest(userId, code, OtpPurpose.EmailVerification);

            var expirationTime = TimeSpan.FromMinutes(_options.ExpirationMinutes);

            var issueResult = await _otpStore.TryIssueAsync(
                userId,
                OtpPurpose.EmailVerification,
                otpDigest,
                TimeSpan.FromMinutes(5),
                TimeSpan.FromSeconds(60),
                5,
                TimeSpan.FromMinutes(60),
                cancellationToken);
            if (issueResult != OtpIssueResult.Success)
                return issueResult;

            var subject = "S2SBridge - Verify your email";

            var body =
                $"Your verification code is: {code}\n\n" +
                $"This code expires in " +
                $"{_options.ExpirationMinutes} minutes.\n\n" +
                "If you did not request this code, " +
                "you can ignore this email.";

            await _emailSender.SendAsync(email,subject,body,cancellationToken);
            return OtpIssueResult.Success;
        }

        public async Task<Result> VerifyEmailAsync(string email, string otpCode, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByEmailAsync(email.Trim());

            if (user is null)
            {
                return Result.Failure(
                    new Error("EmailVerification.InvalidCode","Invalid or expired verification code.",ErrorType.BadRequest));
            }
            if (user.EmailConfirmed)
                return Result.Success();

            var otpDigest = _otpCodeService.ComputeDigest(user.Id,otpCode, OtpPurpose.EmailVerification);

            var verificationResult = await _otpStore.VerifyAndConsumeAsync(
                user.Id,
                OtpPurpose.EmailVerification,
                otpDigest,
                _options.MaxFailedAttempts,
                cancellationToken);

            switch (verificationResult)
            {
                case OtpVerificationResult.InvalidCode:
                    return Result.Failure(
                        new Error(
                            "EmailVerification.InvalidCode",
                            "Invalid verification code.",
                            ErrorType.BadRequest));

                case OtpVerificationResult.ExpiredOrNotFound:
                    return Result.Failure(
                        new Error(
                            "EmailVerification.ExpiredCode",
                            "Verification code expired. Request a new code.",
                            ErrorType.BadRequest));

                case OtpVerificationResult.TooManyAttempts:
                    return Result.Failure(
                        new Error(
                            "EmailVerification.TooManyAttempts",
                            "Too many failed attempts. Request a new code.",
                            ErrorType.BadRequest));

                case OtpVerificationResult.Success:
                    break;

                default:
                    return Result.Failure(
                        new Error(
                            "EmailVerification.Failed",
                            "Email verification failed.",
                            ErrorType.Failure));
            }
            user.EmailConfirmed = true;

            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                return Result.Failure(
                    new Error(
                        "EmailVerification.UpdateFailed",
                        "Unable to confirm email. Request a new code.",
                        ErrorType.Failure));
            }

            return Result.Success();
        }
        public async Task<Result> ResendVerificationOtpAsync(string email,CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByEmailAsync(
                email.Trim());

            if (user is null || user.EmailConfirmed)
                return Result.Success();

            await SendVerificationCodeAsync(
                user.Id,
                user.Email!,
                cancellationToken);

            return Result.Success();
        }
    }
}
