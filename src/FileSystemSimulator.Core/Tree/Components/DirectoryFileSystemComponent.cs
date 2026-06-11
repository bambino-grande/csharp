using FileSystemSimulator.Core.Drivers;
using FileSystemSimulator.Core.Tree.Visitors;

namespace FileSystemSimulator.Core.Tree.Components;

public sealed class DirectoryFileSystemComponent : IFileSystemComponent
{
    public string Name { get; }

    public string FullPath { get; }

    private readonly IFileSystemDriver _driver;

    private List<IFileSystemComponent>? _children;

    public DirectoryFileSystemComponent(string name, string fullPath, IFileSystemDriver driver)
    {
        Name = name;
        FullPath = fullPath;
        _driver = driver;
    }

    public IEnumerable<IFileSystemComponent> Children
    {
        get
        {
            if (_children == null)
                _children = LoadChildren();
            return _children;
        }
    }

    public void Accept(IFileSystemVisitor visitor)
    {
        visitor.Visit(this);
    }

    private List<IFileSystemComponent> LoadChildren()
    {
        var children = new List<IFileSystemComponent>();

        foreach (string entry in _driver.GetFileSystemEntries(FullPath))
        {
            string name = _driver.GetFileName(entry);

            if (_driver.IsDirectory(entry))
                children.Add(new DirectoryFileSystemComponent(name, entry, _driver));
            else
                children.Add(new FileFileSystemComponent(name, entry));
        }

        return children;
    }
}
