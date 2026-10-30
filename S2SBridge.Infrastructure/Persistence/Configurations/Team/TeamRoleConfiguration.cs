using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Team;

namespace S2SBridge.Infrastructure.Persistence.Configurations.Team
{
    public class TeamRoleConfiguration : IEntityTypeConfiguration<TeamRole>
    {
        public void Configure(EntityTypeBuilder<TeamRole> builder)
        {
            builder.ToTable("TeamRoles");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.RoleName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.Description)
                .HasMaxLength(1000);

            builder.Property(x => x.RequiredCount)
                .IsRequired()
                .HasDefaultValue(1);

            builder.ToTable(t =>
                t.HasCheckConstraint(
                    "CK_TeamRoles_RequiredCount",
                    "[RequiredCount] > 0"));

            builder.HasOne(x => x.TeamRequirement)
                .WithMany(x => x.TeamRoles)
                .HasForeignKey(x => x.TeamRequirementId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.CareerTrack)
                .WithMany(x => x.TeamRoles)
                .HasForeignKey(x => x.CareerTrackId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
