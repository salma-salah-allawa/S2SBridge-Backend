namespace S2SBridge.Infrastructure.BackgroundJobs
{
    public class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
    {
        private readonly IConfiguration _configuration;

        public HangfireDashboardAuthorizationFilter(
            IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public bool Authorize(DashboardContext context)
        {
            var httpContext = context.GetHttpContext();

            var authHeader = httpContext.Request.Headers.Authorization
                .FirstOrDefault();

            if (string.IsNullOrWhiteSpace(authHeader) ||
                !authHeader.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
            {
                httpContext.Response.Headers.WWWAuthenticate = "Basic realm=\"Hangfire Dashboard\"";
                return false;
            }

            try
            {
                var encodedCredentials = authHeader["Basic ".Length..].Trim();

                var credentials = Encoding.UTF8.GetString(
                    Convert.FromBase64String(encodedCredentials));

                var parts = credentials.Split(':', 2);

                if (parts.Length != 2)
                    return false;

                var username = _configuration["HangfireDashboard:Username"];
                var password = _configuration["HangfireDashboard:Password"];

                return parts[0] == username && parts[1] == password;
            }
            catch
            {
                return false;
            }
        }
    }
}
