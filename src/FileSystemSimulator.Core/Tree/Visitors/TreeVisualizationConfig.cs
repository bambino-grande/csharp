namespace FileSystemSimulator.Core.Tree.Visitors;

public class TreeVisualizationConfig
{
    public string BranchSymbol { get; } = "|--";

    public string LastBranchSymbol { get; } = "|_";

    public string VerticalSymbol { get; } = "| ";

    public string IndentSymbol { get; } = "  ";

    public string FilePrefix { get; } = string.Empty;

    public string DirectoryPrefix { get; } = string.Empty;

    public string DirectorySuffix { get; } = "/";
}
