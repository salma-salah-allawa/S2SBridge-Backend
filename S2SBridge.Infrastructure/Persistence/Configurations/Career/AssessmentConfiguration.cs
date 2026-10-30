using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Career;

namespace S2SBridge.Infrastructure.Persistence.Configurations.Career
{
    public class AssessmentConfiguration : IEntityTypeConfiguration<Assessment>
    {
        public void Configure(EntityTypeBuilder<Assessment> builder)
        {
            builder.ToTable("Assessments");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Type)
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.HasOne(x => x.StudentProfile)
                .WithMany(x => x.Assessments)
                .HasForeignKey(x => x.StudentProfileId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Skill)
                .WithMany(x => x.Assessments)
                .HasForeignKey(x => x.SkillId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.CareerTrack)
                .WithMany(x => x.Assessments)
                .HasForeignKey(x => x.CareerTrackId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new
            {
                x.StudentProfileId,
                x.AssessmentDate
            });
        }
    }
}
