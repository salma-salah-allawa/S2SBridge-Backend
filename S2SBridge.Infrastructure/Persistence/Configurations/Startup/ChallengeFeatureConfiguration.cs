using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Startup;

namespace S2SBridge.Infrastructure.Persistence.Configurations.Startup
{
    public class ChallengeFeatureConfiguration : IEntityTypeConfiguration<ChallengeFeature>
    {
        public void Configure(EntityTypeBuilder<ChallengeFeature> builder)
        {
            builder.ToTable("ChallengeFeatures");

            builder.HasKey(x => x.Id);

            builder.HasIndex(x => new
            {
                x.ChallengeId,
                x.FeatureId
            }).IsUnique();

            builder.HasOne(x => x.Challenge)
                .WithMany(x => x.ChallengeFeatures)
                .HasForeignKey(x => x.ChallengeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Feature)
                .WithMany(x => x.ChallengeFeatures)
                .HasForeignKey(x => x.FeatureId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
