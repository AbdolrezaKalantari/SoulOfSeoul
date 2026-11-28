using Microsoft.EntityFrameworkCore;
using SoulOfSeoul.Domain.Emuns;
using SoulOfSeoul.Domain.Entities;
using SoulOfSeoul.Domain.Interfaces;
using SoulOfSeoul.Infrastructure.AppContext;

namespace SoulOfSeoul.Infrastructure.Implements.Repository
{
    public class ContactRepository(SoulOfSeoulContext context) : IContactRepository
    {
        private const int MaxPageSize = 100;
        public async Task<(IReadOnlyList<Contact> Items, int TotalCount)> GetPagedAsync(ContactMessageStatus? status, int pageNumber, int pageSize, CancellationToken ct = default)
        {
            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

            IQueryable<Contact> query = context.Contacts.AsNoTracking();
            if (status.HasValue)
                query = query.Where(x => x.Status == status.Value);

            var total = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(x => x.CreateAt)
                .ThenByDescending(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, total);
        }
        public Task<int> CountByStatusAsync(ContactMessageStatus status, CancellationToken ct = default)
        {
            return context.Contacts.AsNoTracking().CountAsync(x => x.Status == status, ct);
        }

        public async Task CreateAsync(Contact contact, CancellationToken cancellationToken = default)
        {
            await context.Contacts.AddAsync(contact, cancellationToken);
        }

        public Task<int> DeleteAllRepliedAsync(CancellationToken ct = default)
        {
            return context.Contacts.Where(x => x.Status == ContactMessageStatus.Replied).ExecuteDeleteAsync(ct);
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
        {
            return await context.Contacts.Where(x => x.Id == id).ExecuteDeleteAsync(ct) > 0;
        }

        public Task<int> DeleteRepliedOlderThanAsync(DateTime utcThreshold, CancellationToken ct = default)
        {
            return context.Contacts.Where(x => x.Status == ContactMessageStatus.Replied && x.CreateAt < utcThreshold)
                .ExecuteDeleteAsync(ct);
        }

        public async Task<Contact?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await context.Contacts.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<Contact?> GetByReadOnlyAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await context.Contacts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<bool> MarkAsReadAsync(Guid id, CancellationToken ct = default)
        {
            var affected = await context.Contacts.Where(x => x.Id == id && x.Status == ContactMessageStatus.New)
                 .ExecuteUpdateAsync(a => a.SetProperty(x => x.Status, ContactMessageStatus.Read), ct);
            return affected > 0;
        }
    }
}
