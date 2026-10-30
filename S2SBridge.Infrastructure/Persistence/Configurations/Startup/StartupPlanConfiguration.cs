using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using S2SBridge.Domain.Entities.Startup;

namespace S2SBridge.Infrastructure.Persistence.Configurations.Startup
{
    public class StartupPlanConfiguration : IEntityTypeConfiguration<StartupPlan>
    {
        public void Configure(EntityTypeBuilder<StartupPlan> builder)
        {
            builder.ToTable("StartupPlans");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.PlanContentJson)
                .IsRequired()
                .HasColumnType("nvarchar(max)");

            builder.Property(x => x.BudgetLimit)
                .HasPrecision(18, 2);

            builder.HasIndex(x => x.StartupIdeaId)
                .IsUnique();

            builder.HasOne(x => x.StartupIdea)
                .WithOne(x => x.StartupPlan)
                .HasForeignKey<StartupPlan>(x => x.StartupIdeaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
