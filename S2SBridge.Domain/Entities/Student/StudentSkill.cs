using S2SBridge.Domain.Common;
using S2SBridge.Domain.Entities.Career;

namespace S2SBridge.Domain.Entities.Student
{
    public class StudentSkill:BaseEntity
    {
        public Guid StudentProfileId { get; set; }
        public Guid SkillId { get; set; }
        public double? VerifiedScore { get; set; }
        public bool IsVerified { get; set; } = false;
        public decimal ProficiencyScore { get; set; } = 0m;
        public StudentProfile StudentProfile { get; set; } = null!;
        public Skill Skill { get; set; } = null!;
    }
}
