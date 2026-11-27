namespace S2SBridge.Application.Authentication.Enums
{
    public enum OtpVerificationResult
    {
        Success,
        InvalidCode,
        ExpiredOrNotFound,
        TooManyAttempts
    }
}
