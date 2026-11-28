namespace SoulOfSeoul.Domain.Interfaces
{
    public interface IUnitOfWork
    {
        IUserRepository UserRepository { get; }
        ITokenRepository TokenRepository { get; }
        IEmailLogReposirory EmailLogReposirory { get; }
        IContactRepository ContactRepository { get; }
        IStoryRepository StoryRepository { get; }
        IArtistRepository ArtistRepository { get; }
        IAlbumRepository AlbumRepository { get; }
        ITrackRepository TrackRepository { get; }
        Task<int> CompleteAsync(CancellationToken token = default);
    }
}
