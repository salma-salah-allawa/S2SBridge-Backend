using System;
using System.Collections.Generic;
using System.Text;

namespace S2SBridge.Application.Interfaces.Authentication
{
    public interface IEmailSender
    {
        Task SendAsync(string toEmail,string subject,string body,CancellationToken cancellationToken = default);
    }
}
