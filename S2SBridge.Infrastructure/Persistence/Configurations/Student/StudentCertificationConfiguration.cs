using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Student;


namespace S2SBridge.Infrastructure.Persistence.Configurations.Student
{
    public class StudentCertificationConfiguration : IEntityTypeConfiguration<StudentCertification>
    {
        public void Configure(EntityTypeBuilder<StudentCertification> builder)
        {
            builder.ToTable("StudentCertifications");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.CertificateName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Credential)
                .HasMaxLength(2048);

            builder.HasOne(x => x.StudentProfile)
                .WithMany(x => x.Certifications)
                .HasForeignKey(x => x.StudentProfileId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
