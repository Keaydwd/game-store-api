namespace Application.Common.Interfaces.Services;

public interface IFileStorage
{
    Task Save(string path, Stream content, CancellationToken cancellationToken);
}