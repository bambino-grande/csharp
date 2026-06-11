namespace FileSystemSimulator.Core.Drivers;

public interface IFileSystemDriver
{
    bool IsAbsolutePath(string path);

    string GetFullPath(string path);

    string Combine(string left, string right);

    char DirectorySeparatorChar { get; }

    string GetFileName(string path);

    bool DoesPathExist(string path);

    bool IsDirectory(string path);

    string ReadFileContent(string path);

    IEnumerable<string> GetFileSystemEntries(string directoryPath);

    void CopyFile(string sourcePath, string destinationPath);

    void MoveFile(string sourcePath, string destinationPath);

    void DeleteFile(string path);

    void RenameFile(string filePath, string newName);
}