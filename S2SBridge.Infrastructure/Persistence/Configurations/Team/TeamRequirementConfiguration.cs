using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Team;

namespace S2SBridge.Infrastructure.Persistence.Configurations.Team
{
    public class TeamRequirementConfiguration : IEntityTypeConfiguration<TeamRequirement>
    {
        public void Configure(EntityTypeBuilder<TeamRequirement> builder)
        {
            builder.ToTable("TeamRequirements");

            builder.HasKey(x => x.Id);

            builder.Ignore(x => x.TeamSize);

            builder.HasOne(x => x.StartupIdea)
                .WithOne(x => x.TeamRequirement)
                .HasForeignKey<TeamRequirement>(x => x.StartupIdeaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.StartupIdeaId)
                .IsUnique();
        }
    }
}
