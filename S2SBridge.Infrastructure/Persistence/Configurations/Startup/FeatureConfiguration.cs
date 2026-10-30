using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Startup;

namespace S2SBridge.Infrastructure.Persistence.Configurations.Startup
{
    public class FeatureConfiguration : IEntityTypeConfiguration<Feature>
    {
        public void Configure(EntityTypeBuilder<Feature> builder)
        {
            builder.ToTable("Features");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.FeatureName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Description)
                .HasMaxLength(2000);

            builder.Property(x => x.Source)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Priority)
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.Property(x => x.DecisionStatus)
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.HasOne(x => x.StartupIdea)
                .WithMany(x => x.Features)
                .HasForeignKey(x => x.StartupIdeaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.StartupIdeaId);
        }
    }
}
