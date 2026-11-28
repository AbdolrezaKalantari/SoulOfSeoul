using Microsoft.Extensions.Caching.Memory;
using SoulOfSeoul.Application.DTOs.Album;
using SoulOfSeoul.Application.Interfaces;
using SoulOfSeoul.Domain.Emuns;
using SoulOfSeoul.Domain.Entities;
using SoulOfSeoul.Domain.Interfaces;

namespace SoulOfSeoul.Application.Implementations;

public sealed class HomeService(IUnitOfWork unitOfWork, IMemoryCache cache) : IHomeService
{
    public const string HomePageCacheKey = "home:page";
    private const int ItemsPerSection = 10;
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(10);

    public async Task<Result<HomePageDto>> GetHomePageAsync(CancellationToken cancellationToken = default)
    {
        var result = await cache.GetOrCreateAsync(HomePageCacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheTtl;
            return await BuildAsync(cancellationToken);
        });

        return Result<HomePageDto>.Success(result ?? new HomePageDto());
    }

    private async Task<HomePageDto> BuildAsync(CancellationToken cancellationToken)
    {
        var repo = unitOfWork.AlbumRepository;

        var latest = await repo.GetLatestAsync(ItemsPerSection, cancellationToken);
        var ost = await repo.GetLatestOstAsync(ItemsPerSection, cancellationToken);
        var ringtone = await repo.GetLatestRingtonesAsync(ItemsPerSection, cancellationToken);
        var korean = await repo.GetLatestKoreanAsync(ItemsPerSection, cancellationToken);
        var chinese = await repo.GetLatestChineseAsync(ItemsPerSection, cancellationToken);
        var japanese = await repo.GetLatestJapaneseAsync(ItemsPerSection, cancellationToken);

        return new HomePageDto
        {
            LatestAlbums = Map(latest),
            OstAlbums = Map(ost),
            RingtoneAlbums = Map(ringtone),
            KoreanAlbums = Map(korean),
            ChineseAlbums = Map(chinese),
            JapaneseAlbums = Map(japanese)
        };
    }

    private static IReadOnlyList<HomeAlbumDto> Map(IReadOnlyList<Album> albums) =>
        albums.Select(a => new HomeAlbumDto
        {
            Id = a.Id,
            Slug = a.Slug ?? string.Empty,
            Title = a.Title,
            TitleFa = a.TitleFa,
            CoverImagePath = a.CoverImagePath,
            ReleaseYear = a.ReleaseDate.Year,
            Type = a.Type,
            TypeTitle = GetTypeTitle(a.Type),
            ArtistSlug = a.Artist.Slug,
            ArtistName = a.Artist.Name,
            ArtistNameFa = a.Artist.NameFa
        }).ToList();

    private static string GetTypeTitle(AlbumType type) => type switch
    {
        AlbumType.MiniAlbum => "مینی‌آلبوم",
        AlbumType.FullAlbum => "آلبوم کامل",
        AlbumType.OST => "آلبوم سریال و فیلم",
        AlbumType.Repackage => "آلبوم ریپک",
        AlbumType.ringtone => "آلبوم زنگخور",
        AlbumType.SingleAlbum => "تک آلبوم",
        _ => type.ToString()
    };
}
