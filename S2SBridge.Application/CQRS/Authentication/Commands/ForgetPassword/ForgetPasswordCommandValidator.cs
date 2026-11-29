
namespace S2SBridge.Application.CQRS.Authentication.Commands.ForgetPassword
{
    public sealed class ForgetPasswordCommandValidator
        : AbstractValidator<ForgetPasswordCommand>
    {
        public ForgetPasswordCommandValidator()
        {
            RuleFor(x => x.EmailOrPhoneNumber)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Email or phone number is required.")
                .MaximumLength(254)
                .WithMessage("Email or phone number is too long.")
                .Must(BeValidEmailOrPhoneNumber)
                .WithMessage("Please enter a valid email or phone number.");
        }

        private static bool BeValidEmailOrPhoneNumber(string value)
        {
            value = value.Trim();

            if (value.Contains('@'))
            {
                return System.Text.RegularExpressions.Regex.IsMatch(
                    value,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            }

            return System.Text.RegularExpressions.Regex.IsMatch(
                value,
                @"^\+?[0-9]{7,15}$");
        }
    }
}