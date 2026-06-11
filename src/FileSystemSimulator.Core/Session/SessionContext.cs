using FileSystemSimulator.Core.FileSystems;

namespace FileSystemSimulator.Core.Session;

public sealed class SessionContext
{
    public SessionContext(IFileSystem fileSystem)
    {
        FileSystem = fileSystem;
    }

    public IFileSystem FileSystem { get; }
}
