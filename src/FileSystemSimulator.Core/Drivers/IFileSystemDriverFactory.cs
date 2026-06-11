namespace FileSystemSimulator.Core.Drivers;

public interface IFileSystemDriverFactory
{
    bool TryCreate(string mode, out IFileSystemDriver? driver);
}
