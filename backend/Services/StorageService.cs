using ProLink.Application.Services.Interfaces;

namespace ProLink.Application.Services;

public class StorageService : IStorageService
{
    private readonly string _rootPath;

    public StorageService()
    {
        _rootPath = Path.Combine(Path.GetTempPath(), "linkedin-storage");
        Directory.CreateDirectory(_rootPath);
    }

    public async Task<string> UploadAsync(Stream content, string path, string contentType, CancellationToken cancellationToken = default)
    {
        var safePath = path.Replace("..", "").TrimStart('/', '\\');
        var fullPath = Path.Combine(_rootPath, safePath);
        var directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        await using var file = File.Create(fullPath);
        await content.CopyToAsync(file, cancellationToken);
        return $"/storage/{safePath.Replace('\\', '/')}";
    }

    public Task DeleteAsync(string path, CancellationToken cancellationToken = default)
    {
        var safePath = path.Replace("/storage/", "").Replace("..", "");
        var fullPath = Path.Combine(_rootPath, safePath);
        if (File.Exists(fullPath))
            File.Delete(fullPath);
        return Task.CompletedTask;
    }

    public Task<Stream?> DownloadAsync(string path, CancellationToken cancellationToken = default)
    {
        var safePath = path.Replace("/storage/", "").Replace("..", "");
        var fullPath = Path.Combine(_rootPath, safePath);
        if (!File.Exists(fullPath))
            return Task.FromResult<Stream?>(null);
        return Task.FromResult<Stream?>(File.OpenRead(fullPath));
    }
}
