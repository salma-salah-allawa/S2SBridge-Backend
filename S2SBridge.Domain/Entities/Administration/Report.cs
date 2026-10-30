using S2SBridge.Domain.Common;
using S2SBridge.Domain.Enums.Administration;

namespace S2SBridge.Domain.Entities.Administration
{
    public class Report:BaseEntity
    {
        public Guid ReporterUserId { get; set; }
        public Guid? AdminUserId { get; set; }
        public string Description { get; set; } = null!;
        public ReportStatus Status { get; set; }
            = ReportStatus.Pending;
        public DateTime CreatedDate { get; set; }
        public string? Resolution { get; set; }

    }
}
