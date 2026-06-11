using FileSystemSimulator.Core.Errors;
using FileSystemSimulator.Core.Results;

namespace FileSystemSimulator.Core.Paths;

public sealed class PathResolver : IPathResolver
{
    public PathResolverResult ResolveToAbsoluteUnixPath(string userPath, string currentUnixPath, string connectionRoot)
    {
        if (string.IsNullOrWhiteSpace(userPath))
            return new PathResolverResult.Failure(new TargetNotFoundError());

        string absoluteUnixPath;
        if (userPath.StartsWith('/'))
        {
            absoluteUnixPath = NormalizeUnixPath(userPath);
        }
        else
        {
            string basePath = currentUnixPath.TrimEnd('/');
            absoluteUnixPath = NormalizeUnixPath($"{basePath}/{userPath}");
        }

        if (absoluteUnixPath.StartsWith("/..", StringComparison.Ordinal) || absoluteUnixPath == "/..")
            return new PathResolverResult.Failure(new InvalidConnectAddressError());

        string localPath = absoluteUnixPath.TrimStart('/');
        string osPath = string.IsNullOrEmpty(localPath)
            ? connectionRoot
            : Path.Combine(connectionRoot, localPath.Replace('/', Path.DirectorySeparatorChar));

        string fullOsPath;
        try
        {
            fullOsPath = Path.GetFullPath(osPath);
        }
        catch
        {
            return new PathResolverResult.Failure(new InvalidConnectAddressError());
        }

        string relativePath = Path.GetRelativePath(connectionRoot, fullOsPath);
        if (relativePath.StartsWith("..", StringComparison.Ordinal) || relativePath == "..")
            return new PathResolverResult.Failure(new InvalidConnectAddressError());

        return new PathResolverResult.Success(fullOsPath, absoluteUnixPath);
    }

    private static string NormalizeUnixPath(string path)
    {
        string[] parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var stack = new Stack<string>();

        foreach (string part in parts)
        {
            if (part == ".")
                continue;

            if (part == "..")
            {
                if (stack.Count > 0)
                    stack.Pop();
                continue;
            }

            stack.Push(part);
        }

        string result = string.Join("/", stack.Reverse());
        return "/" + result;
    }
}
