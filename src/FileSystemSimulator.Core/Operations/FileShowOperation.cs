using FileSystemSimulator.Core.Output.Modes;
using FileSystemSimulator.Core.Results;
using FileSystemSimulator.Core.Session;

namespace FileSystemSimulator.Core.Operations;

public sealed class FileShowOperation : IFileSystemOperation
{
    private readonly string _path;
    private readonly IFileShowMode _mode;

    public FileShowOperation(string path, IFileShowMode mode)
    {
        _path = path;
        _mode = mode;
    }

    public OperationExecutionResult Execute(SessionContext session)
        => session.FileSystem.FileShow(_path, _mode);
}
