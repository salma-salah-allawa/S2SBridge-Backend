using S2SBridge.Domain.Common;

namespace S2SBridge.Domain.Entities.Student
{
    public class Project:BaseEntity
    {
        public Guid StudentProfileId { get; set; }
        public StudentProfile StudentProfile { get; set; } = null!;

        #region Project Information 
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string? ProjectURL { get; set; }
        #endregion
    }
}