using System.Collections.Concurrent;
using Application.Common.Interfaces.Services;

namespace Tests.Common.Doubles;

public class FakeFileStorageService : IFileStorageService
{
    private readonly ConcurrentDictionary<string, byte[]> _savedFiles = new();

    public IReadOnlyDictionary<string, byte[]> SavedFiles => _savedFiles;

    public async Task<string> SaveFileAsync(Stream content, string path, CancellationToken cancellationToken)
    {
        using var memoryStream = new MemoryStream();
        await content.CopyToAsync(memoryStream, cancellationToken);
        _savedFiles[path] = memoryStream.ToArray();
        return path;
    }

    public void Clear() => _savedFiles.Clear();
}
