using S2SBridge.Domain.Common;
using S2SBridge.Domain.Entities.Student;
using S2SBridge.Domain.Enums.Career;
using System;
using System.Collections.Generic;
using System.Text;

namespace S2SBridge.Domain.Entities.Career
{
    public class Roadmap:BaseEntity
    {
        public Guid StudentProfileId { get; set; }
        public Guid CareerTrackId { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? EstimatedDuration { get; set; }
        public RoadmapStatus Status { get; set; }
            = RoadmapStatus.NotStarted;
        public StudentProfile StudentProfile { get; set; } = null!;
        public CareerTrack CareerTrack { get; set; } = null!;
        public ICollection<RoadmapStep> Steps { get; set; }
            = new HashSet<RoadmapStep>();
    }
}
