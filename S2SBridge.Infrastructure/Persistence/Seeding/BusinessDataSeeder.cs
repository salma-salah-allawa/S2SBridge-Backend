using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using S2SBridge.Application.Interfaces;

namespace S2SBridge.Infrastructure.Persistence.Seeding
{
    public class BusinessDataSeeder : IDataSeeder
    {
        private readonly ApplicationDbContext context;
        private readonly ILogger<ApplicationDbContext> logger;

        public BusinessDataSeeder(ApplicationDbContext context,ILogger<ApplicationDbContext> logger)
        {
            this.context = context;
            this.logger = logger;
        }
        public async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            try 
            {
                var pending = await context.Database.GetPendingMigrationsAsync(cancellationToken);

                if (pending.Any())
                {
                    await context.Database.MigrateAsync(cancellationToken);
                    logger.LogInformation("Business database migrations applied successfully");
                }
                else
                {
                    logger.LogInformation("Business database is up to date");
                }
            }
            catch(Exception ex)
            {
                logger.LogError(ex,"Cannot migrate Business database");
                throw;
            }
        }
    }
}
