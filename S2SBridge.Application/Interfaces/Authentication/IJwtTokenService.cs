using System;
using System.Collections.Generic;
using System.Text;

namespace S2SBridge.Application.Interfaces.Authentication
{
    public interface IJwtTokenService
    {
        string GenerateAccessToken(
            Guid userId,
            string email,
            IList<string> roles);
    }
}
