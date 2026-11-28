namespace SoulOfSeoul.Application.Interfaces
{
    public interface IImageProcessingService
    {
        Task<Stream> ConvertToWebpAsync(Stream inputStream, int quality = 80, int? maxWidth = null, int? maxHeight = null, bool crop = false, CancellationToken cancellationToken = default);

        bool IsImage(string fileName);
    }
}
