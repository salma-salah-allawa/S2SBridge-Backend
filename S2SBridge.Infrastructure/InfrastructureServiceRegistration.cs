using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using S2SBridge.Application.Authentication.Settings;
using S2SBridge.Application.Interfaces;
using S2SBridge.Application.Interfaces.Authentication;
using S2SBridge.Infrastructure.AuthenticationServices.Services;
using S2SBridge.Infrastructure.AuthenticationServices.Settings;
using S2SBridge.Infrastructure.BackgroundJobs;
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
            services.AddScoped<IPasswordRecoveryService,PasswordRecoveryService>();
            #endregion

            #region Redis
            var redisConnection =configuration.GetConnectionString("RedisConnection")
                ?? throw new InvalidOperationException(
                    "RedisConnection is missing.");

            services.AddSingleton<IConnectionMultiplexer>(_ =>ConnectionMultiplexer.Connect(redisConnection));

            services.AddScoped<IOtpStore, RedisOtpStore>();
            services.Configure<OtpSecurityOptions>(configuration.GetSection(OtpSecurityOptions.SectionName));
            services.AddScoped<IOtpCodeService, OtpCodeService>();
            services.Configure<SmtpEmailOptions>(configuration.GetSection(SmtpEmailOptions.SectionName));
            services.AddScoped<IEmailSender, SmtpEmailSender>();
            #endregion

            #region BackgroundJob
            services.AddTransient<SendEmailBackgroundJob>();

            services.AddScoped<
                IEmailJobScheduler,
                HangfireEmailJobScheduler>();

            var hangfireConnectionString =
                configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(hangfireConnectionString))
            {
                throw new InvalidOperationException(
                    "DefaultConnection is missing from configuration.");
            }

            services.AddHangfire(hangfireConfig =>
            {
                hangfireConfig
                    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                    .UseSimpleAssemblyNameTypeSerializer()
                    .UseRecommendedSerializerSettings()
                    .UseSqlServerStorage(hangfireConnectionString);
            });

            services.AddHangfireServer();
            #endregion

            #region Data Protection
            var keysPath = configuration["DataProtection:KeysPath"];

            if (string.IsNullOrWhiteSpace(keysPath))
            {
                throw new InvalidOperationException(
                    "DataProtection:KeysPath is missing from configuration.");
            }

            Directory.CreateDirectory(keysPath);

            services.AddDataProtection()
                .SetApplicationName("S2SBridge")
                .PersistKeysToFileSystem(new DirectoryInfo(keysPath));

            services.AddSingleton<IDataProtector>(serviceProvider =>
            {
                var provider = serviceProvider
                    .GetRequiredService<IDataProtectionProvider>();

                return provider.CreateProtector(
                    "S2SBridge.BackgroundJobs.EmailPayload.v1");
            });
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

