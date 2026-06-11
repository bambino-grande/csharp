using FileSystemSimulator.Core.Results;
using FileSystemSimulator.Core.Session;

namespace FileSystemSimulator.Core.Operations;

public sealed class FileDeleteOperation : IFileSystemOperation
{
    private readonly string _path;

    public FileDeleteOperation(string path)
    {
        _path = path;
    }

    public OperationExecutionResult Execute(SessionContext session)
        => session.FileSystem.FileDelete(_path);
}
