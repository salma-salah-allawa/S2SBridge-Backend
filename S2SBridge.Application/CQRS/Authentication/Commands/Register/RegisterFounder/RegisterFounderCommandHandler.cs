using MediatR;
using S2SBridge.Application.Common.Results;
using S2SBridge.Application.Interfaces.Authentication;

namespace S2SBridge.Application.CQRS.Authentication.Commands.Register.RegisterFounder
{
    public sealed class RegisterFounderCommandHandler: IRequestHandler<RegisterFounderCommand, ResultT<Guid>>
    {
        private readonly IAccountRegistrationService _accountRegistrationService;

        public RegisterFounderCommandHandler(IAccountRegistrationService accountRegistrationService)
        {
            _accountRegistrationService = accountRegistrationService;
        }

        public async Task<ResultT<Guid>> Handle(RegisterFounderCommand request,CancellationToken cancellationToken)
        {
            return await _accountRegistrationService.RegisterFounderAsync(request,cancellationToken);
        }
    }
}
