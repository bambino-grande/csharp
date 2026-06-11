using FileSystemSimulator.Core.Drivers;
using FileSystemSimulator.Core.Errors;
using FileSystemSimulator.Core.Output.Modes;
using FileSystemSimulator.Core.Paths;
using FileSystemSimulator.Core.Results;
using FileSystemSimulator.Core.Tree.Components;
using FileSystemSimulator.Core.Tree.Factories;
using FileSystemSimulator.Core.Tree.Visitors;

namespace FileSystemSimulator.Core.FileSystems;

public sealed class FileSystem : IFileSystem
{
    private readonly IFileSystemDriverFactory _driverFactory;
    private readonly IPathResolver _pathResolver;

    private IFileSystemDriver? _driver;
    private string _connectionRoot;

    public FileSystem(IFileSystemDriverFactory driverFactory, IPathResolver pathResolver)
    {
        _driverFactory = driverFactory;
        _pathResolver = pathResolver;

        _driver = null;
        _connectionRoot = string.Empty;
        CurrentUnixPath = "/";
    }

    public bool IsConnected => _driver is not null && !string.IsNullOrEmpty(_connectionRoot);

    public string CurrentUnixPath { get; private set; }

    private static readonly char[] AnyOf = new[] { '/', '\\' };

    public OperationExecutionResult Connect(string rootPath, string? mode)
    {
        string selectedMode = string.IsNullOrWhiteSpace(mode) ? "local" : mode;

        if (!_driverFactory.TryCreate(selectedMode, out IFileSystemDriver? driver) || driver is null)
            return new OperationExecutionResult.Failure(new UnsupportedModeError());

        if (string.IsNullOrWhiteSpace(rootPath))
            return new OperationExecutionResult.Failure(new InvalidConnectAddressError());

        if (!driver.IsAbsolutePath(rootPath))
            return new OperationExecutionResult.Failure(new InvalidConnectAddressError());

        string fullPath;
        try
        {
            fullPath = driver.GetFullPath(rootPath);
        }
        catch
        {
            return new OperationExecutionResult.Failure(new InvalidConnectAddressError());
        }

        if (!driver.DoesPathExist(fullPath))
            return new OperationExecutionResult.Failure(new TargetNotFoundError());

        if (!driver.IsDirectory(fullPath))
            return new OperationExecutionResult.Failure(new TargetNotDirectoryError());

        _driver = driver;
        _connectionRoot = fullPath;
        CurrentUnixPath = "/";

        return new OperationExecutionResult.Success($"Connected (mode: {selectedMode})");
    }

    public OperationExecutionResult Disconnect()
    {
        if (!IsConnected)
            return new OperationExecutionResult.Failure(new NotConnectedError());

        _driver = null;
        _connectionRoot = string.Empty;
        CurrentUnixPath = "/";

        return new OperationExecutionResult.Success("Disconnected");
    }

    public OperationExecutionResult TreeGoto(string path)
    {
        if (!IsConnected || _driver is null)
            return new OperationExecutionResult.Failure(new NotConnectedError());

        PathResolverResult resolved = _pathResolver.ResolveToAbsoluteUnixPath(path, CurrentUnixPath, _connectionRoot);
        if (resolved is PathResolverResult.Failure fail)
            return new OperationExecutionResult.Failure(fail.Error);

        var ok = (PathResolverResult.Success)resolved;
        string osPath = ok.ResolvedPath;

        if (!_driver.DoesPathExist(osPath))
            return new OperationExecutionResult.Failure(new TargetNotFoundError());

        if (!_driver.IsDirectory(osPath))
            return new OperationExecutionResult.Failure(new TargetNotDirectoryError());

        CurrentUnixPath = ok.UnixPath;
        return new OperationExecutionResult.Success($"Changed directory to {ok.UnixPath}");
    }

