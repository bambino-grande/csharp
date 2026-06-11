using FileSystemSimulator.Core.Results;
using FileSystemSimulator.Core.Session;

namespace FileSystemSimulator.Core.Operations;

public sealed class FileCopyOperation : IFileSystemOperation
{
    private readonly string _sourcePath;
    private readonly string _destinationPath;

    public FileCopyOperation(string sourcePath, string destinationPath)
    {
        _sourcePath = sourcePath;
        _destinationPath = destinationPath;
    }

    public OperationExecutionResult Execute(SessionContext session)
        => session.FileSystem.FileCopy(_sourcePath, _destinationPath);
}
