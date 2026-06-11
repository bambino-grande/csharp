using FileSystemSimulator.Core.FileSystems;
using FileSystemSimulator.Core.Output.Modes;
using FileSystemSimulator.Core.Results;
using FileSystemSimulator.Core.Tree.Visitors;

namespace FileSystemSimulator.Tests.Mocks;

public sealed class FakeFileSystem : IFileSystem
{
    public bool IsConnected { get; private set; }

    public string CurrentUnixPath { get; private set; } = "/";

    public string? LastConnectRootPath { get; private set; }

    public string? LastConnectMode { get; private set; }

    public bool DisconnectWasCalled { get; private set; }

    public string? LastTreeGotoPath { get; private set; }

    public int LastTreeListDepth { get; private set; }

    public IFileSystemVisitor? LastTreeListVisitor { get; private set; }

    public string? LastFileShowPath { get; private set; }

    public IFileShowMode? LastFileShowMode { get; private set; }

    public OperationExecutionResult Connect(string rootPath, string? mode)
    {
        LastConnectRootPath = rootPath;
        LastConnectMode = mode ?? "local";
        IsConnected = true;
        CurrentUnixPath = "/";

        return new OperationExecutionResult.Success();
    }

    public OperationExecutionResult Disconnect()
    {
        DisconnectWasCalled = true;
        IsConnected = false;
        CurrentUnixPath = "/";

        return new OperationExecutionResult.Success();
    }

    public OperationExecutionResult TreeGoto(string path)
    {
        LastTreeGotoPath = path;
        CurrentUnixPath = path;

        return new OperationExecutionResult.Success();
    }

    public OperationExecutionResult TreeList(int depth, IFileSystemVisitor visitor)
    {
        LastTreeListDepth = depth;
        LastTreeListVisitor = visitor;

        return new OperationExecutionResult.Success();
    }

    public OperationExecutionResult FileShow(string path, IFileShowMode mode)
    {
        LastFileShowPath = path;
        LastFileShowMode = mode;

        return new OperationExecutionResult.Success();
    }

    public OperationExecutionResult FileCopy(string sourcePath, string destinationPath)
        => new OperationExecutionResult.Success();

    public OperationExecutionResult FileMove(string sourcePath, string destinationPath)
        => new OperationExecutionResult.Success();

    public OperationExecutionResult FileDelete(string path)
        => new OperationExecutionResult.Success();

    public OperationExecutionResult FileRename(string path, string newName)
        => new OperationExecutionResult.Success();
}
