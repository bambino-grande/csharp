using FileSystemSimulator.Core.Results;
using FileSystemSimulator.Core.Session;
using FileSystemSimulator.Core.Tree.Visitors;

namespace FileSystemSimulator.Core.Operations;

public sealed class TreeListOperation : IFileSystemOperation
{
    private readonly int _depth;
    private readonly IFileSystemVisitor _visitor;

    public TreeListOperation(int depth, IFileSystemVisitor visitor)
    {
        _depth = depth;
        _visitor = visitor;
    }

    public OperationExecutionResult Execute(SessionContext session)
        => session.FileSystem.TreeList(_depth, _visitor);
}
