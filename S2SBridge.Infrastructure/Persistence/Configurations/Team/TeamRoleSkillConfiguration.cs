using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Team;

namespace S2SBridge.Infrastructure.Persistence.Configurations.Team
{
    public class TeamRoleSkillConfiguration : IEntityTypeConfiguration<TeamRoleSkill>
    {
        public void Configure(EntityTypeBuilder<TeamRoleSkill> builder)
        {
            builder.ToTable("TeamRoleSkills");

            builder.HasKey(x => x.Id);

            builder.HasIndex(x => new
            {
                x.TeamRoleId,
                x.SkillId
            }).IsUnique();

            builder.HasOne(x => x.TeamRole)
                .WithMany(x => x.TeamRoleSkills)
                .HasForeignKey(x => x.TeamRoleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Skill)
                .WithMany(x => x.TeamRoleSkills)
                .HasForeignKey(x => x.SkillId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
