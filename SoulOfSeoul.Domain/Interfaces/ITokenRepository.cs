using SoulOfSeoul.Domain.Entities;

namespace SoulOfSeoul.Domain.Interfaces
{
    public interface ITokenRepository
    {
        Task AddAsync(Token token, CancellationToken cancellation = default);
        void DeactiveToken(Token token);
        Task CleanupExpiredTokensAsync(DateTime threshold, CancellationToken cancellationToken = default);
        Task DeactivateAllUserTokensAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<int> CountActiveTokensByUserAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<Token?> GetActiveByRefreshTokenAsync(string refreshTokenHash, CancellationToken cancellationToken = default);
        Task<List<Token>> GetActiveByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task RemoveOldestTokenAsync(Guid userId, CancellationToken ct);
    }
}
