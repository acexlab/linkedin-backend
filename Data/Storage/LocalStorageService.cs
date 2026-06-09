using Microsoft.Extensions.Configuration;
using ProLink.Application.Services.Interfaces;

namespace ProLink.Infrastructure.External.Storage;

public class LocalStorageService : IStorageService
{
    private readonly string _basePath;
    private readonly string _baseUrl;

    public LocalStorageService(IConfiguration configuration)
    {
        _basePath = configuration["Storage:LocalPath"] ?? Path.Combine(Directory.GetCurrentDirectory(), "uploads");
        _baseUrl = configuration["Storage:BaseUrl"] ?? "/uploads";

        if (!Directory.Exists(_basePath))
        {
            Directory.CreateDirectory(_basePath);
        }
    }

    public async Task<string> UploadAsync(Stream content, string path, string contentType, CancellationToken cancellationToken = default)
    {
        var safeFileName = $"{Guid.NewGuid()}_{Path.GetFileName(path)}";
        var filePath = Path.Combine(_basePath, safeFileName);

        await using var file = File.Create(filePath);
        await content.CopyToAsync(file, cancellationToken);

        return $"{_baseUrl.TrimEnd('/')}/{safeFileName}";
    }

    public Task DeleteAsync(string path, CancellationToken cancellationToken = default)
    {
        var fileName = Path.GetFileName(path);
        var filePath = Path.Combine(_basePath, fileName);

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        return Task.CompletedTask;
    }

    public Task<Stream?> DownloadAsync(string path, CancellationToken cancellationToken = default)
    {
        var fileName = Path.GetFileName(path);
        var filePath = Path.Combine(_basePath, fileName);

        if (!File.Exists(filePath))
        {
            return Task.FromResult<Stream?>(null);
        }

        Stream stream = File.OpenRead(filePath);
        return Task.FromResult<Stream?>(stream);
    }
}
