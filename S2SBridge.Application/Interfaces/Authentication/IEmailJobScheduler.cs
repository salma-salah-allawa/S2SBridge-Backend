namespace S2SBridge.Application.Interfaces.Authentication
{
    public interface IEmailJobScheduler
    {
        string EnqueueEmail(
            string recipient,
            string subject,
            string body);
    }
}
