using FileSystemSimulator.Core.Tree.Components;

namespace FileSystemSimulator.Core.Tree.Visitors;

public interface IFileSystemVisitor
{
    void Visit(FileFileSystemComponent file);

    void Visit(DirectoryFileSystemComponent directory);
}
