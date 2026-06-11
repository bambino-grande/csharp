namespace MessageDistributionSystem.Models.Formatters;

public sealed class MarkdownMessageFormatter : IFormatter
{
    private readonly IFormatter _formatter;

    public MarkdownMessageFormatter(IFormatter formatter)
    {
        _formatter = formatter;
    }

    public void WriteTitle(string title)
    {
        _formatter.WriteTitle($"# {title}");
    }

    public void WriteBody(string body)
    {
        _formatter.WriteBody($"### {body}");
    }
}