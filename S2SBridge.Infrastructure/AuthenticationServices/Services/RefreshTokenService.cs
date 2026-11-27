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
                    IsolationLevel.Serializable,
                    cancellationToken);

            var existingToken = await _context.RefreshTokens
                .SingleOrDefaultAsync(
                    x => x.TokenHash == tokenHash,
                    cancellationToken);

            if (existingToken is null)
                return null;

            var now = DateTime.UtcNow;

            // Reuse Detection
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

            // Expiration Check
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
        private async Task RevokeFamilyAsync(
            Guid familyId,
            DateTime now,
            CancellationToken cancellationToken)
                {
                    var activeTokens = await _context.RefreshTokens
                        .Where(x =>
                            x.FamilyId == familyId &&
                            x.RevokedAtUtc == null &&
                            x.ExpiresAtUtc > now)
                        .ToListAsync(cancellationToken);

                    foreach (var token in activeTokens)
                    {
                        token.RevokedAtUtc = now;
                    }

                    await _context.SaveChangesAsync(
                        cancellationToken);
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