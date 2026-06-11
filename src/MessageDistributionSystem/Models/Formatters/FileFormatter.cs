namespace MessageDistributionSystem.Models.Formatters;

public sealed class FileFormatter : IFormatter
{
    private readonly string _filePath;

    public FileFormatter(string filePath)
    {
        _filePath = filePath;
    }

    public void WriteTitle(string title)
    {
        File.WriteAllText(_filePath, title);
    }

    public void WriteBody(string body)
    {
        File.AppendAllText(_filePath, body);
    }
}
