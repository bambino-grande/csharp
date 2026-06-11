using FileSystemSimulator.Core.Results;
using FileSystemSimulator.Core.Session;

namespace FileSystemSimulator.Core.Operations;

public sealed class FileMoveOperation : IFileSystemOperation
{
    private readonly string _sourcePath;
    private readonly string _destinationPath;

    public FileMoveOperation(string sourcePath, string destinationPath)
    {
        _sourcePath = sourcePath;
        _destinationPath = destinationPath;
    }

    public OperationExecutionResult Execute(SessionContext session)
        => session.FileSystem.FileMove(_sourcePath, _destinationPath);
}
