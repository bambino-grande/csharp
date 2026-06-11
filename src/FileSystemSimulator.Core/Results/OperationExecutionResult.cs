using FileSystemSimulator.Core.Errors;

namespace FileSystemSimulator.Core.Results;

public abstract record OperationExecutionResult
{
    private OperationExecutionResult() { }

    public sealed record Success(string Message = "") : OperationExecutionResult;

    public sealed record Failure(IError Error) : OperationExecutionResult;
}
