using Hangfire;
using Microsoft.AspNetCore.Identity;
using S2SBridge.API.ExceptionHandling;
using S2SBridge.API.Extensions;
using S2SBridge.Application;
using S2SBridge.Infrastructure;
using S2SBridge.Infrastructure.BackgroundJobs;
using S2SBridge.Infrastructure.Identity;
namespace S2SBridge.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddDataProtection();
            builder.Services.AddInfrastructureServices(builder.Configuration);
            builder.Services.AddApplicationServices();
            builder.Services.AddJwtAuthentication(builder.Configuration);
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("StudentOnly",
                    policy => policy.RequireRole("Student"));

                options.AddPolicy("FounderOnly",
                    policy => policy.RequireRole("Founder"));

                options.AddPolicy("AdminOnly",
                    policy => policy.RequireRole("Admin"));
            });
            builder.Services.AddApiRateLimiting();
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddProblemDetails();

            var app = builder.Build();

            await app.MigrationAndSeedAsync();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseExceptionHandler();

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseRateLimiter();

            app.UseAuthentication();

            app.UseAuthorization();
            app.UseHangfireDashboard("/hangfire", new DashboardOptions
            {
                Authorization = new[]{new HangfireDashboardAuthorizationFilter(app.Services.GetRequiredService<IConfiguration>())}
            });

            app.MapControllers();

            app.Run();

        }
    }
}
