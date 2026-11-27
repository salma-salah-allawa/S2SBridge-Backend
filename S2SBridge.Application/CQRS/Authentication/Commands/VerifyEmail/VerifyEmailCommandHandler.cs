using MediatR;
using S2SBridge.Application.Common.Results;
using S2SBridge.Application.Interfaces.Authentication;
using System;
using System.Collections.Generic;
using System.Text;

namespace S2SBridge.Application.CQRS.Authentication.Commands.VerifyEmail
{
    public sealed class VerifyEmailCommandHandler : IRequestHandler<VerifyEmailCommand, Result>
    {
        private readonly IEmailVerificationService _emailVerificationService;
        public VerifyEmailCommandHandler(IEmailVerificationService emailVerificationService)
        {
            _emailVerificationService = emailVerificationService;
        }
        public async Task<Result> Handle(VerifyEmailCommand request, CancellationToken cancellationToken)
        {
            return await _emailVerificationService.VerifyEmailAsync(request.Email, request.OtpCode, cancellationToken);
        }
    }
}
