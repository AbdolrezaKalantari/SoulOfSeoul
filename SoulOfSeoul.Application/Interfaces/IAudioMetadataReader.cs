namespace SoulOfSeoul.Application.Interfaces
{
    public interface IAudioMetadataReader
    {
        TimeSpan? GetDuration(Stream stream, string fileName);
    }
}
