using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Career;

namespace S2SBridge.Infrastructure.Persistence.Configurations.Career
{
    public class CareerTrackConfiguration : IEntityTypeConfiguration<CareerTrack>
    {
        public void Configure(EntityTypeBuilder<CareerTrack> builder)
        {
            builder.ToTable("CareerTracks");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.TrackName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.Description)
                .HasMaxLength(2000);

            builder.HasIndex(x => x.TrackName)
                .IsUnique();
        }
    }
}
