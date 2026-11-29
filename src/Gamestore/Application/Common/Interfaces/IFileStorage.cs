namespace Application.Common.Interfaces;

public interface IFileStorage
{
    Task UploadAsync(string path, Stream content, CancellationToken cancellationToken);
}
