using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Team;

namespace S2SBridge.Infrastructure.Persistence.Configurations.Team
{
    public class TeamRoleStudentConfiguration : IEntityTypeConfiguration<TeamRoleStudent>
    {
        public void Configure(EntityTypeBuilder<TeamRoleStudent> builder)
        {
            builder.ToTable("TeamRoleStudents");

            builder.HasKey(x => x.Id);

            builder.HasIndex(x => new
            {
                x.TeamRoleId,
                x.StudentProfileId
            }).IsUnique();

            builder.HasOne(x => x.TeamRole)
                .WithMany(x => x.TeamRoleStudents)
                .HasForeignKey(x => x.TeamRoleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.StudentProfile)
                .WithMany(x => x.TeamRoleStudents)
                .HasForeignKey(x => x.StudentProfileId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
