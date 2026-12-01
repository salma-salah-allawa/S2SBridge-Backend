namespace S2SBridge.Application.CQRS.Authentication.Commands.ResetPassword
{
    public sealed class ResetPasswordHandler
        : IRequestHandler<ResetPasswordCommand, ResultT<bool>>
    {
        private readonly IPasswordRecoveryService _recoveryService;

        public ResetPasswordHandler(
            IPasswordRecoveryService recoveryService)
        {
            _recoveryService = recoveryService;
        }

        public Task<ResultT<bool>> Handle(
            ResetPasswordCommand request,
            CancellationToken cancellationToken)
        {
            return _recoveryService.ResetPasswordAsync(
                request.EmailOrPhoneNumber,
                request.ResetToken,
                request.NewPassword,
                request.ConfirmPassword,
                cancellationToken);
        }
    }
}