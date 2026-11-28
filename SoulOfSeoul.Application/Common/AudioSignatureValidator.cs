namespace SoulOfSeoul.Application.Common
{
    public static class AudioSignatureValidator
    {
        private static readonly byte[] Id3 = "ID3"u8.ToArray();
        private static readonly byte[] Ftyp = "ftyp"u8.ToArray();
        private static readonly byte[] Riff = "RIFF"u8.ToArray();
        private static readonly byte[] Wave = "WAVE"u8.ToArray();

        public static async Task<bool> IsValidAudioAsync(Stream stream, string extension, CancellationToken cancellationToken = default)
        {
            var header = new byte[12];
            var originalPosition = stream.CanSeek ? stream.Position : 0;

            var read = await stream.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, cancellationToken);

            if (stream.CanSeek)
                stream.Position = originalPosition;

            if (read < 12) return false;

            return extension.ToLowerInvariant() switch
            {
                ".mp3" => header.AsSpan(0, 3).SequenceEqual(Id3)
                          || (header[0] == 0xFF && (header[1] & 0xE0) == 0xE0),

                ".m4a" => header.AsSpan(4, 4).SequenceEqual(Ftyp),

                ".wav" => header.AsSpan(0, 4).SequenceEqual(Riff)
                          && header.AsSpan(8, 4).SequenceEqual(Wave),

                _ => false
            };
        }
    }

}
