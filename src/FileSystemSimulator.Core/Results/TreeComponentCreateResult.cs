using FileSystemSimulator.Core.Errors;
using FileSystemSimulator.Core.Tree.Components;

namespace FileSystemSimulator.Core.Results;

public abstract record TreeComponentCreateResult
{
    private TreeComponentCreateResult() { }

    public sealed record Success(IFileSystemComponent Component) : TreeComponentCreateResult;

    public sealed record Failure(IError Error) : TreeComponentCreateResult;
}