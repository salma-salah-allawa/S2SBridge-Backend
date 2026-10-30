using S2SBridge.Domain.Common;
using S2SBridge.Domain.Enums.Startup;

namespace S2SBridge.Domain.Entities.Startup
{
    public class IdeaAnalysis:BaseEntity
    {
        public Guid StartupIdeaId { get; set; }
        public DateTime AnalysisDate { get; set; }
        public double? ViabilityScore { get; set; }
        public double? CustomerNeedScore { get; set; }
        public RiskLevel? RiskLevel { get; set; }
        public StartupIdea StartupIdea { get; set; } = null!;
    }
}