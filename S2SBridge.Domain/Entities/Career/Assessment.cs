using S2SBridge.Domain.Common;
using S2SBridge.Domain.Entities.Student;
using S2SBridge.Domain.Enums.Career;
using System;
using System.Collections.Generic;
using System.Text;

namespace S2SBridge.Domain.Entities.Career
{
    public class Assessment:BaseEntity
    {
        public Guid StudentProfileId { get; set; }
        public Guid? SkillId { get; set; }
        public Guid? CareerTrackId { get; set; }
        public DateTime AssessmentDate { get; set; }
        public double Score { get; set; }
        public AssessmentType Type { get; set; }
        public StudentProfile StudentProfile { get; set; } = null!;
        public Skill? Skill { get; set; }
        public CareerTrack? CareerTrack { get; set; }
    }
}
