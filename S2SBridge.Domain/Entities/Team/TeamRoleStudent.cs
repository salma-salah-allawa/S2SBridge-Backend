using S2SBridge.Domain.Common;
using S2SBridge.Domain.Entities.Student;

namespace S2SBridge.Domain.Entities.Team
{
    public class TeamRoleStudent:BaseEntity
    {
        public Guid TeamRoleId { get; set; }
        public Guid StudentProfileId { get; set; }
        public TeamRole TeamRole { get; set; } = null!;
        public StudentProfile StudentProfile { get; set; } = null!;
    }
}