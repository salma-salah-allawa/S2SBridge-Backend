using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Startup;

namespace S2SBridge.Infrastructure.Persistence.Configurations.Startup
{
    public class IdeaAnalysisConfiguration : IEntityTypeConfiguration<IdeaAnalysis>
    {
        public void Configure(EntityTypeBuilder<IdeaAnalysis> builder)
        {
            builder.ToTable("IdeaAnalyses");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.RiskLevel)
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.HasOne(x => x.StartupIdea)
                .WithMany(x => x.Analyses)
                .HasForeignKey(x => x.StartupIdeaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new
            {
                x.StartupIdeaId,
                x.AnalysisDate
            });
        }
    }
}
