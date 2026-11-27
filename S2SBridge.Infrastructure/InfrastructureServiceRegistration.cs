using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using S2SBridge.Application.Authentication.Settings;
using S2SBridge.Application.Interfaces;
using S2SBridge.Application.Interfaces.Authentication;
using S2SBridge.Infrastructure.AuthenticationServices.Services;
using S2SBridge.Infrastructure.AuthenticationServices.Settings;
using S2SBridge.Infrastructure.Identity;
using S2SBridge.Infrastructure.Identity.Seeding;
using S2SBridge.Infrastructure.Persistence;
using S2SBridge.Infrastructure.Persistence.Seeding;
using S2SBridge.Infrastructure.Repositories;
using StackExchange.Redis;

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

            #region Seeding
            services.AddKeyedScoped<IDataSeeder, IdentityDataSeeder>("Identity");
            services.AddKeyedScoped<IDataSeeder, BusinessDataSeeder>("Business");
            #endregion

            #region Repositories & Unit of Work
            services.AddScoped(typeof(IGenericRepository<>),typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            #endregion

            #region Authentication Services
            services.Configure<JwtSettings>(
                    configuration.GetSection(JwtSettings.SectionName));
            services.AddScoped<IJwtTokenService, JwtTokenService>();
            services.AddScoped<IAccountRegistrationService,AccountRegistrationService>();
            services.AddOptions<EmailVerificationOptions>()
                    .Bind(configuration.GetSection(
                        EmailVerificationOptions.SectionName))
                    .Validate(options => options.OtpLength == 6,"OTP length must be 6 digits.")
                    .Validate(options => options.ExpirationMinutes > 0,"OTP expiration must be positive.")
                    .Validate(options => options.MaxFailedAttempts > 0,"Maximum failed attempts must be positive.")
                    .Validate(options => options.ResendCooldownSeconds > 0,"Resend cooldown must be positive.")
                    .Validate(options => options.MaxOtpRequestsPerWindow > 0,"Maximum OTP requests must be positive.")
                    .Validate(options => options.RateLimitWindowMinutes > 0,"Rate limit window must be positive.")
                    .ValidateOnStart();
            services.AddScoped<IEmailVerificationService,EmailVerificationService>();
            #endregion

            #region Redis
            var redisConnection =configuration.GetConnectionString("RedisConnection")
                ?? throw new InvalidOperationException(
                    "RedisConnection is missing.");

            services.AddSingleton<IConnectionMultiplexer>(_ =>ConnectionMultiplexer.Connect(redisConnection));

            services.AddScoped<IEmailVerificationOtpStore,RedisEmailVerificationOtpStore>();
            services.Configure<OtpSecurityOptions>(configuration.GetSection(OtpSecurityOptions.SectionName));
            services.AddScoped<IOtpCodeService, OtpCodeService>();
            services.Configure<SmtpEmailOptions>(configuration.GetSection(SmtpEmailOptions.SectionName));
            services.AddScoped<IEmailSender, SmtpEmailSender>();
            #endregion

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

