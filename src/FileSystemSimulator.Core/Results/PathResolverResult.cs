using FileSystemSimulator.Core.Errors;

namespace FileSystemSimulator.Core.Results;

public abstract record PathResolverResult
{
    private PathResolverResult() { }

    public sealed record Success(string ResolvedPath, string UnixPath) : PathResolverResult;

    public sealed record Failure(IError Error) : PathResolverResult;
}