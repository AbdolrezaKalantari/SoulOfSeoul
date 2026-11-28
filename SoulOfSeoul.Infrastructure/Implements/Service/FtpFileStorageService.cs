using FluentFTP;
using Microsoft.Extensions.Options;
using SoulOfSeoul.Application.Common;
using SoulOfSeoul.Application.Interfaces;

namespace SoulOfSeoul.Infrastructure.Implements.Service
{
    public class FtpFileStorageService : IFtpFileStorageService
    {
        private readonly FTPSettings _options;
        public FtpFileStorageService(IOptions<FTPSettings> options)
        {
            _options = options.Value;
        }
        #region Remove Files From Storage
        public async Task DeleteFileAsync(string fileUrl, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(fileUrl)) return;

            using var client = new AsyncFtpClient(_options.Host, _options.Username, _options.Password, _options.Port);
            await client.AutoConnect(cancellationToken);

            var relativePath = fileUrl.Replace(_options.BaseUrl.TrimEnd('/'), string.Empty).TrimStart('/');
            var fullRemotePath = $"{_options.RemoteBasePath.TrimEnd('/')}/{relativePath}";
            if (await client.FileExists(fullRemotePath, cancellationToken))
            {
                await client.DeleteFile(fullRemotePath, cancellationToken);
            }
        }

        public async Task<long> GetUsedBytesAsync(CancellationToken ct)
        {
            using var client = new AsyncFtpClient(_options.Host, _options.Username, _options.Password, _options.Port);
            await client.AutoConnect(ct);

            var items = await client.GetListing(
                _options.RemoteBasePath.TrimEnd('/'),
                FtpListOption.Recursive | FtpListOption.Size, ct);

            return items
                .Where(i => i.Type == FtpObjectType.File).Sum(i => i.Size);
        }
        #endregion

        #region Upload & Create Storage

        public async Task<string> UploadFileAsync(Stream fileStream, string fileName, string folderName, CancellationToken cancellationToke = default)
        {
            using var client = new AsyncFtpClient(_options.Host, _options.Username, _options.Password, _options.Port);
            await client.AutoConnect(cancellationToke);

            var targetFolder = $"{_options.RemoteBasePath.TrimEnd('/')}/{folderName.Trim('/')}";

            if (!await client.DirectoryExists(targetFolder, cancellationToke))
            {
                await client.CreateDirectory(targetFolder, cancellationToke);
            }

            var fullRemotePath = $"{targetFolder}/{fileName}";
            fileStream.Position = 0;
            var status = await client.UploadStream(fileStream, fullRemotePath, FtpRemoteExists.Overwrite, createRemoteDir: true, token: cancellationToke);
            if (status != FtpStatus.Success)
            {
                throw new InvalidOperationException($"FTP upload failed for file: {fileName}");
            }
            return $"{_options.BaseUrl.TrimEnd('/')}/{folderName.Trim('/')}/{fileName}";
        }
        #endregion
    }
}
