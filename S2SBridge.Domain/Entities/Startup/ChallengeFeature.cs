using S2SBridge.Domain.Common;

namespace S2SBridge.Domain.Entities.Startup
{
    public class ChallengeFeature:BaseEntity
    {
        public Guid ChallengeId { get; set; }
        public Guid FeatureId { get; set; }
        public Challenge Challenge { get; set; } = null!;
        public Feature Feature { get; set; } = null!;
    }
}