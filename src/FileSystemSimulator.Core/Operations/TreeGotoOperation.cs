using FileSystemSimulator.Core.Results;
using FileSystemSimulator.Core.Session;

namespace FileSystemSimulator.Core.Operations;

public sealed class TreeGotoOperation : IFileSystemOperation
{
    private readonly string _targetPath;

    public TreeGotoOperation(string targetPath)
    {
        _targetPath = targetPath;
    }

    public OperationExecutionResult Execute(SessionContext session)
        => session.FileSystem.TreeGoto(_targetPath);
}
