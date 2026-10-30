using S2SBridge.Domain.Common;
using S2SBridge.Domain.Enums.Career;
using System;
using System.Collections.Generic;
using System.Text;

namespace S2SBridge.Domain.Entities.Career
{
    public class LearningResource:BaseEntity
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string URL { get; set; } = null!;
        public LearningResourceType Type { get; set; }
        public decimal? Price { get; set; }
        public int? Duration { get; set; }
        public ICollection<RoadmapStepResource> StepResources { get; set; }
            = new HashSet<RoadmapStepResource>();
    }
}
