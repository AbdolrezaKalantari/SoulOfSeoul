namespace SoulOfSeoul.Application.Common
{
    public class FTPSettings
    {
        public const string SectionName = "FtpStorage";
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 21;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string RemoteBasePath { get; set; } = "/public_html/uploads";
        public string BaseUrl { get; set; } = string.Empty;
    }
}
