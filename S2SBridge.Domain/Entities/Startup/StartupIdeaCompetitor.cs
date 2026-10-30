using S2SBridge.Domain.Common;

namespace S2SBridge.Domain.Entities.Startup
{
    public class StartupIdeaCompetitor:BaseEntity
    {
        public Guid StartupIdeaId { get; set; }
        public Guid CompetitorId { get; set; }
        public string CompetitorType { get; set; } = null!;
        public StartupIdea StartupIdea { get; set; } = null!;
        public Competitor Competitor { get; set; } = null!;
    }
}