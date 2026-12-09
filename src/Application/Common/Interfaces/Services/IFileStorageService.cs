namespace Application.Common.Interfaces.Services;

public interface IFileStorageService
{
    Task<string> SaveFileAsync(Stream content, string path, CancellationToken cancellationToken);
}
