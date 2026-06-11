namespace FileSystemSimulator.Core.Output.Modes;

public sealed class ConsoleFileShowMode : IFileShowMode
{
    private readonly IOutput _output;

    public ConsoleFileShowMode(IOutput output)
    {
        _output = output;
    }

    public void Show(string content)
    {
        _output.WriteLine(content);
    }
}
