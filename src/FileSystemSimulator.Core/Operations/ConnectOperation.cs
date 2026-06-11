using FileSystemSimulator.Core.Results;
using FileSystemSimulator.Core.Session;

namespace FileSystemSimulator.Core.Operations;

public sealed class ConnectOperation : IFileSystemOperation
{
    private readonly string _rootPath;
    private readonly string? _mode;

    public ConnectOperation(string rootPath, string? mode)
    {
        _rootPath = rootPath;
        _mode = mode;
    }

    public OperationExecutionResult Execute(SessionContext session)
        => session.FileSystem.Connect(_rootPath, _mode);
}
