using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Startup;

namespace S2SBridge.Infrastructure.Persistence.Configurations.Startup
{
    public class StartupIdeaConfiguration : IEntityTypeConfiguration<StartupIdea>
    {
        public void Configure(EntityTypeBuilder<StartupIdea> builder)
        {
            builder.ToTable("StartupIdeas");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.IdeaName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Description)
                .HasMaxLength(2000);

            builder.Property(x => x.TargetAudience)
                .HasMaxLength(500);

            builder.Property(x => x.Industry)
                .HasMaxLength(150);

            builder.Property(x => x.ProblemDescription)
                .HasMaxLength(3000);

            builder.Property(x => x.ProposedSolution)
                .HasMaxLength(3000);

            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.Property(x => x.VerificationStatus)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(x => x.FounderUserId);
        }
    }
}
