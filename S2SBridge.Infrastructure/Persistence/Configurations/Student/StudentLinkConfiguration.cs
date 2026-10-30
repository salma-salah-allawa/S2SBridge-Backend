using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Student;


namespace S2SBridge.Infrastructure.Persistence.Configurations.Student
{
    public class StudentLinkConfiguration : IEntityTypeConfiguration<StudentLink>
    {
        public void Configure(EntityTypeBuilder<StudentLink> builder)
        {
            builder.ToTable("StudentLinks");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.URL)
                .IsRequired()
                .HasMaxLength(2048);

            builder.Property(x => x.LinkType)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            builder.HasOne(x => x.StudentProfile)
                .WithMany(x => x.Links)
                .HasForeignKey(x => x.StudentProfileId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
