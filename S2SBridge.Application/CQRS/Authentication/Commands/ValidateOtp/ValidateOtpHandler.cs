namespace S2SBridge.Application.CQRS.Authentication.Commands.ValidateOtp
{
    public class ValidateOtpHandler : IRequestHandler<ValidateOtpCommand, ResultT<string>>
    {
        private readonly IPasswordRecoveryService _recoveryService;

        public ValidateOtpHandler(IPasswordRecoveryService recoveryService)
        {
            _recoveryService = recoveryService;
        }
        public Task<ResultT<string>> Handle(ValidateOtpCommand request, CancellationToken cancellationToken)
        {
            return _recoveryService
                .ValidateOtpAsync(request.EmailOrPhoneNumber, request.Code);
        }
    }
}
