using S2SBridge.Domain.Common;
using S2SBridge.Domain.Entities.Student;
using S2SBridge.Domain.Entities.Team;

namespace S2SBridge.Domain.Entities.Career
{
    public class Skill:BaseEntity
    {
        public string SkillName { get; set; } = null!;
        public string? Category { get; set; }
        public string? Description { get; set; }
        public string? EscoUri { get; set; }
        public ICollection<StudentSkill> StudentSkills { get; set; }
            = new HashSet<StudentSkill>();
        public ICollection<CareerTrackSkill> CareerTrackSkills { get; set; }
            = new HashSet<CareerTrackSkill>();
        public ICollection<Assessment> Assessments { get; set; }
            = new HashSet<Assessment>();
        public ICollection<TeamRoleSkill> TeamRoleSkills { get; set; }
            = new HashSet<TeamRoleSkill>();
    }
}
