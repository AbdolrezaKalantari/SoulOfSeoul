using SoulOfSeoul.Application.DTOs.Contact;
using SoulOfSeoul.Domain.Emuns;

namespace SoulOfSeoul.Application.Interfaces;

public interface IContactService
{
    Task<Result> CreateAsync(CreateContactDto dto, CancellationToken cancellationToken = default);
    Task<Result<PagedResult<ContactListItemDto>>> GetPagedAsync(
        ContactMessageStatus? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
    Task<Result<ContactDetailDto>> GetDetailAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result> ReplyAsync(ReplyContactDto dto, CancellationToken cancellationToken = default);
    Task<Result> DeleteAllRepliedAsync(CancellationToken cancellationToken);
}
