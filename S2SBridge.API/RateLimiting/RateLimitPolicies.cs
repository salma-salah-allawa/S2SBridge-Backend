namespace S2SBridge.API.RateLimiting
{
    public static class RateLimitPolicies
    {
        public const string Register = "register";
        public const string VerifyEmail = "verify-email";
        public const string ResendVerificationOtp = "resend-verification-otp";
        public const string ForgotPassword = "forgot-password";
        public const string ValidateResetOtp = "validate-reset-otp";
        public const string ResetPassword = "reset-password";
        public const string Login = "login";
        public const string RefreshToken = "refresh-token";
        public const string Logout = "logout";
    }
}
