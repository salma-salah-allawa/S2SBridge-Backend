using S2SBridge.Domain.Common;

namespace S2SBridge.Domain.Entities.Student
{
    public class StudentCertification: BaseEntity
    {
        public Guid StudentProfileId { get; set; }
        public StudentProfile StudentProfile { get; set; } = null!;

        #region Certification Information
        public string CertificateName { get; set; } = null!;
        public string? Credential { get; set; }
        #endregion
    }
}