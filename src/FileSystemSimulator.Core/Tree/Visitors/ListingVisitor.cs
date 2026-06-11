using FileSystemSimulator.Core.Output;
using FileSystemSimulator.Core.Tree.Components;
using System.Text;

namespace FileSystemSimulator.Core.Tree.Visitors;

public sealed class ListingVisitor : IFileSystemVisitor
{
    private readonly IOutput _output;
    private readonly TreeVisualizationConfig _config;
    private readonly int _maxDepth;

    private readonly List<bool> _ancestorIsLast = new();

    private int _depth;
    private bool _isCurrentLast = true;

    public ListingVisitor(IOutput output)
        : this(output, new TreeVisualizationConfig(), int.MaxValue) { }

    public ListingVisitor(IOutput output, TreeVisualizationConfig config)
        : this(output, config, int.MaxValue) { }

    public ListingVisitor(IOutput output, TreeVisualizationConfig config, int maxDepth)
    {
        _output = output;
        _config = config;
        _maxDepth = maxDepth;
    }

    public void Visit(FileFileSystemComponent file)
    {
        _output.WriteLine($"{BuildPrefix()}{_config.FilePrefix}{file.Name}");
    }

    public void Visit(DirectoryFileSystemComponent directory)
    {
        _output.WriteLine($"{BuildPrefix()}{_config.DirectoryPrefix}{directory.Name}{_config.DirectorySuffix}");

        if (_depth >= _maxDepth)
            return;
        bool currentDirWasLast = _isCurrentLast;
        bool pushAncestor = _depth > 0;
        if (pushAncestor)
            _ancestorIsLast.Add(currentDirWasLast);

        _depth++;
        VisitChildren(directory);
        _depth--;

        if (pushAncestor)
            _ancestorIsLast.RemoveAt(_ancestorIsLast.Count - 1);
        _isCurrentLast = currentDirWasLast;
    }

    private void VisitChildren(DirectoryFileSystemComponent directory)
    {
        using IEnumerator<IFileSystemComponent> enumerator = directory.Children.GetEnumerator();
        if (!enumerator.MoveNext())
            return;

        while (true)
        {
            IFileSystemComponent current = enumerator.Current;

            bool hasNext = enumerator.MoveNext();
            bool childIsLast = !hasNext;

            bool previousIsLast = _isCurrentLast;
            _isCurrentLast = childIsLast;

            current.Accept(this);

            _isCurrentLast = previousIsLast;

            if (!hasNext)
                break;
        }
    }

    private string BuildPrefix()
    {
        if (_depth == 0)
            return string.Empty;

        var sb = new StringBuilder();

        foreach (bool ancestorLast in _ancestorIsLast)
            sb.Append(ancestorLast ? _config.IndentSymbol : _config.VerticalSymbol);

        sb.Append(_isCurrentLast ? _config.LastBranchSymbol : _config.BranchSymbol);
        return sb.ToString();
    }
}