using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Student;

namespace S2SBridge.Infrastructure.Persistence.Configurations.Student
{
    public class StudentProfileConfiguration : IEntityTypeConfiguration<StudentProfile>
    {
        public void Configure(EntityTypeBuilder<StudentProfile> builder)
        {
            builder.ToTable("StudentProfiles");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.FullName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(s => s.Bio)
                .HasMaxLength(1000);

            builder.Property(s => s.ContactInfo)
                .HasMaxLength(200);

            builder.Property(s => s.ProfilePictureURL)
                .HasMaxLength(2048);

            builder.Property(s => s.CVFileURL)
                .HasMaxLength(2048);

            builder.Property(s => s.University)
                .HasMaxLength(200);

            builder.Property(s => s.Major)
                .HasMaxLength(150);

            builder.Property(s => s.AcademicLevel)
                .HasMaxLength(100);

            builder.Property(s => s.Status)
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.HasIndex(s => s.UserId)
                .IsUnique();

            builder.HasOne(x => x.SelectedCareerTrack)
                  .WithMany(x => x.SelectedByStudents)
                 .HasForeignKey(s => s.SelectedCareerTrackId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(s => s.Projects)
                .WithOne(p => p.StudentProfile)
                .HasForeignKey(p => p.StudentProfileId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(s => s.Links)
                .WithOne(l => l.StudentProfile)
                .HasForeignKey(l => l.StudentProfileId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(s => s.Certifications)
                .WithOne(c => c.StudentProfile)
                .HasForeignKey(c => c.StudentProfileId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(s => s.StudentSkills)
                .WithOne(ss => ss.StudentProfile)
                .HasForeignKey(ss => ss.StudentProfileId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
