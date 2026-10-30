using S2SBridge.Domain.Common;
using S2SBridge.Domain.Entities.Startup;
using System;
using System.Collections.Generic;
using System.Text;

namespace S2SBridge.Domain.Entities.Team
{
    public class TeamRequirement:BaseEntity
    {
        public Guid StartupIdeaId { get; set; }
        public int TeamSize =>
            TeamRoles.Sum(role => role.RequiredCount);
        public StartupIdea StartupIdea { get; set; } = null!;
        public ICollection<TeamRole> TeamRoles { get; set; }
            = new HashSet<TeamRole>();
    }
}
