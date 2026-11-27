using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace S2SBridge.Application.CQRS.Authentication.Commands.Register.RegisterFounder
{
    public sealed class RegisterFounderCommandValidator
       : AbstractValidator<RegisterFounderCommand>
    {
        public RegisterFounderCommandValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty()
                .WithMessage("Full name is required.")
                .MaximumLength(100)
                .WithMessage("Full name cannot exceed 100 characters.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email is required.")
                .EmailAddress()
                .WithMessage("Invalid email address.");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Password is required.");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty()
                .WithMessage("Confirm password is required.")
                .Equal(x => x.Password)
                .WithMessage("Passwords do not match.");
        }
    }
}
