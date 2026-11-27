using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace S2SBridge.Application.CQRS.Authentication.Commands.ResendVerificationOtp
{
    public sealed class ResendVerificationOtpCommandValidator: AbstractValidator<ResendVerificationOtpCommand>
    {
        public ResendVerificationOtpCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email is required.")
                .EmailAddress()
                .WithMessage("Invalid email address.");
        }
    }
}
