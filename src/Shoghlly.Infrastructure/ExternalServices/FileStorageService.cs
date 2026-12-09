using Microsoft.Extensions.Options;
using Shoghlly.Domain.Exceptions;
using Shoghlly.Application.Interfaces;
using Shoghlly.Domain.Exceptions;

namespace Shoghlly.Infrastructure.ExternalServices;

public class StorageOptions
{
    public const string SectionName = "Storage";

    public string RootPath { get; set; } = "wwwroot/uploads";
    public string BaseUrl { get; set; } = "/uploads";
    public int MaxFileSizeMb { get; set; } = 10;
    public string[] AllowedExtensions { get; set; } = [];
}


public class FileStorageService(IOptions<StorageOptions> options) : IFileStorageService
{
    private readonly StorageOptions _options = options.Value;

    private string RootDirectory => Path.IsPathRooted(_options.RootPath)
        ? _options.RootPath
        : Path.Combine(Directory.GetCurrentDirectory(), _options.RootPath);

    public async Task<string> SaveAsync(Stream content, string fileName, string folder, CancellationToken ct = default)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (!_options.AllowedExtensions.Contains(extension))
            throw new DomainException($"File type '{extension}' is not allowed.");

        var safeFolder = Path.GetFileName(folder); // no path traversal
        var directory = Path.Combine(RootDirectory, safeFolder);
        Directory.CreateDirectory(directory);

        var storedName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(directory, storedName);
        var maxBytes = _options.MaxFileSizeMb * 1024L * 1024L;

        long total = 0;
        var tooLarge = false;

        await using (var target = File.Create(fullPath))
        {
            var buffer = new byte[81920];
            int read;
            while ((read = await content.ReadAsync(buffer, ct)) > 0)
            {
                total += read;
                if (total > maxBytes)
                {
                    tooLarge = true;
                    break;
                }

                await target.WriteAsync(buffer.AsMemory(0, read), ct);
            }
        }

        if (tooLarge || total == 0)
        {
            File.Delete(fullPath);
            throw new DomainException(tooLarge
                ? $"File is larger than {_options.MaxFileSizeMb} MB."
                : "File is empty.");
        }

        return $"{_options.BaseUrl.TrimEnd('/')}/{safeFolder}/{storedName}";
    }

    public Task DeleteAsync(string fileUrl, CancellationToken ct = default)
    {
        var baseUrl = _options.BaseUrl.TrimEnd('/');
        if (!fileUrl.StartsWith(baseUrl, StringComparison.OrdinalIgnoreCase))
            return Task.CompletedTask;

        var relative = fileUrl[baseUrl.Length..].TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var root = Path.GetFullPath(RootDirectory);
        var fullPath = Path.GetFullPath(Path.Combine(root, relative));

       
        if (fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase) && File.Exists(fullPath))
            File.Delete(fullPath);

        return Task.CompletedTask;
    }
}