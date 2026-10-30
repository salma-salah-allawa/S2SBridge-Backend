using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Career;

namespace S2SBridge.Infrastructure.Persistence.Configurations.Career
{
    public class RoadmapStepConfiguration : IEntityTypeConfiguration<RoadmapStep>
    {
        public void Configure(EntityTypeBuilder<RoadmapStep> builder)
        {
            builder.ToTable("RoadmapSteps");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.TopicName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.HasOne(x => x.Roadmap)
                .WithMany(x => x.Steps)
                .HasForeignKey(x => x.RoadmapId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new
            {
                x.RoadmapId,
                x.StepOrder
            }).IsUnique();
        }
    }
}
