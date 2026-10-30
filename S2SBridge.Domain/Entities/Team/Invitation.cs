using S2SBridge.Domain.Common;
using S2SBridge.Domain.Entities.Startup;
using S2SBridge.Domain.Entities.Student;
using S2SBridge.Domain.Enums.Team;
using System;
using System.Collections.Generic;
using System.Text;

namespace S2SBridge.Domain.Entities.Team
{
    public class Invitation:BaseEntity
    {
        public Guid StartupIdeaId { get; set; }
        public Guid StudentProfileId { get; set; }
        public Guid TeamRoleId { get; set; }
        public InvitationStatus Status { get; set; }
           = InvitationStatus.Pending;
        public StartupIdea StartupIdea { get; set; } = null!;
        public StudentProfile StudentProfile { get; set; } = null!;
        public TeamRole TeamRole { get; set; } = null!;
    }
}
