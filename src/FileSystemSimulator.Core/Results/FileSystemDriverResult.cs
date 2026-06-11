using FileSystemSimulator.Core.Errors;

namespace FileSystemSimulator.Core.Results;

public abstract record FileSystemDriverResult
{
    private FileSystemDriverResult() { }

    public sealed record Success(string Message = "") : FileSystemDriverResult;

    public sealed record Failure(IError Error) : FileSystemDriverResult;
}
