using SoulOfSeoul.Domain.Entities;

namespace SoulOfSeoul.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<bool> ExistsByUsernameOrEmailAsync(string username, string email, CancellationToken ct = default);
        Task<User?> GetByIdentifierAsync(string identifier, CancellationToken ct = default);
        Task AddAsync(User user, CancellationToken ct = default);
        Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
        Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default);
        void Update(User user);
        void Delete(User user);
    }
}
