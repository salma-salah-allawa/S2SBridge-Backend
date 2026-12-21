using Microsoft.EntityFrameworkCore;
using S2SBridge.Domain.Entities.Administration;
using S2SBridge.Domain.Entities.Career;
using S2SBridge.Domain.Entities.Startup;
using S2SBridge.Domain.Entities.Student;
using S2SBridge.Domain.Entities.Team;
using System;
using System.Collections.Generic;
using System.Text;

namespace S2SBridge.Infrastructure.Persistence
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {
        }
        #region Administration
        public DbSet<Report> Reports => Set<Report>();
        #endregion

        #region Career
        public DbSet<Assessment> Assessments => Set<Assessment>();
        public DbSet<CareerTrack> CareerTracks => Set<CareerTrack>();
        public DbSet<CareerTrackSkill> CareerTrackSkills => Set<CareerTrackSkill>();
        public DbSet<LearningResource> LearningResources => Set<LearningResource>();
        public DbSet<Roadmap> Roadmaps => Set<Roadmap>();
        public DbSet<RoadmapStep> RoadmapSteps => Set<RoadmapStep>();
        public DbSet<RoadmapStepResource> RoadmapStepResources => Set<RoadmapStepResource>();
        public DbSet<Skill> Skills => Set<Skill>();
        #endregion

        #region Startup
        public DbSet<Challenge> Challenges => Set<Challenge>();
        public DbSet<ChallengeFeature> ChallengeFeatures => Set<ChallengeFeature>();
        public DbSet<Competitor> Competitors => Set<Competitor>();
        public DbSet<Feature> Features => Set<Feature>();
        public DbSet<IdeaAnalysis> IdeaAnalyses => Set<IdeaAnalysis>();
        public DbSet<StartupIdea> StartupIdeas => Set<StartupIdea>();
        public DbSet<StartupIdeaCompetitor> StartupIdeaCompetitors => Set<StartupIdeaCompetitor>();
        public DbSet<StartupPlan> StartupPlans => Set<StartupPlan>();
        #endregion

        #region Student
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<StudentCertification> StudentCertifications => Set<StudentCertification>();
        public DbSet<StudentLink> StudentLinks => Set<StudentLink>();
        public DbSet<StudentProfile> StudentProfiles => Set<StudentProfile>();
        public DbSet<StudentSkill> StudentSkills => Set<StudentSkill>();
        #endregion

        #region Team
        public DbSet<Invitation> Invitations => Set<Invitation>();
        public DbSet<TeamRequirement> TeamRequirements => Set<TeamRequirement>();
        public DbSet<TeamRole> TeamRoles => Set<TeamRole>();
        public DbSet<TeamRoleSkill> TeamRoleSkills => Set<TeamRoleSkill>();
        public DbSet<TeamRoleStudent> TeamRoleStudents => Set<TeamRoleStudent>();
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly,type => type.Namespace?
            .StartsWith("S2SBridge.Infrastructure.Persistence.Configurations.",StringComparison.Ordinal) == true);
        }
    }
}
