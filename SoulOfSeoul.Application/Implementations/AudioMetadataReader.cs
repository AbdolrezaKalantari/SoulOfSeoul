using SoulOfSeoul.Application.Interfaces;

namespace SoulOfSeoul.Application.Implementations;

public sealed class AudioMetadataReader : IAudioMetadataReader
{
    public TimeSpan? GetDuration(Stream stream, string fileName)
    {
        try
        {
            using var file = TagLib.File.Create(new StreamFileAbstraction(fileName, stream));
            var d = file.Properties.Duration;
            return d > TimeSpan.Zero ? d : null;
        }
        catch (TagLib.CorruptFileException) { return null; }
        catch (TagLib.UnsupportedFormatException) { return null; }
        finally
        {
            if (stream.CanSeek) stream.Position = 0;
        }
    }
}
