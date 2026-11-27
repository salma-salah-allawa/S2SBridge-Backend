
namespace S2SBridge.Infrastructure.AuthenticationServices.Settings
{
    public sealed class SmtpEmailOptions
    {
        public const string SectionName = "SmtpEmail";

        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 587;
        public string SenderEmail { get; set; } = string.Empty;
        public string SenderName { get; set; } = "S2S Bridge WebSite";
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
