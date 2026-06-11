using FileSystemSimulator.Core.Output.Modes;
using FileSystemSimulator.Core.Results;
using FileSystemSimulator.Core.Tree.Visitors;

namespace FileSystemSimulator.Core.FileSystems;

public interface IFileSystem
{
    bool IsConnected { get; }

    string CurrentUnixPath { get; }

    OperationExecutionResult Connect(string rootPath, string? mode);

    OperationExecutionResult Disconnect();

    OperationExecutionResult TreeGoto(string path);

    OperationExecutionResult TreeList(int depth, IFileSystemVisitor visitor);

    OperationExecutionResult FileShow(string path, IFileShowMode mode);

    OperationExecutionResult FileCopy(string sourcePath, string destinationPath);

    OperationExecutionResult FileMove(string sourcePath, string destinationPath);

    OperationExecutionResult FileDelete(string path);

    OperationExecutionResult FileRename(string path, string newName);
}
