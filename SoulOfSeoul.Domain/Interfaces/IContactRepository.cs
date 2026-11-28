using SoulOfSeoul.Domain.Emuns;
using SoulOfSeoul.Domain.Entities;

namespace SoulOfSeoul.Domain.Interfaces
{
    public interface IContactRepository
    {
        Task CreateAsync(Contact contact, CancellationToken cancellationToken = default);
        Task<Contact?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<Contact?> GetByReadOnlyAsync(Guid id, CancellationToken cancellationToken = default);
        Task<int> CountByStatusAsync(ContactMessageStatus status, CancellationToken ct = default);
        Task<(IReadOnlyList<Contact> Items, int TotalCount)> GetPagedAsync(ContactMessageStatus? status, int pageNumber, int pageSize, CancellationToken ct = default);
        Task<bool> MarkAsReadAsync(Guid id, CancellationToken ct = default);
        Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
        Task<int> DeleteAllRepliedAsync(CancellationToken ct = default);
        Task<int> DeleteRepliedOlderThanAsync(DateTime utcThreshold, CancellationToken ct = default);

    }
}
