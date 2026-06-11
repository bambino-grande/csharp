using FileSystemSimulator.Core.Tree.Visitors;

namespace FileSystemSimulator.Core.Tree.Components;

public sealed class FileFileSystemComponent : IFileSystemComponent
{
    public string Name { get; }

    public string FullPath { get; }

    public FileFileSystemComponent(string name, string fullPath)
    {
        Name = name;
        FullPath = fullPath;
    }

    public void Accept(IFileSystemVisitor visitor)
    {
        visitor.Visit(this);
    }
}
