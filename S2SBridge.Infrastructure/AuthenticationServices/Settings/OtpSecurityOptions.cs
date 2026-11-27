using System;
using System.Collections.Generic;
using System.Text;

namespace S2SBridge.Infrastructure.AuthenticationServices.Settings
{
    public sealed class OtpSecurityOptions
    {
        public const string SectionName = "OtpSecurity";
        public string HmacKey { get; set; } = string.Empty;
    }
}
