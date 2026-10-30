using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Career;

namespace S2SBridge.Infrastructure.Persistence.Configurations.Career
{
    public class CareerTrackSkillConfiguration : IEntityTypeConfiguration<CareerTrackSkill>
    {
        public void Configure(EntityTypeBuilder<CareerTrackSkill> builder)
        {
            builder.ToTable("CareerTrackSkills");

            builder.HasKey(x => x.Id);

            builder.HasIndex(x => new
            {
                x.CareerTrackId,
                x.SkillId
            }).IsUnique();

            builder.Property(x => x.RequirementType)
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.HasOne(x => x.CareerTrack)
                .WithMany(x => x.CareerTrackSkills)
                .HasForeignKey(x => x.CareerTrackId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Skill)
                .WithMany(x => x.CareerTrackSkills)
                .HasForeignKey(x => x.SkillId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
