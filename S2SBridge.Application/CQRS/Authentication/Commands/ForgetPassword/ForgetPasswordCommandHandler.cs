namespace S2SBridge.Application.CQRS.Authentication.Commands.ForgetPassword
{
    public sealed class ForgetPasswordCommandHandler
        : IRequestHandler<ForgetPasswordCommand, ResultT<bool>>
    {
        private readonly IPasswordRecoveryService _recoveryService;

        public ForgetPasswordCommandHandler(
            IPasswordRecoveryService recoveryService)
        {
            _recoveryService = recoveryService;
        }

        public Task<ResultT<bool>> Handle(
            ForgetPasswordCommand request,
            CancellationToken cancellationToken)
        {
            return _recoveryService.ForgotPasswordAsync(
                request.EmailOrPhoneNumber,
                cancellationToken);
        }
    }
}