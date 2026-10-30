using S2SBridge.Domain.Common;

namespace S2SBridge.Domain.Entities.Student
{
    public class StudentLink:BaseEntity
    {
        public Guid StudentProfileId { get; set; }
        public StudentProfile StudentProfile { get; set; } = null!;

        #region Link Information
        public string URL { get; set; } = null!;
        public string LinkType { get; set; } = null!;
        public string? Description { get; set; }
        #endregion
    }
}