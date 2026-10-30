using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Career;

namespace S2SBridge.Infrastructure.Persistence.Configurations.Career
{
    public class LearningResourceConfiguration : IEntityTypeConfiguration<LearningResource>
    {
        public void Configure(EntityTypeBuilder<LearningResource> builder)
        {
            builder.ToTable("LearningResources");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Description)
                .HasMaxLength(2000);

            builder.Property(x => x.URL)
                .IsRequired()
                .HasMaxLength(2048);

            builder.Property(x => x.Type)
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.Property(x => x.Price)
                .HasPrecision(18, 2);

            builder.HasIndex(x => x.URL);
        }
    }
}
