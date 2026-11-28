namespace SoulOfSeoul.Application.Common
{
    public static class FileSignatureValidator
    {
        private static readonly byte[] WebmSignature = [0x1A, 0x45, 0xDF, 0xA3];

        private static readonly byte[] FtypSignature = "ftyp"u8.ToArray();

        public static async Task<bool> IsValidVideoAsync(Stream stream, string extension, CancellationToken cancellationToken = default)
        {
            var header = new byte[12];
            var originalPosition = stream.CanSeek ? stream.Position : 0;

            var read = await stream.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, cancellationToken);

            if (stream.CanSeek)
                stream.Position = originalPosition;

            if (read < 8) return false;

            return extension.ToLowerInvariant() switch
            {
                ".mp4" => header.AsSpan(4, 4).SequenceEqual(FtypSignature),
                ".webm" => header.AsSpan(0, 4).SequenceEqual(WebmSignature),
                _ => false
            };
        }
    }
}
