using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace S2SBridge.Application.CQRS.Authentication.Commands.VerifyEmail
{
    public sealed class VerifyEmailCommandValidator : AbstractValidator<VerifyEmailCommand>
    {
        public VerifyEmailCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
            RuleFor(x => x.OtpCode)
                .NotEmpty().WithMessage("OTP code is required.")
                .Matches("^[0-9]{6}$").WithMessage("OTP code must be 6 characters long.");
        }
    }
}
