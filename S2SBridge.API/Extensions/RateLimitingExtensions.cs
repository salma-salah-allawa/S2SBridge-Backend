using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using S2SBridge.API.RateLimiting;

namespace S2SBridge.API.Extensions
{
    public static class RateLimitingExtensions
    {
        public static IServiceCollection AddApiRateLimiting(
            this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode =
                    StatusCodes.Status429TooManyRequests;

                options.OnRejected = async (context, cancellationToken) =>
                {
                    var response = context.HttpContext.Response;

                    response.StatusCode =
                        StatusCodes.Status429TooManyRequests;

                    if (context.Lease.TryGetMetadata(
                        MetadataName.RetryAfter,
                        out var retryAfter))
                    {
                        response.Headers["Retry-After"] =
                            Math.Ceiling(retryAfter.TotalSeconds)
                                .ToString(
                                    System.Globalization.CultureInfo.InvariantCulture);
                    }

                    await response.WriteAsJsonAsync(new
                    {
                        message = "Too many requests. Please try again later."
                    }, cancellationToken);
                };

                AddPolicy(options,
                    RateLimitPolicies.Register, 5, 1, 12);

                AddPolicy(options,
                    RateLimitPolicies.VerifyEmail, 10, 1, 6);

                AddPolicy(options,
                    RateLimitPolicies.ResendVerificationOtp, 5, 1, 12);

                AddPolicy(options,
                    RateLimitPolicies.ForgotPassword, 5, 1, 12);

                AddPolicy(options,
                    RateLimitPolicies.ValidateResetOtp, 10, 1, 6);

                AddPolicy(options,
                    RateLimitPolicies.ResetPassword, 5, 1, 12);

                AddPolicy(options,
                    RateLimitPolicies.Login, 10, 1, 6);

                AddPolicy(options,
                    RateLimitPolicies.RefreshToken, 30, 1, 2);

                AddPolicy(options,
                    RateLimitPolicies.Logout, 10, 1, 6);
            });

            return services;
        }

        private static void AddPolicy(
            RateLimiterOptions options,
            string policyName,
            int tokenLimit,
            int tokensPerPeriod,
            int replenishmentSeconds)
        {
            options.AddPolicy(policyName, httpContext =>
            {
                var ipAddress = httpContext.Connection
                    .RemoteIpAddress?.ToString() ?? "unknown";

                return RateLimitPartition.GetTokenBucketLimiter(
                    partitionKey: ipAddress,
                    factory: _ => new TokenBucketRateLimiterOptions
                    {
                        TokenLimit = tokenLimit,

                        TokensPerPeriod = tokensPerPeriod,

                        ReplenishmentPeriod =
                            TimeSpan.FromSeconds(replenishmentSeconds),

                        QueueLimit = 0,

                        QueueProcessingOrder =
                            QueueProcessingOrder.OldestFirst,

                        AutoReplenishment = true
                    });
            });
        }
    }
}