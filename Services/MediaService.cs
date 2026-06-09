using ProLink.Application.Services.Interfaces;

namespace ProLink.Application.Services;

public class MediaService : IMediaService
{
    private readonly IStorageService _storage;

    public MediaService(IStorageService storage)
    {
        _storage = storage;
    }

    public async Task<string> UploadAsync(Stream fileStream, string fileName, string contentType, string userId, CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(fileName);
        var path = $"media/{userId}/{Guid.NewGuid()}{extension}";
        return await _storage.UploadAsync(fileStream, path, contentType, cancellationToken);
    }

    public Task DeleteAsync(string url, CancellationToken cancellationToken = default) =>
        _storage.DeleteAsync(url, cancellationToken);
}
