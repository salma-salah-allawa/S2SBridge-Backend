using S2SBridge.Application.Authentication.Enums;
using S2SBridge.Application.Interfaces.Authentication;
using StackExchange.Redis;

namespace S2SBridge.Infrastructure.AuthenticationServices.Services
{
    public class RedisEmailVerificationOtpStore : IEmailVerificationOtpStore
    {
        private readonly IDatabase _database;
        private const string KeyPrefix ="s2s:email-verification:";
        public RedisEmailVerificationOtpStore(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase();
        }
        private static RedisKey GetKey(Guid userId) => $"{KeyPrefix}{userId:N}";
        private static RedisKey GetCooldownKey(Guid userId) => $"{KeyPrefix}cooldown:{userId:N}";

        private static RedisKey GetRateLimitKey(Guid userId) => $"{KeyPrefix}rate-limit:{userId:N}";
        private const string IssueScript = """
            if redis.call('EXISTS', KEYS[2]) == 1 then
                return 2
            end

            local requests = tonumber(
                redis.call('GET', KEYS[3]) or '0')

            local maxRequests = tonumber(ARGV[4])

            if requests >= maxRequests then
                return 3
            end

            redis.call('HSET', KEYS[1],
                'digest', ARGV[1],
                'failures', 0)

            redis.call('PEXPIRE', KEYS[1], ARGV[2])

            redis.call('SET', KEYS[2], '1',
                'PX', ARGV[3])

            local count = redis.call('INCR', KEYS[3])

            if count == 1 then
                redis.call('PEXPIRE', KEYS[3], ARGV[5])
            end

            return 1
            """;

        private const string VerifyScript = """
            local digest = redis.call('HGET', KEYS[1], 'digest')
            
            if not digest then
                return 0
            end
            
            local failures = tonumber(
                redis.call('HGET', KEYS[1], 'failures') or '0')
            
            local maxFailedAttempts = tonumber(ARGV[2])
            
            if failures >= maxFailedAttempts then
                redis.call('DEL', KEYS[1])
                return 3
            end
            
            if digest == ARGV[1] then
                redis.call('DEL', KEYS[1])
                return 1
            end
            
            failures = redis.call('HINCRBY', KEYS[1], 'failures', 1)
            
            if failures >= maxFailedAttempts then
                redis.call('DEL', KEYS[1])
                return 3
            end
            
            return 2
            """;
        public async Task DeleteAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await _database.KeyDeleteAsync(GetKey(userId)).WaitAsync(cancellationToken);
        }

        public async Task<OtpVerificationResult> VerifyAndConsumeAsync(Guid userId, string otpHash, int maxFailedAttempts, CancellationToken cancellationToken = default)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxFailedAttempts);
            cancellationToken.ThrowIfCancellationRequested();

            var result = await _database.ScriptEvaluateAsync(
                VerifyScript,
                new RedisKey[] { GetKey(userId) },
                new RedisValue[]
                {
                otpHash,
                maxFailedAttempts
                }
            ).WaitAsync(cancellationToken);

            return (long)result switch
            {
                1 => OtpVerificationResult.Success,
                2 => OtpVerificationResult.InvalidCode,
                3 => OtpVerificationResult.TooManyAttempts,
                _ => OtpVerificationResult.ExpiredOrNotFound
            };
        }

        public async Task<OtpIssueResult> TryIssueAsync(Guid userId,string otpHash,TimeSpan expiration,TimeSpan cooldown,int maxRequests,TimeSpan rateLimitWindow,CancellationToken cancellationToken = default)
        {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(
                expiration, TimeSpan.Zero);

            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(
                cooldown, TimeSpan.Zero);

            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(
                maxRequests);

            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(
                rateLimitWindow, TimeSpan.Zero);

            cancellationToken.ThrowIfCancellationRequested();

            var result = await _database.ScriptEvaluateAsync(
                IssueScript,
                new RedisKey[]
                {
            GetKey(userId),
            GetCooldownKey(userId),
            GetRateLimitKey(userId)
                },
                new RedisValue[]
                {
            otpHash,
            (long)expiration.TotalMilliseconds,
            (long)cooldown.TotalMilliseconds,
            maxRequests,
            (long)rateLimitWindow.TotalMilliseconds
                }
            ).WaitAsync(cancellationToken);

            return (long)result switch
            {
                1 => OtpIssueResult.Success,
                2 => OtpIssueResult.CooldownActive,
                3 => OtpIssueResult.RateLimitExceeded,
                _ => throw new InvalidOperationException(
                    "Unexpected OTP issue result.")
            };
        }
    }
}
