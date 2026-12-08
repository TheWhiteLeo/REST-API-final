using Application.Common.Interfaces;

namespace Infrastructure.Services;

public class FileStorageService : IFileStorage
{
    public async Task UploadAsync(string path, Stream content, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, cancellationToken);
    }
}
