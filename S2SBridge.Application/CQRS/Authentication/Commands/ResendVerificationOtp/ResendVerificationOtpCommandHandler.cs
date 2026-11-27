using MediatR;
using S2SBridge.Application.Common.Results;
using S2SBridge.Application.Interfaces.Authentication;
using System;
using System.Collections.Generic;
using System.Text;

namespace S2SBridge.Application.CQRS.Authentication.Commands.ResendVerificationOtp
{
    public sealed class ResendVerificationOtpCommandHandler: IRequestHandler<ResendVerificationOtpCommand, Result>
    {
        private readonly IEmailVerificationService
            _emailVerificationService;

        public ResendVerificationOtpCommandHandler(IEmailVerificationService emailVerificationService)
        {
            _emailVerificationService = emailVerificationService;
        }

        public async Task<Result> Handle(ResendVerificationOtpCommand request,CancellationToken cancellationToken)
        {
            return await _emailVerificationService.ResendVerificationOtpAsync(request.Email,cancellationToken);
        }
    }
}
