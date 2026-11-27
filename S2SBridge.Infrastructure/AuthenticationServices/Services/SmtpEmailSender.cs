using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using S2SBridge.Application.Interfaces.Authentication;
using S2SBridge.Infrastructure.AuthenticationServices.Settings;


namespace S2SBridge.Infrastructure.AuthenticationServices.Services
{
    public sealed class SmtpEmailSender : IEmailSender
    {
        private readonly SmtpEmailOptions _options;

        public SmtpEmailSender(IOptions<SmtpEmailOptions> options)
        {
            _options = options.Value;
        }

        public async Task SendAsync(string toEmail,string subject,string body,CancellationToken cancellationToken = default)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(_options.SenderName,_options.SenderEmail));

            message.To.Add(MailboxAddress.Parse(toEmail));

            message.Subject = subject;

            message.Body = new TextPart("plain")
            {
                Text = body
            };

            using var client = new SmtpClient();

            await client.ConnectAsync(_options.Host, _options.Port,SecureSocketOptions.StartTls,cancellationToken);

            try
            {
                await client.AuthenticateAsync(_options.Username,_options.Password,cancellationToken);

                await client.SendAsync(message,cancellationToken);
            }
            finally
            {
                if (client.IsConnected)
                {
                    await client.DisconnectAsync(true,CancellationToken.None);
                }
            }
        }
    }
}