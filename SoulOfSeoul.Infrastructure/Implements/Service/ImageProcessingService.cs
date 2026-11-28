using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;
using SoulOfSeoul.Application.Interfaces;

namespace SoulOfSeoul.Infrastructure.Implements.Service
{
    public class ImageProcessingService : IImageProcessingService
    {
        private static readonly HashSet<string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg",".jpeg",".png",".bmp",".tiff",".webp"
        };
        public async Task<Stream> ConvertToWebpAsync(Stream inputStream, int quality = 78, int? maxWidth = null, int? maxHeight = null, bool crop = false, CancellationToken cancellationToken = default)
        {
            if (inputStream.CanSeek && inputStream.Position != 0)
            {
                inputStream.Position = 0;
            }

            using var image = await Image.LoadAsync(inputStream, cancellationToken);

            if (maxWidth.HasValue || maxHeight.HasValue)
            {
                image.Mutate(x => x.Resize(new ResizeOptions
                {
                    Size = new Size(maxWidth ?? image.Width, maxHeight ?? image.Height),
                    Mode = ResizeMode.Max,
                    Position = AnchorPositionMode.Top   // سر و صورت بریده نشود
                }));
            }

            var encoder = new WebpEncoder
            {
                Quality = quality,
                FileFormat = WebpFileFormatType.Lossy
            };

            var outputStream = new MemoryStream();
            await image.SaveAsync(outputStream, encoder, cancellationToken);

            outputStream.Position = 0;
            return outputStream;
        }

        public bool IsImage(string fileName)
        {
            var extension = Path.GetExtension(fileName);
            return !string.IsNullOrEmpty(extension) && AllowedImageExtensions.Contains(extension);
        }
    }
}
