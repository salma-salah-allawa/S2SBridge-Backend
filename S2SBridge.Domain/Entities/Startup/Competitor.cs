using S2SBridge.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace S2SBridge.Domain.Entities.Startup
{
    public class Competitor:BaseEntity
    {
        public string Name { get; set; } = null!;
        public string? WebsiteURL { get; set; }
        public ICollection<StartupIdeaCompetitor> IdeaCompetitors { get; set; }
            = new HashSet<StartupIdeaCompetitor>();
    }
}
