using SoulOfSeoul.Application.DTOs.Album;

namespace SoulOfSeoul.Application.Interfaces;

public interface IHomeService
{
    Task<Result<HomePageDto>> GetHomePageAsync(CancellationToken cancellationToken = default);
}
