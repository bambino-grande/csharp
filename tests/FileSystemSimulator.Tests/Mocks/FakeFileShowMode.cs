using FileSystemSimulator.Core.Output.Modes;

namespace FileSystemSimulator.Tests.Mocks;

public sealed class FakeFileShowMode : IFileShowMode
{
    public string? LastContent { get; private set; }

    public void Show(string content)
    {
        LastContent = content;
    }
}
