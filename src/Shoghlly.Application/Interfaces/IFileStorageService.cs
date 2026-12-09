namespace Shoghlly.Application.Interfaces;

public interface IFileStorageService
{
    
    Task<string> SaveAsync(Stream content, string fileName, string folder, CancellationToken ct = default);

    Task DeleteAsync(string fileUrl, CancellationToken ct = default);
}