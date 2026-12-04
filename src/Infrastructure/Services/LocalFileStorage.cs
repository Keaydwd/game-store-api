using Application.Common.Interfaces.Services;
using Application.Common.Settings;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services;

public class LocalFileStorage(IOptions<FileStorageSettings> settings) : IFileStorage
{
    public async Task Save(string path, Stream content, CancellationToken cancellationToken)
    {
        var fullPath = Path.Combine(settings.Value.RootPath, path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await using var fileStream = File.Create(fullPath);
        await content.CopyToAsync(fileStream, cancellationToken);
    }
}