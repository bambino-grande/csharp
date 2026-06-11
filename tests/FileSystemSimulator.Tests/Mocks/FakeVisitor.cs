using FileSystemSimulator.Core.Tree.Components;
using FileSystemSimulator.Core.Tree.Visitors;

namespace FileSystemSimulator.Tests.Mocks;

public sealed class FakeVisitor : IFileSystemVisitor
{
    public void Visit(FileFileSystemComponent file) { }

    public void Visit(DirectoryFileSystemComponent directory) { }
}
