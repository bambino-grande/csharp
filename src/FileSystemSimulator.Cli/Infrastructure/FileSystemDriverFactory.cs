using FileSystemSimulator.Core.Drivers;

namespace FileSystemSimulator.Cli.Infrastructure;

public sealed class FileSystemDriverFactory : IFileSystemDriverFactory
{
    private readonly Dictionary<string, Func<IFileSystemDriver>> _registry;

    public FileSystemDriverFactory()
    {
        _registry = new Dictionary<string, Func<IFileSystemDriver>>(
            StringComparer.OrdinalIgnoreCase);

        RegisterLocal();
    }

    public bool TryCreate(string mode, out IFileSystemDriver? driver)
    {
        if (string.IsNullOrWhiteSpace(mode))
            mode = "local";

        if (_registry.TryGetValue(mode, out Func<IFileSystemDriver>? creator))
        {
            driver = creator();
            return true;
        }

        driver = null;
        return false;
    }

    private IFileSystemDriver CreateLocal()
    {
        return new LocalFileSystemDriver();
    }

    private void RegisterLocal()
    {
        _registry.Add("local", CreateLocal);
    }
}