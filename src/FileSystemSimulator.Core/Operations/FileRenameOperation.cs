using FileSystemSimulator.Core.Results;
using FileSystemSimulator.Core.Session;

namespace FileSystemSimulator.Core.Operations;

public sealed class FileRenameOperation : IFileSystemOperation
{
    private readonly string _path;
    private readonly string _newName;

    public FileRenameOperation(string path, string newName)
    {
        _path = path;
        _newName = newName;
    }

    public OperationExecutionResult Execute(SessionContext session)
        => session.FileSystem.FileRename(_path, _newName);
}
