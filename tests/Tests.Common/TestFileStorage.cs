using Application.Common.Interfaces.Services;

namespace Tests.Common;

public class TestFileStorage : IFileStorage
{
    private readonly Dictionary<string, byte[]> _files = [];

    public IReadOnlyDictionary<string, byte[]> Files => _files;

    public async Task UploadAsync(string path, Stream content, CancellationToken cancellationToken)
    {
        using var memoryStream = new MemoryStream();
        await content.CopyToAsync(memoryStream, cancellationToken);
        _files[path] = memoryStream.ToArray();
    }

    public Task DeleteAsync(string path, CancellationToken cancellationToken)
    {
        _files.Remove(path);
        return Task.CompletedTask;
    }

    public void Clear() => _files.Clear();
}