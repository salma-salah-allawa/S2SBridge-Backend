using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using S2SBridge.Application.Interfaces.Authentication;
using S2SBridge.Infrastructure.AuthenticationServices.Settings;
using S2SBridge.Infrastructure.Identity;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace S2SBridge.Infrastructure.AuthenticationServices.Services
{
    public sealed class RefreshTokenService
        : IRefreshTokenService
    {
        private readonly ApplicationIdentityDbContext _context;

        private readonly RefreshTokenSettings _settings;

        public RefreshTokenService(
            ApplicationIdentityDbContext context,
            IOptions<RefreshTokenSettings> options)
        {
            _context = context;
            _settings = options.Value;
        }

        public async Task<RefreshTokenResult> CreateAsync(
            Guid userId,
            CancellationToken cancellationToken = default)
        {
            var rawToken = GenerateToken();

            var tokenHash = HashToken(rawToken);

            var now = DateTime.UtcNow;

            var refreshToken = new RefreshToken
            {
                Id = Guid.NewGuid(),

                UserId = userId,

                TokenHash = tokenHash,

                FamilyId = Guid.NewGuid(),

                CreatedAtUtc = now,

                ExpiresAtUtc = now.AddDays(
                    _settings.ExpirationDays)
            };

            _context.RefreshTokens.Add(refreshToken);

            await _context.SaveChangesAsync(
                cancellationToken);

            return new RefreshTokenResult(
                rawToken,
                refreshToken.ExpiresAtUtc);
        }

        public async Task<RefreshTokenRotationResult?> RotateAsync(
        string rawToken,
        CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(rawToken))
                return null;

            var tokenHash = HashToken(rawToken);

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.ReadCommitted,
                    cancellationToken);

            var familyId = await _context.RefreshTokens.AsNoTracking()
                .Where(x => x.TokenHash == tokenHash)
                .Select(x => (Guid?)x.FamilyId)
                .SingleOrDefaultAsync(cancellationToken);
            if (familyId is null) return null;
            await LockFamilyAsync(familyId.Value, cancellationToken);

            var existingToken = await _context.RefreshTokens
                .FromSqlInterpolated($"SELECT * FROM RefreshTokens WITH (UPDLOCK, HOLDLOCK) WHERE TokenHash = {tokenHash}")
                .SingleOrDefaultAsync(
                    x => x.TokenHash == tokenHash,
                    cancellationToken);

            if (existingToken is null)
                return null;

            var now = DateTime.UtcNow;

            if (existingToken.IsRevoked)
            {
                if (existingToken.ReplacedByTokenId.HasValue)
                {
                    await RevokeFamilyAsync(
                        existingToken.FamilyId,
                        now,
                        cancellationToken);

                    await transaction.CommitAsync(
                        cancellationToken);
                }

                return null;
            }

            if (existingToken.ExpiresAtUtc <= now)
                return null;

            var newRawToken = GenerateToken();

            var newRefreshToken = new RefreshToken
            {
                Id = Guid.NewGuid(),

                UserId = existingToken.UserId,

                TokenHash = HashToken(newRawToken),

                FamilyId = existingToken.FamilyId,

                CreatedAtUtc = now,

                ExpiresAtUtc = now.AddDays(
                    _settings.ExpirationDays)
            };

            existingToken.RevokedAtUtc = now;

            existingToken.ReplacedByTokenId =
                newRefreshToken.Id;

            _context.RefreshTokens.Add(newRefreshToken);

            await _context.SaveChangesAsync(
                cancellationToken);

            await transaction.CommitAsync(
                cancellationToken);

            return new RefreshTokenRotationResult(
                newRefreshToken.UserId,
                newRawToken,
                newRefreshToken.ExpiresAtUtc);
        }
        public async Task LogoutAsync(string rawToken, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(rawToken) || rawToken.Length != 128)
                return ;
            var hash = HashToken(rawToken);
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            var familyId = await _context.RefreshTokens.AsNoTracking()
                .Where(x => x.TokenHash == hash)
                .Select(x => (Guid?)x.FamilyId)
                .SingleOrDefaultAsync(cancellationToken);
            if (familyId is null) return;
            await LockFamilyAsync(familyId.Value, cancellationToken);
            await RevokeFamilyAsync(familyId.Value, DateTime.UtcNow, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }

        private async Task LockFamilyAsync(Guid familyId, CancellationToken cancellationToken)
        {
            var resource = $"refresh-family:{familyId:D}";
            await _context.Database.ExecuteSqlInterpolatedAsync($@"
                DECLARE @result int;
                EXEC @result = sp_getapplock @Resource = {resource}, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 10000;
                IF @result < 0 THROW 50001, 'Session lock unavailable.', 1;", cancellationToken);
        }

        private async Task RevokeFamilyAsync(Guid familyId, DateTime now, CancellationToken cancellationToken)
        {
            await _context.RefreshTokens
                .Where(x => x.FamilyId == familyId && x.RevokedAtUtc == null)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.RevokedAtUtc, (DateTime?)now), cancellationToken);
        }

        private static string GenerateToken()
        {
            var randomBytes =
                RandomNumberGenerator.GetBytes(64);

            return Convert.ToHexString(randomBytes);
        }

        private static string HashToken(string token)
        {
            var tokenBytes =
                Encoding.UTF8.GetBytes(token);

            var hashBytes =
                SHA256.HashData(tokenBytes);

            return Convert.ToHexString(hashBytes);
        }
    }
}