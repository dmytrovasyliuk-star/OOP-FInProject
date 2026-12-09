using Application.Common.Interfaces.Services;

namespace Infrastructure.Services;

public class LocalFileStorageService : IFileStorageService
{
    private readonly string _basePath = Path.Combine(AppContext.BaseDirectory, "uploads");

    public async Task<string> SaveFileAsync(Stream content, string path, CancellationToken cancellationToken)
    {
        var fullPath = Path.Combine(_basePath, path);
        var directory = Path.GetDirectoryName(fullPath);

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using var fileStream = File.Create(fullPath);
        await content.CopyToAsync(fileStream, cancellationToken);

        return path;
    }
}
