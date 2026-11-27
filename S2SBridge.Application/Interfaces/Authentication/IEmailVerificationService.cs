using S2SBridge.Application.Authentication.Enums;
using S2SBridge.Application.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace S2SBridge.Application.Interfaces.Authentication
{
    public interface IEmailVerificationService
    {
        Task<OtpIssueResult> SendVerificationCodeAsync(Guid userId, string email, CancellationToken cancellationToken=default);
        Task<Result> VerifyEmailAsync(string email,string otpCode,CancellationToken cancellationToken = default);
        Task<Result> ResendVerificationOtpAsync(string email, CancellationToken cancellationToken = default);
    }
}
