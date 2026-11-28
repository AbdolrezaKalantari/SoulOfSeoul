namespace SoulOfSeoul.Application.Interfaces
{
    public interface IFtpFileStorageService
    {
        Task<string> UploadFileAsync(Stream fileStream, string fileName, string folderName, CancellationToken cancellationToke = default);
        Task DeleteFileAsync(string fileUrl, CancellationToken cancellationToken = default);
        Task<long> GetUsedBytesAsync(CancellationToken ct);
    }
}
