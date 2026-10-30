using S2SBridge.Application.Interfaces;

namespace S2SBridge.API.Extensions
{
    public static class ProgramExtensions
    {
        public static async Task MigrationAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var identitySeeder = scope.ServiceProvider
                .GetRequiredKeyedService<IDataSeeder>("Identity");

            await identitySeeder.SeedAsync();

            var businessSeeder = scope.ServiceProvider
                .GetRequiredKeyedService<IDataSeeder>("Business");

            await businessSeeder.SeedAsync();
        }
    }
}
