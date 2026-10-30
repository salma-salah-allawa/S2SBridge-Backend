using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Startup;

namespace S2SBridge.Infrastructure.Persistence.Configurations.Startup
{
    public class StartupIdeaCompetitorConfiguration : IEntityTypeConfiguration<StartupIdeaCompetitor>
    {
        public void Configure(
            EntityTypeBuilder<StartupIdeaCompetitor> builder)
        {
            builder.ToTable("StartupIdeaCompetitors");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.CompetitorType)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(x => new
            {
                x.StartupIdeaId,
                x.CompetitorId
            }).IsUnique();

            builder.HasOne(x => x.StartupIdea)
                .WithMany(x => x.IdeaCompetitors)
                .HasForeignKey(x => x.StartupIdeaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Competitor)
                .WithMany(x => x.IdeaCompetitors)
                .HasForeignKey(x => x.CompetitorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
