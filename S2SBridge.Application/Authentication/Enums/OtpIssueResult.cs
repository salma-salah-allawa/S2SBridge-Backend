using System;
using System.Collections.Generic;
using System.Text;

namespace S2SBridge.Application.Authentication.Enums
{
    public enum OtpIssueResult
    {
        Success,
        CooldownActive,
        RateLimitExceeded
    }
}
