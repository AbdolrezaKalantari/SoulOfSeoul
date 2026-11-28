using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SoulOfSeoul.Application.Implementations;
using SoulOfSeoul.Application.Interfaces;

namespace SoulOfSeoul.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IContactService, ContactService>();
        services.AddScoped<IStoryService, StoryService>();
        services.AddScoped<IMaintenanceJobs, MaintenanceJobs>();
        services.AddScoped<IArtistService, ArtistService>();
        services.AddScoped<IAlbumService, AlbumService>();
        services.AddScoped<ITrackService, TrackService>();
        services.AddScoped<IHomeService, HomeService>();


        services.AddMemoryCache();

        services.AddOptions<JwtSettings>().Bind(configuration.GetSection(JwtSettings.SectionName));
        services.AddOptions<SmtpSettings>().Bind(configuration.GetSection(SmtpSettings.SectionName));
        services.AddOptions<AppSettings>().Bind(configuration.GetSection("AppSettings"));
        services.AddOptions<FTPSettings>().Bind(configuration.GetSection(FTPSettings.SectionName));
        services.AddSingleton<IAudioMetadataReader, AudioMetadataReader>();
        services.AddHttpClient();

        return services;
    }
}
