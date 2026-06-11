using FileSystemSimulator.Core.Drivers;

namespace FileSystemSimulator.Cli.Infrastructure;

public sealed class LocalFileSystemDriver : IFileSystemDriver
{
    public bool IsAbsolutePath(string path)
        => Path.IsPathRooted(path);

    public string GetFullPath(string path)
        => Path.GetFullPath(path);

    public string Combine(string left, string right)
        => Path.Combine(left, right);

    public char DirectorySeparatorChar => Path.DirectorySeparatorChar;

    public string GetFileName(string path)
        => Path.GetFileName(path);

    public bool DoesPathExist(string path)
        => File.Exists(path) || Directory.Exists(path);

    public bool IsDirectory(string path)
        => Directory.Exists(path);

    public string ReadFileContent(string path)
        => File.ReadAllText(path);

    public IEnumerable<string> GetFileSystemEntries(string directoryPath)
        => Directory.EnumerateFileSystemEntries(directoryPath);

    public void CopyFile(string sourcePath, string destinationPath)
    {
        string fileName = Path.GetFileName(sourcePath);
        string fullDestPath = Path.Combine(destinationPath, fileName);
        File.Copy(sourcePath, fullDestPath, overwrite: false);
    }

    public void MoveFile(string sourcePath, string destinationPath)
    {
        string fileName = Path.GetFileName(sourcePath);
        string fullDestPath = Path.Combine(destinationPath, fileName);
        File.Move(sourcePath, fullDestPath);
    }

    public void DeleteFile(string path)
        => File.Delete(path);

    public void RenameFile(string filePath, string newName)
    {
        string directory = Path.GetDirectoryName(filePath) ?? string.Empty;
        string fullDestPath = Path.Combine(directory, newName);
        File.Move(filePath, fullDestPath);
    }
}
