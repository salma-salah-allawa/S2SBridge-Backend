using S2SBridge.Domain.Common;
using S2SBridge.Domain.Entities.Career;

namespace S2SBridge.Domain.Entities.Team
{
    public class TeamRoleSkill:BaseEntity
    {
        public Guid TeamRoleId { get; set; }
        public Guid SkillId { get; set; }
        public TeamRole TeamRole { get; set; } = null!;
        public Skill Skill { get; set; } = null!;
    }
}