using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Career;

namespace S2SBridge.Infrastructure.Persistence.Configurations.Career
{
    public class RoadmapStepResourceConfiguration : IEntityTypeConfiguration<RoadmapStepResource>
    {
        public void Configure(EntityTypeBuilder<RoadmapStepResource> builder)
        {
            builder.ToTable("RoadmapStepResources");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.CompletionStatus)
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.HasIndex(x => new
            {
                x.RoadmapStepId,
                x.LearningResourceId
            }).IsUnique();

            builder.HasOne(x => x.RoadmapStep)
                .WithMany(x => x.StepResources)
                .HasForeignKey(x => x.RoadmapStepId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.LearningResource)
                .WithMany(x => x.StepResources)
                .HasForeignKey(x => x.LearningResourceId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
