using S2SBridge.Domain.Common;
using S2SBridge.Domain.Enums.Career;

namespace S2SBridge.Domain.Entities.Career
{
    public class RoadmapStepResource:BaseEntity
    {
        public Guid RoadmapStepId { get; set; }
        public Guid LearningResourceId { get; set; }
        public ResourceCompletionStatus CompletionStatus { get; set; }
            = ResourceCompletionStatus.NotStarted;
        public RoadmapStep RoadmapStep { get; set; } = null!;
        public LearningResource LearningResource { get; set; } = null!;
    }
}