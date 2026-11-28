using SoulOfSeoul.Application.DTOs.Contact;
using SoulOfSeoul.Application.DTOs.Story;

namespace SoulOfSeoul.Application.Interfaces;

public interface IStoryService
{
    Task<Result> CreateStoryAsync(CreateStoryDto dto, CancellationToken cancellationToken = default);
    Task<Result> DeleteStoryAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<List<StoryListItemDto>>> GetActiveStoriesAsync(
        int take = 10,
        CancellationToken cancellationToken = default);
    Task<Result<PagedResult<StoryAdminListItemDto>>> GetPagedAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}
