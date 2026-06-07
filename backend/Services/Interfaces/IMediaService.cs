namespace ProLink.Application.Services.Interfaces;

public interface IMediaService
{
    Task<string> UploadAsync(Stream fileStream, string fileName, string contentType, string userId, CancellationToken cancellationToken = default);
    Task DeleteAsync(string url, CancellationToken cancellationToken = default);
}
