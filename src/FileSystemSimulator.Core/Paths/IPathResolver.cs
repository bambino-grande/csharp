using FileSystemSimulator.Core.Results;

namespace FileSystemSimulator.Core.Paths;

public interface IPathResolver
{
    PathResolverResult ResolveToAbsoluteUnixPath(string userPath, string currentUnixPath, string connectionRoot);
}