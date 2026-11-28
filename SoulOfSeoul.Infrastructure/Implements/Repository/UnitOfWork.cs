using SoulOfSeoul.Domain.Interfaces;
using SoulOfSeoul.Infrastructure.AppContext;

namespace SoulOfSeoul.Infrastructure.Implements.Repository
{
    public class UnitOfWork(SoulOfSeoulContext context) : IUnitOfWork, IDisposable
    {
        private IUserRepository? _userRepository;
        private ITokenRepository? _tokenRepository;
        private IEmailLogReposirory? _emailLogReposirory;
        private IContactRepository? _contactRepository;
        private IStoryRepository? _storyRepository;
        private IArtistRepository? _artistRepository;
        private IAlbumRepository? _albumRepository;
        private ITrackRepository? _trackRepository;


        public IUserRepository UserRepository => _userRepository ??= new UserRepository(context);
        public IArtistRepository ArtistRepository => _artistRepository ??= new ArtistRepository(context);
        public IEmailLogReposirory EmailLogReposirory => _emailLogReposirory ??= new EmailLogRepository(context);
        public IAlbumRepository AlbumRepository => _albumRepository ??= new AlbumRepository(context);
        public ITokenRepository TokenRepository => _tokenRepository ??= new TokenRepository(context);
        public IContactRepository ContactRepository => _contactRepository ??= new ContactRepository(context);
        public IStoryRepository StoryRepository => _storyRepository ??= new StoryRepository(context);
        public ITrackRepository TrackRepository => _trackRepository ??= new TrackRepository(context);

        public Task<int> CompleteAsync(CancellationToken token = default)
        {
            return context.SaveChangesAsync(token);
        }

        public void Dispose()
        {
            context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
