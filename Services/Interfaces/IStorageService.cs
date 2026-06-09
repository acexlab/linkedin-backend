namespace ProLink.Application.Services.Interfaces;

public interface IStorageService
{
    Task<string> UploadAsync(Stream content, string path, string contentType, CancellationToken cancellationToken = default);
    Task DeleteAsync(string path, CancellationToken cancellationToken = default);
    Task<Stream?> DownloadAsync(string path, CancellationToken cancellationToken = default);
}
