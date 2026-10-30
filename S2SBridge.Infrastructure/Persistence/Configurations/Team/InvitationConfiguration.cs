using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Team;

namespace S2SBridge.Infrastructure.Persistence.Configurations.Team
{
    public class InvitationConfiguration : IEntityTypeConfiguration<Invitation>
    {
        public void Configure(EntityTypeBuilder<Invitation> builder)
        {
            builder.ToTable("Invitations");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.HasOne(x => x.StartupIdea)
                .WithMany(x => x.Invitations)
                .HasForeignKey(x => x.StartupIdeaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.StudentProfile)
                .WithMany(x => x.Invitations)
                .HasForeignKey(x => x.StudentProfileId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.TeamRole)
                .WithMany(x => x.Invitations)
                .HasForeignKey(x => x.TeamRoleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new
            {
                x.TeamRoleId,
                x.StudentProfileId
            });
        }
    }
}
