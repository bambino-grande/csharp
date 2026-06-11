using FileSystemSimulator.Core.Drivers;
using FileSystemSimulator.Core.Errors;

namespace FileSystemSimulator.Core.Results;

public abstract record ConnectResult
{
    private ConnectResult() { }

    public sealed record Success(IFileSystemDriver Driver, string ConnectionRoot) : ConnectResult;

    public sealed record Failure(IError Error) : ConnectResult;
}
