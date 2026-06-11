using FileSystemSimulator.Core.Drivers;
using FileSystemSimulator.Core.Tree.Components;

namespace FileSystemSimulator.Core.Tree.Factories;

public sealed class FileSystemComponentFactory
{
    private readonly IFileSystemDriver _driver;

    public FileSystemComponentFactory(IFileSystemDriver driver)
    {
        _driver = driver;
    }

    public IFileSystemComponent Create(string fullPath)
    {
        string name = _driver.GetFileName(fullPath);

        if (_driver.IsDirectory(fullPath))
            return new DirectoryFileSystemComponent(name, fullPath, _driver);

        return new FileFileSystemComponent(name, fullPath);
    }
}