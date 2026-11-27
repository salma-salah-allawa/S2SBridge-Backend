namespace S2SBridge.Infrastructure.Identity
{
    public sealed class RefreshToken
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid UserId { get; set; }

        public ApplicationUser User { get; set; } = null!;

        public string TokenHash { get; set; } = null!;

        public Guid FamilyId { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public DateTime ExpiresAtUtc { get; set; }

        public DateTime? RevokedAtUtc { get; set; }

        public Guid? ReplacedByTokenId { get; set; }

        public byte[] RowVersion { get; set; } = null!;

        public bool IsExpired =>
            DateTime.UtcNow >= ExpiresAtUtc;

        public bool IsRevoked =>
            RevokedAtUtc.HasValue;

        public bool IsActive =>
            !IsExpired && !IsRevoked;
    }
}