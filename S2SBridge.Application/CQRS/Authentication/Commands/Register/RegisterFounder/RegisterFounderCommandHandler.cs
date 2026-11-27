using MediatR;
using Microsoft.Extensions.Logging;
using S2SBridge.Application.Authentication.Enums;
using S2SBridge.Application.Common.Results;
using S2SBridge.Application.Interfaces.Authentication;

namespace S2SBridge.Application.CQRS.Authentication.Commands.Register.RegisterFounder
{
    public sealed class RegisterFounderCommandHandler: IRequestHandler<RegisterFounderCommand, ResultT<Guid>>
    {
        private readonly IAccountRegistrationService _accountRegistrationService;

        private readonly IEmailVerificationService _emailVerificationService;

        private readonly ILogger<RegisterFounderCommandHandler> _logger;

        public RegisterFounderCommandHandler(IAccountRegistrationService accountRegistrationService, IEmailVerificationService emailVerificationService, ILogger<RegisterFounderCommandHandler> logger)
        {
            _accountRegistrationService = accountRegistrationService;
            _emailVerificationService = emailVerificationService;
            _logger = logger;
        }

        public async Task<ResultT<Guid>> Handle(RegisterFounderCommand request,CancellationToken cancellationToken)
        {
            var result = await _accountRegistrationService.RegisterFounderAsync(request,cancellationToken);
            if (!result.IsSuccess)
                return result;

            var userId = result.Value;

            try
            {
                var issueResult = await _emailVerificationService.SendVerificationCodeAsync(userId,request.Email.Trim(),cancellationToken);

                if (issueResult != OtpIssueResult.Success)
                {
                    _logger.LogWarning(
                        "Verification OTP was not issued for user {UserId}. Reason: {Reason}",
                        userId,
                        issueResult);
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError( ex, "Failed to send verification email for user {UserId}",userId);
            }

            return result;
        }
    }
}
