using System.Text.RegularExpressions;

namespace S2SBridge.Application.CQRS.Authentication.Commands.ValidateOtp
{
    public sealed class ValidateOtpValidator
        : AbstractValidator<ValidateOtpCommand>
    {
        public ValidateOtpValidator()
        {
            RuleFor(x => x.EmailOrPhoneNumber)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Email or phone number is required.")
                .MaximumLength(254)
                .WithMessage("Email or phone number is too long.")
                .Must(BeValidEmailOrPhoneNumber)
                .WithMessage("Please enter a valid email or phone number.");

            RuleFor(x => x.Code)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("OTP code is required.")
                .Length(6)
                .WithMessage("OTP code must be exactly 6 digits.")
                .Matches(@"\A[0-9]{6}\z")
                .WithMessage("OTP code must contain digits only.");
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