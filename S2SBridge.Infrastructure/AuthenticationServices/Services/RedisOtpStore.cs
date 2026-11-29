namespace S2SBridge.Infrastructure.AuthenticationServices.Services
{
    public class RedisOtpStore : IOtpStore
    {
        private readonly IDatabase _database;

        public RedisOtpStore(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase();
        }

        private static RedisKey GetReservationKey(
            Guid userId,
            OtpPurpose purpose)
            => $"{GetKeyPrefix(purpose)}reservation:{userId:N}";

        private const string ReleaseSecretReservationScript = """
    local secret = redis.call('GET', KEYS[1])

    if not secret or secret ~= ARGV[1] then
        return 0
    end

    local reservation = redis.call('GET', KEYS[2])

    if not reservation or reservation ~= ARGV[2] then
        return 0
    end

    redis.call('DEL', KEYS[2])

    return 1
    """;

        private const string CompleteSecretReservationScript = """
    local reservation = redis.call('GET', KEYS[2])

    if not reservation then
        return 0
    end

    if reservation ~= ARGV[1] then
        return 0
    end

    redis.call('DEL', KEYS[1], KEYS[2])

    return 1
    """;

        private const string ReserveSecretScript = """
    local secret = redis.call('GET', KEYS[1])

    if not secret then
        return 0
    end

    if secret ~= ARGV[1] then
        return 0
    end

    if redis.call('EXISTS', KEYS[2]) == 1 then
        return 0
    end

    local ttl = redis.call('PTTL', KEYS[1])

    if ttl <= 0 then
        return 0
    end

    redis.call('SET', KEYS[2], ARGV[2], 'PX', ttl)

    return 1
    """;

        private static string GetKeyPrefix(OtpPurpose purpose)
        {
            return purpose switch
            {
                OtpPurpose.EmailVerification =>
                    "s2s:email-verification:",

                OtpPurpose.PasswordReset =>
                    "s2s:password-reset:",

                OtpPurpose.PasswordResetToken =>
                    "s2s:password-reset-token:",

                _ => throw new ArgumentOutOfRangeException(
                    nameof(purpose))
            };
        }

        private static RedisKey GetKey(
            Guid userId, OtpPurpose purpose)
            => $"{GetKeyPrefix(purpose)}{userId:N}";

        private static RedisKey GetCooldownKey(
            Guid userId, OtpPurpose purpose)
            => $"{GetKeyPrefix(purpose)}cooldown:{userId:N}";

        private static RedisKey GetRateLimitKey(
            Guid userId, OtpPurpose purpose)
            => $"{GetKeyPrefix(purpose)}rate-limit:{userId:N}";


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

        private const string StoreTemporarySecretScript = """
    if redis.call('EXISTS', KEYS[2]) == 1 then
        return 0
    end

    redis.call('SET', KEYS[1], ARGV[1], 'PX', ARGV[2])

    return 1
    """;

        private const string DeleteIfMatchesScript = """
    local digest = redis.call('HGET', KEYS[1], 'digest')

    if not digest or digest ~= ARGV[1] then
        return 0
    end

    redis.call('DEL', KEYS[1])

    return 1
    """;

        public async Task DeleteAsync(
            Guid userId,
            OtpPurpose purpose,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            await _database.KeyDeleteAsync(
                GetKey(userId, purpose))
                .WaitAsync(cancellationToken);
        }


        public async Task<OtpVerificationResult> VerifyAndConsumeAsync(
            Guid userId,
            OtpPurpose purpose,
            string otpHash,
            int maxFailedAttempts,
            CancellationToken cancellationToken = default)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(
                maxFailedAttempts);

            cancellationToken.ThrowIfCancellationRequested();

            var result = await _database.ScriptEvaluateAsync(
                VerifyScript,
                new RedisKey[]
                {
                    GetKey(userId, purpose)
                },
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


        public async Task<OtpIssueResult> TryIssueAsync(
            Guid userId,
            OtpPurpose purpose,
            string otpHash,
            TimeSpan expiration,
            TimeSpan cooldown,
            int maxRequests,
            TimeSpan rateLimitWindow,
            CancellationToken cancellationToken = default)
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
                    GetKey(userId, purpose),
                    GetCooldownKey(userId, purpose),
                    GetRateLimitKey(userId, purpose)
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

        public async Task<bool> TryStoreTemporarySecretAsync(
            Guid userId,
            OtpPurpose purpose,
            string secretHash,
            TimeSpan expiration,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(secretHash);

            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(
                expiration, TimeSpan.Zero);

            if (purpose != OtpPurpose.PasswordResetToken)
                throw new ArgumentOutOfRangeException(nameof(purpose));

            var expirationMilliseconds =
                (long)expiration.TotalMilliseconds;

            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(
                expirationMilliseconds);

            cancellationToken.ThrowIfCancellationRequested();

            var result = await _database.ScriptEvaluateAsync(
                StoreTemporarySecretScript,
                new RedisKey[]
                {
                    GetKey(userId, purpose),
                    GetReservationKey(userId, purpose)
                },
                new RedisValue[]
                {
                    secretHash,
                    expirationMilliseconds
                }
            ).WaitAsync(cancellationToken);

            return (long)result == 1;
        }

        public async Task<bool> TryReserveSecretAsync(
            Guid userId,
            OtpPurpose purpose,
            string secretHash,
            string operationId,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(secretHash);
            ArgumentException.ThrowIfNullOrWhiteSpace(operationId);

            if (purpose != OtpPurpose.PasswordResetToken)
                throw new ArgumentOutOfRangeException(nameof(purpose));

            cancellationToken.ThrowIfCancellationRequested();

            var result = await _database.ScriptEvaluateAsync(
                ReserveSecretScript,
                new RedisKey[]
                {
            GetKey(userId, purpose),
            GetReservationKey(userId, purpose)
                },
                new RedisValue[]
                {
            secretHash,
            operationId
                }
            ).WaitAsync(cancellationToken);

            return (long)result == 1;
        }

        public async Task<bool> CompleteSecretReservationAsync(
            Guid userId,
            OtpPurpose purpose,
            string operationId,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(operationId);

            if (purpose != OtpPurpose.PasswordResetToken)
                throw new ArgumentOutOfRangeException(nameof(purpose));

            cancellationToken.ThrowIfCancellationRequested();

            var result = await _database.ScriptEvaluateAsync(
                CompleteSecretReservationScript,
                new RedisKey[]
                {
            GetKey(userId, purpose),
            GetReservationKey(userId, purpose)
                },
                new RedisValue[]
                {
            operationId
                }
            ).WaitAsync(cancellationToken);

            return (long)result == 1;
        }

        public async Task<bool> ReleaseSecretReservationAsync(
            Guid userId,
            OtpPurpose purpose,
            string secretHash,
            string operationId,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(secretHash);
            ArgumentException.ThrowIfNullOrWhiteSpace(operationId);

            if (purpose != OtpPurpose.PasswordResetToken)
                throw new ArgumentOutOfRangeException(nameof(purpose));

            cancellationToken.ThrowIfCancellationRequested();

            var result = await _database.ScriptEvaluateAsync(
                ReleaseSecretReservationScript,
                new RedisKey[]
                {
            GetKey(userId, purpose),
            GetReservationKey(userId, purpose)
                },
                new RedisValue[]
                {
            secretHash,
            operationId
                }
            ).WaitAsync(cancellationToken);

            return (long)result == 1;
        }

        public async Task<bool> DeleteIfMatchesAsync(
            Guid userId,
            OtpPurpose purpose,
            string otpHash,
            CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(otpHash);

            if (purpose != OtpPurpose.EmailVerification &&
                purpose != OtpPurpose.PasswordReset)
            {
                throw new ArgumentOutOfRangeException(nameof(purpose));
            }

            cancellationToken.ThrowIfCancellationRequested();

            var result = await _database.ScriptEvaluateAsync(
                DeleteIfMatchesScript,
                new RedisKey[]
                {
            GetKey(userId, purpose)
                },
                new RedisValue[]
                {
            otpHash
                }
            ).WaitAsync(cancellationToken);

            return (long)result == 1;
        }
    }
}
