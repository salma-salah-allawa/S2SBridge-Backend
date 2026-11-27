using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using S2SBridge.Application.Interfaces;
using S2SBridge.Application.Interfaces.Authentication;
using S2SBridge.Infrastructure.AuthenticationServices.Services;
using S2SBridge.Infrastructure.AuthenticationServices.Settings;
using S2SBridge.Infrastructure.Identity;
using S2SBridge.Infrastructure.Identity.Seeding;
using S2SBridge.Infrastructure.Persistence;
using S2SBridge.Infrastructure.Persistence.Seeding;
using S2SBridge.Infrastructure.Repositories;

namespace S2SBridge.Infrastructure
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services,IConfiguration configuration)
        {

            #region DbContexts
            services.AddDbContext<ApplicationIdentityDbContext>(
                options =>options.UseSqlServer(configuration.GetConnectionString("IdentityConnection")));
            services.AddDbContext<ApplicationDbContext>(
                options => options.UseSqlServer(configuration.GetConnectionString("BusinessConnection")));
            #endregion

            #region Identity Services
            services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;

                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Lockout.AllowedForNewUsers = true;

                options.Lockout.MaxFailedAccessAttempts = 5;

                options.Lockout.DefaultLockoutTimeSpan =
                    TimeSpan.FromMinutes(15);
            })
           .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ApplicationIdentityDbContext>()
            .AddSignInManager()
               .AddDefaultTokenProviders();

            #endregion

            services.AddKeyedScoped<IDataSeeder, IdentityDataSeeder>("Identity");
            services.AddKeyedScoped<IDataSeeder, BusinessDataSeeder>("Business");

            services.AddScoped(typeof(IGenericRepository<>),typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.Configure<JwtSettings>(
                    configuration.GetSection(JwtSettings.SectionName));
            services.AddScoped<IJwtTokenService, JwtTokenService>();

            services.AddScoped<IAuthenticationService,
                AuthenticationService>();
            services.AddOptions<RefreshTokenSettings>()
                .Bind(configuration.GetSection(
                    RefreshTokenSettings.SectionName))
                .Validate(x => x.ExpirationDays > 0,
                    "Refresh token expiration must be positive.")
                .ValidateOnStart();

            services.AddScoped<IRefreshTokenService,
                RefreshTokenService>();
            return services;
        }
    }
}

