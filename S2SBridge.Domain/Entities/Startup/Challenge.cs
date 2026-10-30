using S2SBridge.Domain.Common;

namespace S2SBridge.Domain.Entities.Startup
{
    public class Challenge:BaseEntity
    {
        public Guid StartupIdeaId { get; set; }
        public string Description { get; set; } = null!;
        public StartupIdea StartupIdea { get; set; } = null!;
        public ICollection<ChallengeFeature> ChallengeFeatures { get; set; }
            = new HashSet<ChallengeFeature>();
    }
}