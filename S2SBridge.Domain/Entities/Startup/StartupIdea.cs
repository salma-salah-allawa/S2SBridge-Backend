using S2SBridge.Domain.Common;
using S2SBridge.Domain.Entities.Team;
using S2SBridge.Domain.Enums.Startup;
using System;
using System.Collections.Generic;
using System.Text;

namespace S2SBridge.Domain.Entities.Startup
{
    public class StartupIdea:BaseEntity
    {
        public Guid FounderUserId { get; set; }

        public string IdeaName { get; set; } = null!;
        public string? Description { get; set; }
        public string? TargetAudience { get; set; }
        public string? Industry { get; set; }
        public string? ProblemDescription { get; set; }
        public string? ProposedSolution { get; set; }
        public StartupIdeaStatus Status { get; set; }
            = StartupIdeaStatus.Draft;
        public string VerificationStatus { get; set; } = null!;

        #region Navigation Properties
        public ICollection<StartupIdeaCompetitor> IdeaCompetitors { get; set; }
            = new HashSet<StartupIdeaCompetitor>();
        public ICollection<Challenge> Challenges { get; set; }
            = new HashSet<Challenge>();
        public ICollection<Feature> Features { get; set; }
            = new HashSet<Feature>();
        public ICollection<IdeaAnalysis> Analyses { get; set; }
            = new HashSet<IdeaAnalysis>();
        public StartupPlan? StartupPlan { get; set; }
        public ICollection<Invitation> Invitations { get; set; }
            = new HashSet<Invitation>();
        public TeamRequirement? TeamRequirement { get; set; }
        #endregion
    }
}
