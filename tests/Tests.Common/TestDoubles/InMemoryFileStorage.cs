using Application.Common.Interfaces.Services;

namespace Tests.Common.TestDoubles;

public class InMemoryFileStorage : IFileStorage
{
    private readonly Dictionary<string, byte[]> _files = [];

    public IReadOnlyDictionary<string, byte[]> Files => _files;

    public async Task Save(string path, Stream content, CancellationToken cancellationToken)
    {
        using var memoryStream = new MemoryStream();
        await content.CopyToAsync(memoryStream, cancellationToken);
        _files[path] = memoryStream.ToArray();
    }
}