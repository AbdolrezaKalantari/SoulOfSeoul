using Microsoft.Extensions.DependencyInjection;
using SoulOfSeoul.Application.Interfaces;
using SoulOfSeoul.Domain.Interfaces;
using SoulOfSeoul.Infrastructure.Implements.Repository;
using SoulOfSeoul.Infrastructure.Implements.Service;

namespace SoulOfSeoul.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            #region Repository

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ITokenRepository, TokenRepository>();
            services.AddScoped<IAlbumRepository, AlbumRepository>();
            services.AddScoped<IArtistRepository, ArtistRepository>();
            services.AddScoped<IContactRepository, ContactRepository>();
            services.AddScoped<IEmailLogReposirory, EmailLogRepository>();
            services.AddScoped<IStoryRepository, StoryRepository>();
            services.AddScoped<ITrackRepository, TrackRepository>();

            #endregion

            #region Service

            services.AddScoped<IEmailTemplateService, EmailTemplateService>();
            services.AddScoped<IEmailSender, EmailSender>();
            services.AddScoped<IImageProcessingService, ImageProcessingService>();
            services.AddScoped<IFtpFileStorageService, FtpFileStorageService>();
            services.AddScoped<IDashboardService, DashboardService>();


            #endregion

            return services;
        }

    }
}
