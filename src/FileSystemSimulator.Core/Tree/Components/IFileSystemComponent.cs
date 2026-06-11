using FileSystemSimulator.Core.Tree.Visitors;

namespace FileSystemSimulator.Core.Tree.Components;

public interface IFileSystemComponent
{
    string Name { get; }

    string FullPath { get; }

    void Accept(IFileSystemVisitor visitor);
}
