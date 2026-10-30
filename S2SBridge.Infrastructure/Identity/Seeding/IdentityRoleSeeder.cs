using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using S2SBridge.Application.Interfaces;
using S2SBridge.Infrastructure.Identity.Constants;
using System;
using System.Collections.Generic;
using System.Text;

namespace S2SBridge.Infrastructure.Identity.Seeding
{
    public class IdentityDataSeeder : IDataSeeder
    {
        private readonly ApplicationIdentityDbContext context;
        private readonly RoleManager<IdentityRole<Guid>> roleManager;
        private readonly ILogger<IdentityDataSeeder> logger;

        public IdentityDataSeeder(ApplicationIdentityDbContext context, RoleManager<IdentityRole<Guid>> roleManager, ILogger<IdentityDataSeeder> logger)
        {
            this.context = context;
            this.roleManager = roleManager;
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
                }

                string[] roles =
                {
                    IdentityRoles.Student,
                    IdentityRoles.Founder,
                    IdentityRoles.Admin
                };

                foreach (var role in roles)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    if (!await roleManager.RoleExistsAsync(role))
                    {
                        var result = await roleManager.CreateAsync(new IdentityRole<Guid>(role));

                        if (!result.Succeeded)
                        {
                            var errors = string.Join(", ", result.Errors.Select(e => e.Description));

                            throw new InvalidOperationException($"Failed to create role '{role}': {errors}");
                        }

                        logger.LogInformation("Role {RoleName} created successfully",role);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex,"Cannot seed Identity data");
                throw;
            }
        }
    }
}