    public OperationExecutionResult TreeList(int depth, IFileSystemVisitor visitor)
    {
        if (!IsConnected || _driver is null)
            return new OperationExecutionResult.Failure(new NotConnectedError());

        if (depth < 0)
            return new OperationExecutionResult.Failure(new InvalidDepthError());

        string currentOsPath = GetCurrentOsPath(_driver);

        if (!_driver.DoesPathExist(currentOsPath))
            return new OperationExecutionResult.Failure(new TargetNotFoundError());

        if (!_driver.IsDirectory(currentOsPath))
            return new OperationExecutionResult.Failure(new TargetNotDirectoryError());

        var factory = new FileSystemComponentFactory(_driver);
        var root = (DirectoryFileSystemComponent)factory.Create(currentOsPath);

        root.Accept(visitor);

        return new OperationExecutionResult.Success(string.Empty);
    }

    public OperationExecutionResult FileShow(string path, IFileShowMode mode)
    {
        if (!IsConnected || _driver is null)
            return new OperationExecutionResult.Failure(new NotConnectedError());

        PathResolverResult resolved = _pathResolver.ResolveToAbsoluteUnixPath(path, CurrentUnixPath, _connectionRoot);
        if (resolved is PathResolverResult.Failure fail)
            return new OperationExecutionResult.Failure(fail.Error);

        string osPath = ((PathResolverResult.Success)resolved).ResolvedPath;

        if (!_driver.DoesPathExist(osPath))
            return new OperationExecutionResult.Failure(new TargetNotFoundError());

        if (_driver.IsDirectory(osPath))
            return new OperationExecutionResult.Failure(new TargetNotFileError());

        try
        {
            string content = _driver.ReadFileContent(osPath);
            mode.Show(content);
            return new OperationExecutionResult.Success(string.Empty);
        }
        catch
        {
            return new OperationExecutionResult.Failure(new AccessDeniedError());
        }
    }

    public OperationExecutionResult FileCopy(string sourcePath, string destinationPath)
    {
        if (!IsConnected || _driver is null)
            return new OperationExecutionResult.Failure(new NotConnectedError());

        PathResolverResult srcRes = _pathResolver.ResolveToAbsoluteUnixPath(sourcePath, CurrentUnixPath, _connectionRoot);
        PathResolverResult dstRes = _pathResolver.ResolveToAbsoluteUnixPath(destinationPath, CurrentUnixPath, _connectionRoot);

        if (srcRes is PathResolverResult.Failure srcFail)
            return new OperationExecutionResult.Failure(srcFail.Error);

        if (dstRes is PathResolverResult.Failure dstFail)
            return new OperationExecutionResult.Failure(dstFail.Error);

        string srcOs = ((PathResolverResult.Success)srcRes).ResolvedPath;
        string dstOs = ((PathResolverResult.Success)dstRes).ResolvedPath;

        if (!_driver.DoesPathExist(srcOs))
            return new OperationExecutionResult.Failure(new TargetNotFoundError());

        if (_driver.IsDirectory(srcOs))
            return new OperationExecutionResult.Failure(new TargetNotFileError());

        if (!_driver.DoesPathExist(dstOs))
            return new OperationExecutionResult.Failure(new TargetNotFoundError());

        if (!_driver.IsDirectory(dstOs))
            return new OperationExecutionResult.Failure(new TargetNotDirectoryError());

        try
        {
            _driver.CopyFile(srcOs, dstOs);
            return new OperationExecutionResult.Success("File copied");
        }
        catch (UnauthorizedAccessException)
        {
            return new OperationExecutionResult.Failure(new AccessDeniedError());
        }
        catch (IOException)
        {
            return new OperationExecutionResult.Failure(new FileAlreadyExistsError());
        }
        catch
        {
            return new OperationExecutionResult.Failure(new AccessDeniedError());
        }
    }

