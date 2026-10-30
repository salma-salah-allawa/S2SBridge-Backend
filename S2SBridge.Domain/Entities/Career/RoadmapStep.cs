using S2SBridge.Domain.Common;
using S2SBridge.Domain.Enums.Career;

namespace S2SBridge.Domain.Entities.Career
{
    public class RoadmapStep:BaseEntity
    {
        public Guid RoadmapId { get; set; }
        public string TopicName { get; set; } = null!;
        public int StepOrder { get; set; }
        public RoadmapStepStatus Status { get; set; }
            = RoadmapStepStatus.NotStarted;

        public DateTime? CompletedDate { get; set; }
        public Roadmap Roadmap { get; set; } = null!;
        public ICollection<RoadmapStepResource> StepResources { get; set; }
            = new HashSet<RoadmapStepResource>();
    }
}