using S2SBridge.Domain.Common;
using S2SBridge.Domain.Enums.Startup;

namespace S2SBridge.Domain.Entities.Startup
{
    public class Feature:BaseEntity
    {
        public Guid StartupIdeaId { get; set; }
        public string FeatureName { get; set; } = null!;
        public string? Description { get; set; }
        public string Source { get; set; } = null!;
        public FeaturePriority Priority { get; set; }
        public FeatureDecisionStatus DecisionStatus { get; set; }
            = FeatureDecisionStatus.Pending;
        public double? UniquenessScore { get; set; }
        public StartupIdea StartupIdea { get; set; } = null!;
        public ICollection<ChallengeFeature> ChallengeFeatures { get; set; }
            = new HashSet<ChallengeFeature>();
    }
}