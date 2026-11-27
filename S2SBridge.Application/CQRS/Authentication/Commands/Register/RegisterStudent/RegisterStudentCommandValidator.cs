using FluentValidation;

namespace S2SBridge.Application.CQRS.Authentication.Commands.Register.RegisterStudent
{
    public sealed class RegisterStudentCommandValidator: AbstractValidator<RegisterStudentCommand>
    {
        public RegisterStudentCommandValidator()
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

            RuleFor(x => x.University)
                .NotEmpty()
                .WithMessage("University is required.")
                .MaximumLength(200)
                .WithMessage("University cannot exceed 200 characters.");

            RuleFor(x => x.Major)
                .NotEmpty()
                .WithMessage("Major is required.")
                .MaximumLength(150)
                .WithMessage("Major cannot exceed 150 characters.");
        }
    }
}