    public OperationExecutionResult FileMove(string sourcePath, string destinationPath)
    {
        if (!IsConnected || _driver is null)
            return new OperationExecutionResult.Failure(new NotConnectedError());

        PathResolverResult srcRes = _pathResolver.ResolveToAbsoluteUnixPath(sourcePath, CurrentUnixPath, _connectionRoot);
        PathResolverResult dstRes = _pathResolver.ResolveToAbsoluteUnixPath(destinationPath, CurrentUnixPath, _connectionRoot);

        if (srcRes is PathResolverResult.Failure srcFail)
            return new OperationExecutionResult.Failure(srcFail.Error);

        if (dstRes is PathResolverResult.Failure dstFail)
            return new OperationExecutionResult.Failure(dstFail.Error);

        string srcOs = ((PathResolverResult.Success)srcRes).ResolvedPath;
        string dstOs = ((PathResolverResult.Success)dstRes).ResolvedPath;

        if (!_driver.DoesPathExist(srcOs))
            return new OperationExecutionResult.Failure(new TargetNotFoundError());

        if (_driver.IsDirectory(srcOs))
            return new OperationExecutionResult.Failure(new TargetNotFileError());

        if (!_driver.DoesPathExist(dstOs))
            return new OperationExecutionResult.Failure(new TargetNotFoundError());

        if (!_driver.IsDirectory(dstOs))
            return new OperationExecutionResult.Failure(new TargetNotDirectoryError());

        try
        {
            _driver.MoveFile(srcOs, dstOs);
            return new OperationExecutionResult.Success("File moved");
        }
        catch (UnauthorizedAccessException)
        {
            return new OperationExecutionResult.Failure(new AccessDeniedError());
        }
        catch (IOException)
        {
            return new OperationExecutionResult.Failure(new FileAlreadyExistsError());
        }
        catch
        {
            return new OperationExecutionResult.Failure(new AccessDeniedError());
        }
    }

    public OperationExecutionResult FileDelete(string path)
    {
        if (!IsConnected || _driver is null)
            return new OperationExecutionResult.Failure(new NotConnectedError());

        PathResolverResult resolved = _pathResolver.ResolveToAbsoluteUnixPath(path, CurrentUnixPath, _connectionRoot);
        if (resolved is PathResolverResult.Failure fail)
            return new OperationExecutionResult.Failure(fail.Error);

        string osPath = ((PathResolverResult.Success)resolved).ResolvedPath;

        if (!_driver.DoesPathExist(osPath))
            return new OperationExecutionResult.Failure(new TargetNotFoundError());

        if (_driver.IsDirectory(osPath))
            return new OperationExecutionResult.Failure(new TargetNotFileError());

        try
        {
            _driver.DeleteFile(osPath);
            return new OperationExecutionResult.Success("File deleted");
        }
        catch
        {
            return new OperationExecutionResult.Failure(new AccessDeniedError());
        }
    }

    public OperationExecutionResult FileRename(string path, string newName)
    {
        if (!IsConnected || _driver is null)
            return new OperationExecutionResult.Failure(new NotConnectedError());

        if (string.IsNullOrWhiteSpace(newName) || newName.IndexOfAny(AnyOf) >= 0)
            return new OperationExecutionResult.Failure(new InvalidRenameError());

        PathResolverResult resolved = _pathResolver.ResolveToAbsoluteUnixPath(path, CurrentUnixPath, _connectionRoot);
        if (resolved is PathResolverResult.Failure fail)
            return new OperationExecutionResult.Failure(fail.Error);

        string osPath = ((PathResolverResult.Success)resolved).ResolvedPath;

        if (!_driver.DoesPathExist(osPath))
            return new OperationExecutionResult.Failure(new TargetNotFoundError());

        if (_driver.IsDirectory(osPath))
            return new OperationExecutionResult.Failure(new TargetNotFileError());

        try
        {
            _driver.RenameFile(osPath, newName);
            return new OperationExecutionResult.Success("File renamed");
        }
        catch (UnauthorizedAccessException)
        {
            return new OperationExecutionResult.Failure(new AccessDeniedError());
        }
        catch
        {
            return new OperationExecutionResult.Failure(new InvalidRenameError());
        }
    }

    private string GetCurrentOsPath(IFileSystemDriver driver)
    {
        string localPath = CurrentUnixPath.Trim('/');

        if (string.IsNullOrEmpty(localPath))
            return _connectionRoot;

        string relative = localPath.Replace('/', driver.DirectorySeparatorChar);
        return driver.Combine(_connectionRoot, relative);
    }
}
