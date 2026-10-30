using S2SBridge.Domain.Common;
using S2SBridge.Domain.Enums.Career;

namespace S2SBridge.Domain.Entities.Career
{
    public class CareerTrackSkill:BaseEntity
    {
        public Guid CareerTrackId { get; set; }
        public Guid SkillId { get; set; }

        public RequirementType RequirementType { get; set; }

        public CareerTrack CareerTrack { get; set; } = null!;
        public Skill Skill { get; set; } = null!;
    }
}