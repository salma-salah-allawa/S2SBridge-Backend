namespace S2SBridge.Infrastructure.BackgroundJobs
{
    public sealed record EmailJobPayload(
        string Recipient,
        string Subject,
        string Body);
}
