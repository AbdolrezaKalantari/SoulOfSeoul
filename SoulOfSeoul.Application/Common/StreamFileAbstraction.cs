namespace SoulOfSeoul.Application.Common
{
    public sealed class StreamFileAbstraction(string name, Stream stream) : TagLib.File.IFileAbstraction
    {
        public string Name => name;
        public Stream ReadStream => stream;
        public Stream WriteStream => throw new NotSupportedException();
        public void CloseStream(Stream s) { /* مالک استریم، فراخواننده است */ }
    }

}
