using Microsoft.EntityFrameworkCore;
using SoulOfSeoul.Domain.Entities;
using SoulOfSeoul.Domain.Interfaces;
using SoulOfSeoul.Infrastructure.AppContext;

namespace SoulOfSeoul.Infrastructure.Implements.Repository
{
    public class TokenRepository(SoulOfSeoulContext context) : ITokenRepository
    {
        public async Task AddAsync(Token token, CancellationToken cancellation = default)
        {
            await context.Tokens.AddAsync(token);
        }

        public Task CleanupExpiredTokensAsync(DateTime threshold, CancellationToken cancellationToken = default)
        {
            return context.Tokens.Where(t => !t.IsActive && t.ExpiresAt < threshold).ExecuteDeleteAsync(cancellationToken);
        }

        public Task<int> CountActiveTokensByUserAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return context.Tokens.CountAsync(t => t.UserId == userId && t.IsActive, cancellationToken);
        }

        public Task DeactivateAllUserTokensAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return context.Tokens.Where(t => t.UserId == userId && t.IsActive).ExecuteUpdateAsync(u => u.SetProperty(t => t.IsActive, false), cancellationToken);
        }

        public void DeactiveToken(Token token)
        {
            token.IsActive = false;
            context.Tokens.Update(token);
        }

        public Task<Token?> GetActiveByRefreshTokenAsync(string refreshTokenHash, CancellationToken cancellationToken = default)
        {
            return context.Tokens
                 .FirstOrDefaultAsync(t => t.RefreshTokenHash == refreshTokenHash && t.IsActive, cancellationToken);
        }

        public async Task<List<Token>> GetActiveByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await context.Tokens
                .Where(t => t.UserId == userId && t.IsActive)
                .ToListAsync(cancellationToken);
        }

        public async Task RemoveOldestTokenAsync(Guid userId, CancellationToken ct)
        {
            var oldestToken = await context.Tokens
         .Where(t => t.UserId == userId && t.IsActive)
         .OrderBy(t => t.CreatedAt)
         .FirstOrDefaultAsync(ct);

            if (oldestToken != null)
            {
                context.Tokens.Remove(oldestToken);
            }
        }
    }
}
