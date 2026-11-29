using System.Text.RegularExpressions;

namespace S2SBridge.Application.CQRS.Authentication.Commands.ResetPassword
{
    public sealed class ResetPasswordValidator
        : AbstractValidator<ResetPasswordCommand>
    {
        public ResetPasswordValidator()
        {
            RuleFor(x => x.EmailOrPhoneNumber)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Email or phone number is required.")
                .MaximumLength(254)
                .WithMessage("Email or phone number is too long.")
                .Must(BeValidEmailOrPhoneNumber)
                .WithMessage("Please enter a valid email or phone number.");

            RuleFor(x => x.ResetToken)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Reset token is required.")
                .MaximumLength(4096)
                .WithMessage("Invalid reset token.");

            RuleFor(x => x.NewPassword)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("New password is required.")
                .MaximumLength(128)
                .WithMessage("Password must not exceed 128 characters.");

            RuleFor(x => x.ConfirmPassword)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Confirm password is required.")
                .Equal(x => x.NewPassword)
                .WithMessage("Passwords do not match.");
        }

        private static bool BeValidEmailOrPhoneNumber(string value)
        {
            value = value.Trim();

            if (value.Contains('@'))
            {
                return Regex.IsMatch(
                    value,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            }

            return Regex.IsMatch(
                value,
                @"^\+?[0-9]{7,15}$");
        }
    }
}