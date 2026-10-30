using S2SBridge.Domain.Common;
using S2SBridge.Domain.Entities.Team;

namespace S2SBridge.Domain.Entities.Startup
{
    public class StartupPlan:BaseEntity
    {
        public Guid StartupIdeaId { get; set; }
        public DateTime? StartDate { get; set; }
        public int? EstimatedDuration { get; set; }
        public decimal? BudgetLimit { get; set; }
        public string PlanContentJson { get; set; } = null!;
        public StartupIdea StartupIdea { get; set; } = null!;
    }
}