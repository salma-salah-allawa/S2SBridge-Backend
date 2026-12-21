using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Student;


namespace S2SBridge.Infrastructure.Persistence.Configurations.Student
{
    public class StudentSkillConfiguration : IEntityTypeConfiguration<StudentSkill>
    {
        public void Configure(EntityTypeBuilder<StudentSkill> builder)
        {
            builder.ToTable("StudentSkills");

            builder.HasKey(x => x.Id);

            builder.HasIndex(x => new
            {
                x.StudentProfileId,
                x.SkillId
            }).IsUnique();

            builder.HasOne(x => x.StudentProfile)
                .WithMany(x => x.StudentSkills)
                .HasForeignKey(x => x.StudentProfileId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Skill)
                .WithMany(x => x.StudentSkills)
                .HasForeignKey(x => x.SkillId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.IsVerified)
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(x => x.ProficiencyScore)
                .HasPrecision(5, 2)
                .HasDefaultValue(0m)
                .IsRequired();
        }
    }
}
