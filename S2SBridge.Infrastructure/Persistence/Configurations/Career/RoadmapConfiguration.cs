using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Career;

namespace S2SBridge.Infrastructure.Persistence.Configurations.Career
{
    public class RoadmapConfiguration : IEntityTypeConfiguration<Roadmap>
    {
        public void Configure(EntityTypeBuilder<Roadmap> builder)
        {
            builder.ToTable("Roadmaps");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.HasOne(x => x.StudentProfile)
                .WithMany(x => x.Roadmaps)
                .HasForeignKey(x => x.StudentProfileId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.CareerTrack)
                .WithMany(x => x.Roadmaps)
                .HasForeignKey(x => x.CareerTrackId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new
            {
                x.StudentProfileId,
                x.CareerTrackId
            });
        }
    }
}
