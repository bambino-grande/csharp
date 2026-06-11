using FileSystemSimulator.Core.Errors;
using FileSystemSimulator.Core.Operations;

namespace FileSystemSimulator.Core.Results;

public abstract record OperationCreateResult
{
    private OperationCreateResult() { }

    public sealed record Success(IFileSystemOperation Operation) : OperationCreateResult;

    public sealed record Failure(IError Error) : OperationCreateResult;
}