using S2SBridge.Domain.Common;
using S2SBridge.Domain.Entities.Career;

namespace S2SBridge.Domain.Entities.Team
{
    public class TeamRole:BaseEntity
    {
        public Guid TeamRequirementId { get; set; }
        public Guid CareerTrackId { get; set; }
        public string RoleName { get; set; } = null!;
        public string? Description { get; set; }
        public TeamRequirement TeamRequirement { get; set; } = null!;
        public int RequiredCount { get; set; } = 1;
        public CareerTrack CareerTrack { get; set; } = null!;
        public ICollection<TeamRoleSkill> TeamRoleSkills { get; set; }
            = new HashSet<TeamRoleSkill>();
        public ICollection<TeamRoleStudent> TeamRoleStudents { get; set; }
            = new HashSet<TeamRoleStudent>();
        public ICollection<Invitation> Invitations { get; set; }
           = new HashSet<Invitation>();
    }
}