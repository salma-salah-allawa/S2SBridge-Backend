using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Administration;

namespace S2SBridge.Infrastructure.Persistence.Configurations.Administration
{
    public class ReportConfiguration : IEntityTypeConfiguration<Report>
    {
        public void Configure(EntityTypeBuilder<Report> builder)
        {
            builder.ToTable("Reports");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Description)
                .IsRequired()
                .HasMaxLength(3000);

            builder.Property(x => x.Resolution)
                .HasMaxLength(3000);

            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.Property(x => x.CreatedDate)
                .IsRequired();

            builder.HasIndex(x => x.ReporterUserId);

            builder.HasIndex(x => x.AdminUserId);

            builder.HasIndex(x => new
            {
                x.Status,
                x.CreatedDate
            });
        }
    }
}
