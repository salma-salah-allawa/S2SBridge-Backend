using S2SBridge.Domain.Common;
using S2SBridge.Domain.Entities.Career;
using S2SBridge.Domain.Entities.Team;
using S2SBridge.Domain.Enums.Student;

namespace S2SBridge.Domain.Entities.Student
{
    public class StudentProfile :BaseEntity
    {
        public Guid UserId { get; set; }

        #region Personal information
        public string FullName { get; set; } = null!;
        public string? Bio { get; set; }
        public string? ContactInfo { get; set; }
        public string? ProfilePictureURL { get; set; }
        public string? CVFileURL { get; set; }
        #endregion

        #region Education information
        public string? University { get; set; }
        public string? Major { get; set; }
        public int? GraduationYear { get; set; }
        public string? AcademicLevel { get; set; }
        #endregion

        #region Profile status and performance
        public StudentProfileStatus Status { get; set; }
            = StudentProfileStatus.Incomplete;

        public double? OverallScore { get; set; }
        #endregion
        public Guid? SelectedCareerTrackId { get; set; }
        public CareerTrack? SelectedCareerTrack { get; set; }
        public ICollection<Project> Projects { get; set; }
            = new HashSet<Project>();
        public ICollection<StudentLink> Links { get; set; }
            = new HashSet<StudentLink>();
        public ICollection<StudentCertification> Certifications { get; set; }
            = new HashSet<StudentCertification>();
        public ICollection<StudentSkill> StudentSkills { get; set; }
            = new HashSet<StudentSkill>();
        public ICollection<Assessment> Assessments { get; set; }
            = new HashSet<Assessment>();
        public ICollection<Roadmap> Roadmaps { get; set; }
            = new HashSet<Roadmap>();
        public ICollection<TeamRoleStudent> TeamRoleStudents { get; set; }
            = new HashSet<TeamRoleStudent>();
        public ICollection<Invitation> Invitations { get; set; }
            = new HashSet<Invitation>();
    }
}
