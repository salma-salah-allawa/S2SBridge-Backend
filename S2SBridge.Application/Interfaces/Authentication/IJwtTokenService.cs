using System;
using System.Collections.Generic;

namespace S2SBridge.Application.Interfaces.Authentication
{
    public interface IJwtTokenService
    {
        int AccessTokenExpirationSeconds { get; }

        string GenerateAccessToken(
            Guid userId,
            string email,
            IList<string> roles);
    }
}