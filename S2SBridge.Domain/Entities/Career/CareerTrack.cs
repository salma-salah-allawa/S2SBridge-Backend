using S2SBridge.Domain.Common;
using S2SBridge.Domain.Entities.Student;
using S2SBridge.Domain.Entities.Team;

namespace S2SBridge.Domain.Entities.Career
{
    public class CareerTrack:BaseEntity
    {
        public string TrackName { get; set; } = null!;
        public string? Description { get; set; }
        public ICollection<CareerTrackSkill> CareerTrackSkills { get; set; }
            = new HashSet<CareerTrackSkill>();
        public ICollection<StudentProfile> SelectedByStudents { get; set; }
            = new HashSet<StudentProfile>();
        public ICollection<Assessment> Assessments { get; set; }
            = new HashSet<Assessment>();
        public ICollection<Roadmap> Roadmaps { get; set; }
            = new HashSet<Roadmap>();
        public ICollection<TeamRole> TeamRoles { get; set; }
            = new HashSet<TeamRole>();
    }
}
