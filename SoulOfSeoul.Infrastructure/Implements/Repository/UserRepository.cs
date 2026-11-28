using Microsoft.EntityFrameworkCore;
using SoulOfSeoul.Domain.Entities;
using SoulOfSeoul.Domain.Interfaces;
using SoulOfSeoul.Infrastructure.AppContext;

namespace SoulOfSeoul.Infrastructure.Implements.Repository
{
    public class UserRepository(SoulOfSeoulContext context) : IUserRepository
    {
        public async Task AddAsync(User user, CancellationToken ct = default)
        {
            await context.Users.AddAsync(user, ct);
        }
        public void Delete(User user)
        {
            context.Users.Remove(user);
        }
        public async Task<bool> ExistsByUsernameOrEmailAsync(string username, string email, CancellationToken ct = default)
        {
            return await context.Users.AnyAsync(x => x.Username == username || x.Email == email, ct);
        }
        public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        {
            return await context.Users.SingleOrDefaultAsync(x => x.Email == email, ct);
        }
        public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await context.Users.FindAsync(id);
        }

        public async Task<User?> GetByIdentifierAsync(string identifier, CancellationToken ct = default)
        {
            return await context.Users.FirstOrDefaultAsync(x => x.Username == identifier || x.Email == identifier, ct);
        }

        public async Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default)
        {
            return await context.Users.SingleOrDefaultAsync(x => x.Username == username, ct);
        }
        public void Update(User user)
        {
            context.Users.Entry(user).State = EntityState.Modified;
        }
    }
}
